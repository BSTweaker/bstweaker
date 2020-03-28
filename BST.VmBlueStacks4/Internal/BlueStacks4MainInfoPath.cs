using System;
using System.Collections.Generic;
using System.IO;
using BstkTypeLib;
using NLog;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4MainInfoPath : IAnyVMMainInfoPath
	{
		internal static string BlueStacks = "BlueStacks.exe";

		internal static string HD_Player = "HD-Player.exe";

		internal static string Agent = "HD-Agent.exe";

		internal static string Adb = "HD-Adb.exe";

		internal static string BstkVMMgr = "BstkVMMgr.exe";

		private string programDir;

		private string userDataDir;

		private string adbExe;

		private string vboxMgrExe;

		private string blueStacksExe;

		private Dictionary<SharedFolders, string> dictSharedFolders;

		private Logger log = LogManager.GetCurrentClassLogger();

		public string ProgramDir => programDir ?? (programDir = RegistryManager.Instance.InstallDir);

		public string UserDataDir => userDataDir ?? (userDataDir = RegistryManager.Instance.DataDir);

		public string AdbExe => adbExe ?? (adbExe = Path.Combine(ProgramDir, Adb));

		public string VboxMgrExe => vboxMgrExe ?? (vboxMgrExe = Path.Combine(ProgramDir, BstkVMMgr));

		public string BlueStacksExe => blueStacksExe ?? (blueStacksExe = Path.Combine(ProgramDir, BlueStacks));

		public string GetSharedFolderWindows(SharedFolders key)
		{
			if (dictSharedFolders == null)
			{
				dictSharedFolders = new Dictionary<SharedFolders, string>();
				ISharedFolder[] sharedFolders = new BstkVBoxNoLock("Android").Machine.SharedFolders;
				foreach (ISharedFolder sharedFolder in sharedFolders)
				{
					if (Enum.TryParse<SharedFolders>(sharedFolder.Name, true, out var result))
					{
						dictSharedFolders[result] = sharedFolder.HostPath;
					}
				}
			}
			if (!dictSharedFolders.ContainsKey(key))
			{
				return "";
			}
			return dictSharedFolders[key];
		}

		public string GetSharedFolderAndroid(SharedFolders key)
		{
			switch (key)
			{
			case SharedFolders.Documents:
				return "/mnt/sdcard/windows/Documents";
			case SharedFolders.Pictures:
				return "/mnt/sdcard/windows/Pictures";
			case SharedFolders.InputMapper:
				return "/mnt/sdcard/windows/InputMapper";
			case SharedFolders.BstSharedFolder:
				return "/mnt/sdcard/windows/BstSharedFolder";
			default:
				return "";
			}
		}
	}
}
