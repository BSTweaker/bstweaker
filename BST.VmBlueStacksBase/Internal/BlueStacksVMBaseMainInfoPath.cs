using System;
using System.Collections.Generic;
using System.IO;
using BstkTypeLib;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseMainInfoPath : IAnyVMMainInfoPath
	{
		internal static string BlueStacks = "BlueStacks.exe";

		internal static string HD_Player = "HD-Player.exe";

		internal static string Agent = "HD-Agent.exe";

		internal static string Adb = "HD-Adb.exe";

		internal static string BstkVMMgr = "BstkVMMgr.exe";

		internal static string HdCommon = "HD-Common.dll";

		private string programDir;

		private string userDataDir;

		private string userDefinedDir;

		private string adbExe;

		private string vboxMgrExe;

		private string blueStacksExe;

		private string hdCommonDll;

		private Dictionary<SharedFolders, string> dictSharedFolders;

		private Logger log = LogManager.GetCurrentClassLogger();

		public string ProgramDir => programDir ?? (programDir = RegistryManager.Instance.InstallDir);

		public string UserDataDir => userDataDir ?? (userDataDir = RegistryManager.Instance.DataDir);

		public string UserDefinedDir => userDefinedDir ?? (userDefinedDir = RegistryManager.Instance.UserDefinedDir);

		public string AdbExe => adbExe ?? (adbExe = Path.Combine(ProgramDir, Adb));

		public string VboxMgrExe => vboxMgrExe ?? (vboxMgrExe = Path.Combine(ProgramDir, BstkVMMgr));

		public string BlueStacksExe => blueStacksExe ?? (blueStacksExe = Path.Combine(ProgramDir, BlueStacks));

		public string HdPlayerExe => blueStacksExe ?? (blueStacksExe = Path.Combine(ProgramDir, HdPlayerExe));

		public string HdCommonDll => hdCommonDll ?? (hdCommonDll = Path.Combine(Path.GetDirectoryName(RegistryManager.Instance.PartnerExePath), "HD-Common.dll"));

		protected virtual Dictionary<SharedFolders, string> GetSharedFolder
		{
			get
			{
				Dictionary<SharedFolders, string> dictionary = new Dictionary<SharedFolders, string>();
				ISharedFolder[] sharedFolders = new BstkVBoxNoLock(BlueStacksVMBaseMain.DefaultName.StartsWith("Nougat") ? (BlueStacksVMBaseMain.DefaultName + 32.ToString()) : BlueStacksVMBaseMain.DefaultName).Machine.SharedFolders;
				foreach (ISharedFolder sharedFolder in sharedFolders)
				{
					if (Enum.TryParse<SharedFolders>(sharedFolder.Name, true, out var result))
					{
						dictionary[result] = sharedFolder.HostPath;
					}
				}
				return dictionary;
			}
		}

		public BlueStacksVMBaseMainInfoPath()
		{
		}

		public string GetSharedFolderWindows(SharedFolders key)
		{
			if (dictSharedFolders == null)
			{
				dictSharedFolders = GetSharedFolder;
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
				return "/mnt/windows/Documents";
			case SharedFolders.Pictures:
				return "/mnt/windows/Pictures";
			case SharedFolders.InputMapper:
				return "/mnt/windows/InputMapper";
			case SharedFolders.BstSharedFolder:
				return "/mnt/windows/BstSharedFolder";
			default:
				return "";
			}
		}
	}
}
