using System;
using System.IO;
using System.Threading;

namespace bs
{
	public class Bs
	{
		public static bool SoftReboot()
		{
			bool flag = Adb.AdbConnected() && new Adb("shell /system/xbin/bstk/su 0 am restart", Adb.Redirect.RedirectStandardOutput).Run().Contains("Restart the system");
			new Log(S.ACTION.Reboot, flag, LogLevel.L_0).Write();
			return flag;
		}

		public static bool HardReboot()
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("reboot", Adb.Redirect.RedirectStandardOutput).Run());
			new Log(S.ACTION.Reboot, flag, LogLevel.L_0).Write();
			return flag;
		}

		public static void Start(string args = null)
		{
			string workingDirectory = Info.InstallDir;
			if (args.Equals("Android"))
			{
				args = null;
			}
			if (!string.IsNullOrEmpty(args))
			{
				args = "-vmname " + args;
			}
			if (File.Exists(Path.Combine(Info.InstallDir, P.FILE.EXE.BLUESTACKS)))
			{
				workingDirectory = Info.InstallDir;
			}
			else if (File.Exists(Path.Combine(Info.GM.InstallDir, P.FILE.EXE.BLUESTACKS)))
			{
				workingDirectory = Info.GM.InstallDir;
			}
			else if (File.Exists(Info.PartnerExePath))
			{
				workingDirectory = Path.GetDirectoryName(Info.PartnerExePath);
			}
			new Cmd(workingDirectory, P.FILE.EXE.BLUESTACKS, args).Run();
		}

		public static void StartRunApp()
		{
			new Cmd(P.FILE.EXE.HD_RUN_APP).Run();
		}

		public static void Stop()
		{
			new Cmd(P.FILE.EXE.HD_QUIT).Run();
		}

		public static bool FullStop()
		{
			bool flag = true;
			Stop();
			foreach (BsServices.NameOfService value in Enum.GetValues(typeof(BsServices.NameOfService)))
			{
				if (BsServices.GetStatus(value) != 0)
				{
					flag &= BsServices.StopService(value);
				}
			}
			new Log(S.ACTION.FULL_STOP, flag, LogLevel.L_4).Write();
			return flag;
		}

		public static bool ForceKillAll()
		{
			bool flag = true;
			flag = flag & FullStop() & BsServices.StopService(BsServices.NameOfService.BstkDrv) & BsServices.StopService(BsServices.NameOfService.BstHdDrv) & Cmd.KillProcess("HD-") & Cmd.KillProcess("Bluestacks") & Cmd.KillProcess("BlueStacks") & Cmd.KillProcess("BstkSVC");
			new Log(S.ACTION.FORCE_KILL, flag, LogLevel.L_4).Write();
			Thread.Sleep(1000);
			return flag;
		}
	}
}
