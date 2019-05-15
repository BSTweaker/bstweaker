using System;
using System.IO;
using System.Threading;

namespace bs
{
	public class Bs
	{
		public static bool SoftReboot()
		{
			bool flag = Adb.AdbConnected() && new Adb("shell " + Global.su0 + " am restart", Adb.Redirect.RedirectStandardOutput).Run().Contains("Restart the system");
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
			string workingDirectory = RegistryManager.Instance.InstallDir;
			if (args.Equals("Android"))
			{
				args = null;
			}
			if (!string.IsNullOrEmpty(args))
			{
				args = "-vmname " + args;
			}
			if (File.Exists(Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.Bluestacks)))
			{
				workingDirectory = RegistryManager.Instance.InstallDir;
			}
			else if (File.Exists(Path.Combine(Info.GM.InstallDir, P.FILE.EXE.Bluestacks)))
			{
				workingDirectory = Info.GM.InstallDir;
			}
			else if (File.Exists(RegistryManager.Instance.PartnerExePath))
			{
				workingDirectory = Path.GetDirectoryName(RegistryManager.Instance.PartnerExePath);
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
			bool flag = false;
			try
			{
				flag = true;
				Stop();
				foreach (NameOfService value in Enum.GetValues(typeof(NameOfService)))
				{
					if (BsServices.GetStatus(value) != 0)
					{
						flag &= BsServices.StopService(value);
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FULL_STOP, e);
				flag = false;
			}
			Logs.L_4(S.Action.FULL_STOP, flag);
			return flag;
		}

		public static bool ForceKillAll()
		{
			try
			{
				FullStop();
				BsServices.StopService(NameOfService.BstkDrv);
				BsServices.StopService(NameOfService.BstHdDrv);
				BsServices.StopService(NameOfService.BlueStacksDrv);
				Cmd.KillProcess("HD-");
				Cmd.KillProcess(P.FILE.EXE.BlueStacks);
				Cmd.KillProcess(P.FILE.EXE.Bluestacks);
				Cmd.KillProcess(P.FILE.EXE.BstkSvc);
				Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"HD-*\" /F");
				Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"bstksvc.exe\" /F");
				Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"bluestacks.exe\" /F");
				Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"Bluestacks.exe\" /F");
				Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"BluestacksGP.exe\" /F");
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FORCE_KILL, e);
			}
			Thread.Sleep(1000);
			Global.Instance.IsBlueStacksRunningUpdateStatus();
			bool flag = !Global.Instance.IsBlueStacksRunning;
			Logs.L_4(S.Action.FORCE_KILL, flag);
			return flag;
		}
	}
}
