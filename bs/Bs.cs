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
			Logs.L_3(S.Action.Reboot, flag);
			return flag;
		}

		public static bool HardReboot()
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("reboot", Adb.Redirect.RedirectStandardOutput).Run());
			Logs.L_3(S.Action.Reboot, flag);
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
			if (File.Exists(Path.Combine(Info.InstallDir, P.FILE.EXE.Bluestacks)))
			{
				workingDirectory = Info.InstallDir;
			}
			else if (File.Exists(Path.Combine(Info.GM.InstallDir, P.FILE.EXE.Bluestacks)))
			{
				workingDirectory = Info.GM.InstallDir;
			}
			else if (File.Exists(Info.PartnerExePath))
			{
				workingDirectory = Path.GetDirectoryName(Info.PartnerExePath);
			}
			new Cmd(workingDirectory, P.FILE.EXE.Bluestacks, args).Run();
		}

		public static void StartRunApp()
		{
			new Cmd(P.FILE.EXE.Hd_RunApp).Run();
		}

		public static void Stop()
		{
			new Cmd(P.FILE.EXE.Hd_Quit).Run();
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
			Logs.L_4(S.Action.FULL_STOP, flag);
			try
			{
				Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
			}
			catch
			{
			}
			return flag;
		}

		public static bool ForceKillAll()
		{
			bool flag = true;
			flag = flag & FullStop() & BsServices.StopService(BsServices.NameOfService.BstkDrv) & BsServices.StopService(BsServices.NameOfService.BstHdDrv) & Cmd.KillProcess("HD-") & Cmd.KillProcess(P.FILE.EXE.BlueStacks) & Cmd.KillProcess(P.FILE.EXE.Bluestacks) & Cmd.KillProcess("BstkSVC");
			Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"HD-*\" /F");
			Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"bluestacks.exe\" /F");
			Logs.L_4(S.Action.FORCE_KILL, flag);
			Thread.Sleep(1000);
			try
			{
				Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
			}
			catch
			{
			}
			return !Global.IsBlueStacksRunning;
		}
	}
}
