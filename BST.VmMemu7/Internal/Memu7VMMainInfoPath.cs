using System;
using System.Collections.Generic;
using System.IO;
using Helpers;
using MemuHyperv;
using Microsoft.Win32;
using VirtualMachines;

namespace VmMemu7.Internal
{
	internal class Memu7VMMainInfoPath : IAnyVMMainInfoPath
	{
		internal static string Adb = "adb.exe";

		internal static string MemuManage = "MEmuManage.exe";

		internal static string Memu = "MEmu.exe";

		internal static string MemuC = "MEmuC.exe";

		internal static string MemuConsole = "MEmuConsole.exe";

		internal static string MemuHeadless = "MEmuHeadless.exe";

		private string installDir;

		private string memuHypervDir;

		private string memuDir;

		private string memuHypervVMsDir;

		private string adbExe;

		private string vboxMgrExe;

		private string memucExe;

		private string memuExe;

		private Dictionary<SharedFolders, string> dictSharedFolders;

		public string MemuDir => memuDir ?? (memuDir = Path.Combine(InstallDir, "MEmu"));

		public string MemuHypervVMsDir => memuHypervVMsDir ?? (memuHypervVMsDir = Path.Combine(InstallDir, "MEmu", "MemuHyperv VMs"));

		public string MemuHypervDir => memuHypervDir ?? (memuHypervDir = Path.Combine(InstallDir, "MEmuHyperv"));

		public string ProgramDir => MemuDir;

		public string UserDataDir => MemuHypervVMsDir;

		public string AdbExe => adbExe ?? (adbExe = Path.Combine(MemuDir, Adb));

		public string VboxMgrExe => vboxMgrExe ?? (vboxMgrExe = Path.Combine(MemuHypervDir, MemuManage));

		public string MemucExe => memucExe ?? (memucExe = Path.Combine(MemuDir, MemuC));

		public string MemuExe => memuExe ?? (memuExe = Path.Combine(MemuDir, Memu));

		private string InstallDir
		{
			get
			{
				if (string.IsNullOrEmpty(installDir))
				{
					string text = ((!NativeMethods.IsOs64Bit()) ? "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" : "SOFTWARE\\Wow6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\");
					RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text + "MEmu");
					if (registryKey != null)
					{
						installDir = registryKey.GetValue("InstallLocation", "") as string;
						if (installDir.Contains("Microvirt"))
						{
							installDir = installDir.Substring(0, installDir.LastIndexOf("Microvirt") + "Microvirt".Length);
						}
						registryKey.Close();
					}
				}
				return installDir;
			}
		}

		public string GetSharedFolderWindows(SharedFolders key)
		{
			if (dictSharedFolders == null)
			{
				dictSharedFolders = new Dictionary<SharedFolders, string>();
				foreach (ISharedFolder sharedFolder in new Memu7VBoxNoLock("MEmu").Machine.SharedFolders)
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
			case SharedFolders.Download:
				return "/sdcard/Download";
			case SharedFolders.Music:
				return "/sdcard/Music";
			case SharedFolders.Movie:
				return "/sdcard/Movies";
			case SharedFolders.Picture:
				return "/sdcard/Pictures";
			default:
				return "";
			}
		}
	}
}
