using System;
using System.Collections.Generic;
using System.IO;
using Helpers;
using Microsoft.Win32;
using Newtonsoft.Json;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseMainInfoPath : IAnyVMMainInfoPath
	{
		internal static string Adb = "adb.exe";

		internal static string DnPlayer = "dnplayer.exe";

		internal static string Ldconsole = "ldconsole.exe";

		internal static string Ld = "ld.exe";

		private string installDir;

		private string vmsDir;

		private string adbExe;

		private string ldConsoleExe;

		private string ldExe;

		private string dnPlayerExe;

		private Dictionary<SharedFolders, string> dictSharedFolders;

		protected abstract string RegName { get; }

		protected abstract string RegName2 { get; }

		public string VMsDir => vmsDir ?? (vmsDir = Path.Combine(InstallDir, "vms"));

		public string ProgramDir => InstallDir;

		public string UserDataDir => VMsDir;

		public string AdbExe => adbExe ?? (adbExe = Path.Combine(ProgramDir, Adb));

		public string LDConsoleExe => ldConsoleExe ?? (ldConsoleExe = Path.Combine(ProgramDir, Ldconsole));

		public string LDExe => ldExe ?? (ldExe = Path.Combine(ProgramDir, Ld));

		public string DnPlayerExe => dnPlayerExe ?? (dnPlayerExe = Path.Combine(ProgramDir, DnPlayer));

		private string InstallDir
		{
			get
			{
				if (string.IsNullOrEmpty(installDir))
				{
					string text = ((!NativeMethods.IsOs64Bit()) ? "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" : "SOFTWARE\\Wow6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\");
					RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text + RegName);
					if (registryKey == null && RegName2 != null)
					{
						registryKey = Registry.LocalMachine.OpenSubKey(text + RegName2);
					}
					if (registryKey != null)
					{
						installDir = registryKey.GetValue("DisplayIcon", "") as string;
						if (File.Exists(installDir))
						{
							installDir = Path.GetDirectoryName(installDir);
						}
						registryKey.Close();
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

		public LDPlayerVMBaseMainInfoPath()
		{
		}

		public string GetSharedFolderWindows(SharedFolders key)
		{
			dictSharedFolders = null;
			if (dictSharedFolders == null)
			{
				dictSharedFolders = new Dictionary<SharedFolders, string>();
				Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(Path.Combine(vmsDir, "config", "leidian0.config")));
				if (dictionary.TryGetValue("statusSettings.sharedApplications", out var value))
				{
					dictSharedFolders[SharedFolders.Applications] = value.ToString();
				}
				if (dictionary.TryGetValue("statusSettings.sharedPictures", out var value2))
				{
					dictSharedFolders[SharedFolders.Pictures] = value2.ToString();
				}
				if (dictionary.TryGetValue("statusSettings.sharedMisc", out var value3))
				{
					dictSharedFolders[SharedFolders.Misc] = value3.ToString();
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
			case SharedFolders.Applications:
				return "/sdcard/Download";
			case SharedFolders.Pictures:
				return "/sdcard/Pictures";
			case SharedFolders.Misc:
				return "/sdcard/Misc";
			default:
				return "";
			}
		}
	}
}
