using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace bs
{
	public class Adb
	{
		public enum Redirect
		{
			RedirectStandardOutput,
			RedirectStandardError
		}

		public enum State
		{
			offline,
			device,
			unknown,
			Connected,
			NotConnected
		}

		private static bool realPhone = false;

		private static string specificDevice;

		private ProcessStartInfo psi;

		private Redirect redirect;

		public static bool RealPhone
		{
			get
			{
				return realPhone;
			}
			set
			{
				realPhone = value;
			}
		}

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
				FileName = Path.Combine(P.DIR.BS.InstallDir, P.FILE.EXE.Hd_Adb),
				Arguments = string.Format("{0} {1} {2}", RealPhone ? "-d" : "-e", string.IsNullOrEmpty(SpecificDevice) ? "" : ("-s " + SpecificDevice), arguments),
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			};
			this.redirect = redirect;
		}

		public string Run(bool FullLog = false)
		{
			try
			{
				Process process = Process.Start(psi);
				string text = (redirect.Equals(Redirect.RedirectStandardOutput) ? process.StandardOutput.ReadToEnd().Trim() : process.StandardError.ReadToEnd().Trim());
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Replace("WARNING: linker: libvc1dec_sa.ca7.so has text relocations. This is wasting memory and is a security risk. Please fix.", "");
					text = text.Replace("WARNING: linker: app_process has text relocations. This is wasting memory and is a security risk. Please fix.", "");
					if (text != "device" && (!text.Contains("daemon") || FullLog))
					{
						Logs.L_3(S.ACTION.ADB + " Run", text.Trim());
					}
				}
				return text.Trim();
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
				return string.Empty;
			}
		}

		public string RunWOLog()
		{
			try
			{
				Process process = Process.Start(psi);
				return (redirect.Equals(Redirect.RedirectStandardOutput) ? process.StandardOutput.ReadToEnd().Trim() : process.StandardError.ReadToEnd().Trim()).Replace("WARNING: linker: libvc1dec_sa.ca7.so has text relocations. This is wasting memory and is a security risk. Please fix.", string.Empty).Replace("WARNING: linker: app_process has text relocations. This is wasting memory and is a security risk. Please fix.", string.Empty).Trim();
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
				return string.Empty;
			}
		}

		public void RunWORead()
		{
			try
			{
				psi.RedirectStandardOutput = false;
				psi.RedirectStandardError = false;
				Process.Start(psi);
				Logs.L_3(S.ACTION.ADB + " NoRead", psi.Arguments);
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
			}
		}

		public static State AdbStatus()
		{
			string text = new Adb(S.ADB.DEVICES, Redirect.RedirectStandardOutput).Run().Replace("devices", "");
			State state = ((!text.Contains("localhost") || !text.Contains(State.device.ToString())) ? State.NotConnected : State.Connected);
			Logs.L_00(S.ACTION.ADB, S.ADB.GET_STATE, state, true);
			return state;
		}

		public static bool AdbConnected()
		{
			return AdbStatus() == State.Connected;
		}

		public static void KillAdb()
		{
			new Adb(S.ADB.KILL_SERVER, Redirect.RedirectStandardOutput).Run();
			Logs.L_00(S.ACTION.ADB, S.ADB.KILL_SERVER, true);
		}

		public static void ConnectTcp()
		{
			new Adb("connect " + SpecificDevice, Redirect.RedirectStandardOutput).Run();
			Logs.L_3(S.ACTION.ADB, SpecificDevice, true);
		}

		public static string Process_Count(string ProcessName, int line)
		{
			return new Adb("shell \"ps | grep " + ProcessName + " | wc | awk '{print $1}'\"", Redirect.RedirectStandardOutput).Run();
		}

		public static List<string> ListProcessPIDOld(string ProcessName)
		{
			List<string> list = new List<string>();
			string text = new Adb("shell \"ps | grep " + ProcessName + " | awk '{print $2}'\"", Redirect.RedirectStandardOutput).Run();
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
			string text = new Adb("shell cat /sdcard/" + ProcessName + ".txt", Redirect.RedirectStandardOutput).Run();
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

		public static bool InitShMaker(string ProcessName)
		{
			bool flag = false;
			if (AdbConnected())
			{
				new Adb("shell /system/xbin/bstk/su 0 mount -o remount,rw /system", Redirect.RedirectStandardOutput).Run();
				new Adb("shell /system/xbin/bstk/su 0 touch /system/etc/init.sh", Redirect.RedirectStandardOutput).Run();
				new Adb("shell /system/xbin/bstk/su 0 chmod 777 /system/etc/init.sh", Redirect.RedirectStandardOutput).Run();
				flag = string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 echo -e \\'#!/system/bin/sh\\\\n# $(date). Process:" + ProcessName + " count\\\\n/system/xbin/bstk/su 0 ps \\| grep " + ProcessName + " \\| awk \\\\047{print \\$2}\\\\047 \\> /data/" + ProcessName + ".txt\\' > /system/etc/init.sh\"", Redirect.RedirectStandardOutput).Run());
			}
			Logs.L_3(S.ActionEnum.InitMaker, flag);
			return flag;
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
				new Adb("shell \"ps | grep " + ProcessName + " | awk '{print $2}' " + text + " |  xargs  /system/xbin/bstk/su 0 kill\"", Redirect.RedirectStandardOutput).Run();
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
	}
}
