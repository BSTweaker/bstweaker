using System;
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
				FileName = Path.Combine(P.DIR.INSTALL_DIR, P.FILE.EXE.HD_ADB),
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
					text = text.Replace("WARNING: linker: libvc1dec_sa.ca7.so has text relocations. This is wasting memory and is a security risk. Please fix.", string.Empty);
					text = text.Replace("WARNING: linker: app_process has text relocations. This is wasting memory and is a security risk. Please fix.", string.Empty);
					if (text != "device" && (!text.Contains("daemon") || FullLog))
					{
						new Log(S.ACTION.ADB, text, LogLevel.L_0).Write();
					}
				}
				return text.Trim();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e).Write();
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
				new LogCatch(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e).Write();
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
				new Log(S.ACTION.ADB, psi.Arguments, LogLevel.L_0).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e).Write();
			}
		}

		public static State AdbStatus()
		{
			State state = ((!new Adb(S.ADB.GET_STATE, Redirect.RedirectStandardOutput).Run().Contains(State.device.ToString())) ? State.NotConnected : State.Connected);
			new Log(S.ACTION.ADB, S.ADB.GET_STATE, state, true, LogLevel.L_00).Write();
			return state;
		}

		public static bool AdbConnected()
		{
			return AdbStatus() == State.Connected;
		}

		public static void KillAdb()
		{
			new Adb(S.ADB.KILL_SERVER, Redirect.RedirectStandardError).Run();
			new Log(S.ACTION.ADB, S.ADB.KILL_SERVER, true, LogLevel.L_00).Write();
		}

		public static void ConnectTcp()
		{
			new Adb("connect " + SpecificDevice, Redirect.RedirectStandardError).Run();
			new Log(S.ACTION.ADB, SpecificDevice, true, LogLevel.L_0).Write();
		}
	}
}
