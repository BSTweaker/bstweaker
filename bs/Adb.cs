using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace bs
{
	public class Adb : IDisposable
	{
		public enum Redirect
		{
			RedirectStandardOutput,
			RedirectStandardError,
			Both
		}

		public enum State
		{
			offline,
			device,
			unknown,
			Connected,
			NotConnected
		}

		private static string specificDevice = null;

		private ProcessStartInfo psi;

		private Redirect redirect;

		private Process process;

		public static bool RealPhone { get; set; }

		public static string SpecificDevice
		{
			get
			{
				if (RealPhone)
				{
					return specificDevice;
				}
				if (string.IsNullOrEmpty(specificDevice))
				{
					specificDevice = "emulator-5554";
				}
				return specificDevice;
			}
			set
			{
				specificDevice = value;
			}
		}

		public Adb(string arguments, Redirect redirect)
		{
			psi = new ProcessStartInfo
			{
				FileName = Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.Hd_Adb),
				Arguments = string.Format("{0} {1} {2}", RealPhone ? "-d" : "-e", string.IsNullOrEmpty(SpecificDevice) ? "" : ("-s " + SpecificDevice), arguments),
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				StandardOutputEncoding = Encoding.UTF8
			};
			this.redirect = redirect;
			process = new Process
			{
				StartInfo = psi
			};
		}

		public string Run(bool FullLog = false)
		{
			string text = "";
			try
			{
				process.Start();
				text = ((!redirect.Equals(Redirect.Both)) ? (redirect.Equals(Redirect.RedirectStandardOutput) ? process.StandardOutput.ReadToEnd().Trim() : process.StandardError.ReadToEnd().Trim()) : (process.StandardOutput.ReadToEnd().Trim() + process.StandardError.ReadToEnd().Trim()));
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Replace("WARNING: linker: libvc1dec_sa.ca7.so has text relocations. This is wasting memory and is a security risk. Please fix.", "");
					text = text.Replace("WARNING: linker: app_process has text relocations. This is wasting memory and is a security risk. Please fix.", "");
					if (text != "device" && (!text.Contains("daemon") || FullLog))
					{
						Logs.L_1(S.Action.ADB, "Run", text.Trim(), true);
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
			}
			Dispose();
			return text.Trim();
		}

		public string RunWOLog()
		{
			string text = "";
			try
			{
				process.Start();
				text = (redirect.Equals(Redirect.RedirectStandardOutput) ? process.StandardOutput.ReadToEnd().Trim() : process.StandardError.ReadToEnd().Trim());
				text = text.Replace("WARNING: linker: libvc1dec_sa.ca7.so has text relocations. This is wasting memory and is a security risk. Please fix.", string.Empty);
				text = text.Replace("WARNING: linker: app_process has text relocations. This is wasting memory and is a security risk. Please fix.", string.Empty);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
			}
			Dispose();
			return text.Trim();
		}

		public void RunWORead()
		{
			try
			{
				psi.RedirectStandardOutput = false;
				psi.RedirectStandardError = false;
				process.Start();
				Logs.L_3(S.Action.ADB + " NoRead", psi.Arguments);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
			}
			Dispose();
		}

		public static State AdbStatus()
		{
			string text = new Adb("devices", Redirect.RedirectStandardOutput).RunWOLog().Replace("devices", "");
			State state = ((!text.Contains(SpecificDevice) || !text.Contains(State.device.ToString())) ? State.NotConnected : State.Connected);
			Logs.L_00(S.Action.ADB, S.ADB.GET_STATE, state, true);
			return state;
		}

		public static bool AdbConnected()
		{
			return AdbStatus() == State.Connected;
		}

		public static void KillAdb()
		{
			new Adb("kill-server", Redirect.RedirectStandardOutput).Run();
			Logs.L_00(S.Action.ADB, S.ADB.KILL_SERVER, true);
		}

		public static void ConnectTcp()
		{
			new Adb("connect " + SpecificDevice, Redirect.RedirectStandardOutput).Run();
			Logs.L_0(S.Action.ADB, SpecificDevice, true);
		}

		public static string Process_Count(string ProcessName, int line)
		{
			return new Adb("shell \"" + Global.su0 + " ps | grep " + ProcessName + " | wc | awk '{print $1}'\"", Redirect.RedirectStandardOutput).Run();
		}

		public static List<string> ListProcessPIDOld(string ProcessName)
		{
			List<string> list = new List<string>();
			string text = new Adb("shell \"" + Global.su0 + " ps | grep " + ProcessName + " | awk '{print $2}'\"", Redirect.RedirectStandardOutput).Run();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('\r', '\n');
				foreach (string text2 in array)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						list.Add(text2.Trim());
					}
				}
			}
			return list;
		}

		public static List<string> ListProcessPID(string ProcessName)
		{
			List<string> list = new List<string>();
			string text = new Adb("shell " + Global.su0 + " cat /sdcard/" + ProcessName + ".txt", Redirect.RedirectStandardOutput).Run();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('\r', '\n');
				foreach (string text2 in array)
				{
					if (!string.IsNullOrEmpty(text2) && !text2.Contains("Process"))
					{
						list.Add(text2.Trim());
					}
				}
			}
			return list;
		}

		public static void KillProcesses(string ProcessName, List<string> excludeListPID = null)
		{
			if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "no_app_process")))
			{
				return;
			}
			string text = "";
			if (excludeListPID != null)
			{
				foreach (string item in excludeListPID)
				{
					text += PidToGrep(item);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				new Adb("shell \"" + Global.su0 + " ps | grep " + ProcessName + " | awk '{print $2}' " + text + " |  xargs " + Global.su0 + " kill\"", Redirect.RedirectStandardOutput).Run();
			}
		}

		private static string PidToGrep(string PID)
		{
			string text = "| grep -v ";
			for (int i = 0; i < PID.Length; i++)
			{
				text = text + "[" + PID[i].ToString() + "]";
			}
			return text;
		}

		public void Dispose()
		{
			Process obj = process;
			if (obj != null)
			{
				obj.Dispose();
			}
			process = null;
		}
	}
}
