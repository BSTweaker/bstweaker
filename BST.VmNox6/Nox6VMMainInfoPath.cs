using System;
using System.Collections.Generic;
using System.IO;
using Helpers;
using Microsoft.Win32;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMMainInfoPath : IAnyVMMainInfoPath
	{
		internal static string Adb = "nox_adb.exe";

		internal static string MemuManage = "MEmuManage.exe";

		internal static string Nox = "Nox.exe";

		internal static string NoxConsole = "NoxConsole.exe";

		private string installDir;

		private string bignoxVMsDir;

		private string adbExe;

		private string vboxMgrExe;

		private string noxConsoleExe;

		private string noxExe;

		private Dictionary<SharedFolders, string> dictSharedFolders;

		public string ProgramDir => InstallDir;

		public string UserDataDir => BignoxVMsDir;

		public string BignoxVMsDir => bignoxVMsDir ?? (bignoxVMsDir = Path.Combine(InstallDir, "BignoxVMS"));

		public string AdbExe => adbExe ?? (adbExe = Path.Combine(ProgramDir, Adb));

		public string NoxConsoleExe => noxConsoleExe ?? (noxConsoleExe = Path.Combine(ProgramDir, NoxConsole));

		public string NoxExe => noxExe ?? (noxExe = Path.Combine(ProgramDir, Nox));

		private string InstallDir
		{
			get
			{
				if (string.IsNullOrEmpty(installDir))
				{
					try
					{
						string text = ((!NativeMethods.IsOs64Bit()) ? "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" : "SOFTWARE\\Wow6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\");
						RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text + "Nox");
						if (registryKey != null)
						{
							installDir = (registryKey.GetValue("DisplayIcon", "") as string)?.Trim('"');
							if (File.Exists(installDir))
							{
								installDir = Path.GetDirectoryName(installDir);
							}
							registryKey.Close();
						}
					}
					catch
					{
					}
				}
				return installDir;
			}
		}

		public string VboxMgrExe
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public string GetSharedFolderWindows(SharedFolders key)
		{
			if (dictSharedFolders == null)
			{
				dictSharedFolders = new Dictionary<SharedFolders, string>();
				string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Nox_share");
				string text = Path.Combine(path, "OtherShare");
				if (Directory.Exists(text))
				{
					dictSharedFolders[SharedFolders.Others] = text;
				}
				string text2 = Path.Combine(path, "AppShare");
				if (Directory.Exists(text2))
				{
					dictSharedFolders[SharedFolders.Apps] = text2;
				}
				string text3 = Path.Combine(path, "ImageShare");
				if (Directory.Exists(text3))
				{
					dictSharedFolders[SharedFolders.Images] = text3;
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
			case SharedFolders.Others:
				return "/mnt/shell/emulated/0/Others";
			case SharedFolders.Apps:
				return "/mnt/shell/emulated/0/Apps";
			case SharedFolders.Images:
				return "/mnt/shell/emulated/0/Images";
			default:
				return "";
			}
		}
	}
}
