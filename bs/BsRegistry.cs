using System;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace bs
{
	public class BsRegistry
	{
		public class BsRegSummary
		{
			private string regPath;

			private RegistryValueKind regKind;

			private string regParameter;

			public string RegPath
			{
				get
				{
					return regPath;
				}
				set
				{
					regPath = value;
				}
			}

			public RegistryValueKind RegKind
			{
				get
				{
					return regKind;
				}
				set
				{
					regKind = value;
				}
			}

			public string RegParameter
			{
				get
				{
					return regParameter;
				}
				set
				{
					regParameter = value;
				}
			}

			public BsRegSummary(string regPath, string regParameter, RegistryValueKind regKind)
			{
				this.regPath = regPath;
				this.regParameter = regParameter;
				this.regKind = regKind;
			}

			public new string ToString()
			{
				return RegPath + "\\" + RegParameter;
			}
		}

		public static string PATH_TO_BLUESTACKS
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg);
			}
		}

		public static string PATH_TO_UPDATER
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Updater");
			}
		}

		public static string PATH_TO_BLUESTACKS_GP
		{
			get
			{
				if (!Environment.Is64BitOperatingSystem)
				{
					return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksGPReg);
				}
				return Path.Combine("SOFTWARE", "WOW6432Node", BSTweakerReg.BlueStacksGPReg);
			}
		}

		public static string PATH_TO_ANDROID
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid);
			}
		}

		internal static string PATH_TO_GUEST
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests");
			}
		}

		internal static string PATH_TO_CONFIG
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "Config");
			}
		}

		internal static string PATH_TO_NEW_CONFIG
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Config");
			}
		}

		internal static string PATH_TO_FRAME_BUFFER_0
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "FrameBuffer", "0");
			}
		}

		internal static string PATH_TO_BLOCK_DEVICE_0
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", (Global.BlueStacks35 | Global.BlueStacks3N) ? "Android" : BSTweakerReg.BlueStacksAndroid, "BlockDevice", "0");
			}
		}

		internal static string PATH_TO_BLOCK_DEVICE_1
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "BlockDevice", "1");
			}
		}

		internal static string PATH_TO_BLOCK_DEVICE_2
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "BlockDevice", "2");
			}
		}

		internal static string PATH_TO_BLOCK_DEVICE_3
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "BlockDevice", "3");
			}
		}

		internal static string PATH_TO_SHARED_FOLDER_0
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "SharedFolder", "0");
			}
		}

		internal static string PATH_TO_SHARED_FOLDER_5
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "SharedFolder", "5");
			}
		}

		internal static string PATH_TO_SHARED_FOLDER_1
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "SharedFolder", "1");
			}
		}

		internal static string PATH_TO_SHARED_FOLDER_3
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "Guests", BSTweakerReg.BlueStacksAndroid, "SharedFolder", "3");
			}
		}

		internal static string PATH_TO_BLUESTACKS_GAME_MANAGER
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "BlueStacksGameManager");
			}
		}

		internal static string PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "BlueStacksGameManager", "Config");
			}
		}

		internal static string PATH_TO_BLUESTACKS_GAME_MANAGER_USER
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "BlueStacksGameManager", "User");
			}
		}

		internal static string PATH_TO_BLUESTACKS_USER
		{
			get
			{
				return Path.Combine("SOFTWARE", BSTweakerReg.BlueStacksReg, "User");
			}
		}

		internal static string PATH_TO_ANDROID_GP
		{
			get
			{
				return Path.Combine(PATH_TO_BLUESTACKS_GP, BSTweakerReg.BlueStacksAndroid);
			}
		}

		internal static BsRegSummary DownloadedUpdateFile
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GP, "DownloadedUpdateFile", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary CLIENT_INSTALL_DIR
		{
			get
			{
				return new BsRegSummary(Global.BlueStacks4Pre ? Path.Combine(PATH_TO_BLUESTACKS, "Client") : PATH_TO_BLUESTACKS_GP, "ClientInstallDir", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary CLIENT_VERSION
		{
			get
			{
				return new BsRegSummary(Global.BlueStacks4Pre ? PATH_TO_BLUESTACKS : PATH_TO_BLUESTACKS_GP, "ClientVersion", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary INSTALL_DIR
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS, "InstallDir", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary DATA_DIR
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS, "DataDir", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary LOG_DIR
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS, "LogDir", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary USER_DEFINED_DIR
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS, "UserDefinedDir", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary USER_GUID
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS, "USER_GUID", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary VERSION
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS, "Version", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary BOOT_PARAMETERS
		{
			get
			{
				return new BsRegSummary(PATH_TO_ANDROID, "BootParameters", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GL_RENDER_MODE
		{
			get
			{
				return new BsRegSummary(PATH_TO_CONFIG, "GlRenderMode", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary OPEN_SENSOR_DEVICE_ID
		{
			get
			{
				return new BsRegSummary(PATH_TO_CONFIG, "OpenSensorDeviceId", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GPS_LATITUDE
		{
			get
			{
				return new BsRegSummary(PATH_TO_CONFIG, "GpsLatitude", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GPS_LONGITUDE
		{
			get
			{
				return new BsRegSummary(PATH_TO_CONFIG, "GpsLongitude", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GPS_SOURCE
		{
			get
			{
				return new BsRegSummary(PATH_TO_CONFIG, "GpsSource", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary PARTNER_EXE_PATH
		{
			get
			{
				return new BsRegSummary(PATH_TO_NEW_CONFIG, "PartnerExePath", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary SYSTEM_GUID
		{
			get
			{
				return new BsRegSummary(PATH_TO_NEW_CONFIG, "SYSTEM_GUID", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary SYSTEM_UUID
		{
			get
			{
				return new BsRegSummary(PATH_TO_NEW_CONFIG, "SYSTEM_UUID", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GUEST_WIDTH
		{
			get
			{
				return new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestWidth", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GUEST_HEIGHT
		{
			get
			{
				return new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestHeight", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GUEST_OPENGL_WIDTH
		{
			get
			{
				return new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestOpenGlWidth", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GUEST_OPENGL_HEIGHT
		{
			get
			{
				return new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestOpenGlHeight", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary WINDOW_WIDTH
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "GMWidth", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary WINDOW_HEIGHT
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "GMHeight", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary DEFAULT_GM_WIDTH
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "DefaultGMWidth", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary DEFAULT_GM_HEIGHT
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "DefaultGMHeight", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GM_IS_FIRST_TIME_LAUNCH
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "IsFirstTimeLaunch", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GM_ONE_TIME_SETUP_DONE
		{
			get
			{
				return new BsRegSummary(Global.BlueStacks4Pre ? PATH_TO_CONFIG : PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "OneTimeSetupDone", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GM_USER_AVATAR_URL
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "AvatarUrl", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GM_USER_NICKNAME
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "Nickname", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GM_USER_REGISTERED_EMAIL
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "RegisteredEmail", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GM_USER_TOKEN
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "Token", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GM_IS_PREMIUM
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "IsPremium", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary IS_PREMIUM
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_USER, "IsPremium", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary TOKEN
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_USER, "Token", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary GM_IS_UPGRADED
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "IsUpgraded", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GM_IS_USER_SIGNED_IN
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "IsUserSignedIn", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary Shared_FOLDER_1_Path
		{
			get
			{
				return new BsRegSummary(PATH_TO_SHARED_FOLDER_1, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary Shared_FOLDER_3_Path
		{
			get
			{
				return new BsRegSummary(PATH_TO_SHARED_FOLDER_3, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary IsOneTimeSetupDone
		{
			get
			{
				return new BsRegSummary(Global.BlueStacks4Pre ? PATH_TO_CONFIG : PATH_TO_ANDROID_GP, "IsOneTimeSetupDone", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary VmList
		{
			get
			{
				return new BsRegSummary(PATH_TO_NEW_CONFIG, "VmList", RegistryValueKind.MultiString);
			}
		}

		internal static BsRegSummary RAM
		{
			get
			{
				return new BsRegSummary(PATH_TO_ANDROID, "Memory", RegistryValueKind.DWord);
			}
		}

		internal static BsRegSummary GM_INSTALL_DIR
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER, "InstallDir", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary INITRD
		{
			get
			{
				return new BsRegSummary(PATH_TO_ANDROID, "Initrd", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary KERNEL
		{
			get
			{
				return new BsRegSummary(PATH_TO_ANDROID, "Kernel", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary DEVICE_0
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLOCK_DEVICE_0, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary DEVICE_1
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLOCK_DEVICE_1, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary DEVICE_2
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLOCK_DEVICE_2, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary DEVICE_3
		{
			get
			{
				return new BsRegSummary(PATH_TO_BLOCK_DEVICE_3, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary Shared_FOLDER_0
		{
			get
			{
				return new BsRegSummary(PATH_TO_SHARED_FOLDER_0, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary Shared_FOLDER_5
		{
			get
			{
				return new BsRegSummary(PATH_TO_SHARED_FOLDER_5, "Path", RegistryValueKind.String);
			}
		}

		internal static BsRegSummary ManifestUrl
		{
			get
			{
				return new BsRegSummary(PATH_TO_UPDATER, "ManifestUrl", RegistryValueKind.String);
			}
		}

		public static BsRegSummary Forced
		{
			get
			{
				return new BsRegSummary(PATH_TO_UPDATER, "Forced", RegistryValueKind.DWord);
			}
		}

		public static object Read(BsRegSummary bsRegSummary, bool NeedLog = true)
		{
			object obj = string.Empty;
			try
			{
				using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
				{
					using (RegistryKey registryKey2 = registryKey.OpenSubKey(bsRegSummary.RegPath, false))
					{
						if (registryKey2 != null)
						{
							obj = ((registryKey2.GetValue(bsRegSummary.RegParameter, null) == null) ? string.Empty : registryKey2.GetValue(bsRegSummary.RegParameter));
							registryKey2.Close();
						}
						if (registryKey != null)
						{
							registryKey.Close();
						}
					}
				}
			}
			catch (Exception e)
			{
				if (!bsRegSummary.RegPath.Contains("BSTweaker") && NeedLog)
				{
					Logs.E(S.Action.READ, bsRegSummary.ToString(), e);
				}
			}
			if (NeedLog)
			{
				Logs.L_3(S.Action.READ, bsRegSummary.ToString(), obj, !string.IsNullOrEmpty(obj.ToString()));
			}
			return obj;
		}

		public static bool IsBsExist(BsRegSummary bsRegSummary)
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
				{
					using (RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE", false))
					{
						string[] subKeyNames = registryKey2.GetSubKeyNames();
						int startIndex = bsRegSummary.RegPath.LastIndexOf('\\');
						string value = bsRegSummary.RegPath.Substring(startIndex).Replace("\\", "");
						if (subKeyNames.Contains(value))
						{
							flag2 = true;
						}
					}
				}
				if (flag2)
				{
					using (RegistryKey registryKey3 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
					{
						using (RegistryKey registryKey4 = registryKey3.OpenSubKey(bsRegSummary.RegPath, false))
						{
							if (!(registryKey4.GetValue(bsRegSummary.RegParameter, "not found").ToString() == "not found"))
							{
								flag = true;
							}
							registryKey4.Close();
							if (registryKey3 != null)
							{
								registryKey3.Close();
							}
						}
					}
				}
			}
			catch
			{
			}
			Logs.L_3(S.Action.READ, bsRegSummary.ToString(), flag, !string.IsNullOrEmpty(flag.ToString()));
			return flag;
		}

		public static bool IsExist(BsRegSummary bsRegSummary)
		{
			bool flag = false;
			try
			{
				using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
				{
					using (RegistryKey registryKey2 = registryKey.OpenSubKey(bsRegSummary.RegPath, false))
					{
						if (!(registryKey2.GetValue(bsRegSummary.RegParameter, "not found").ToString() == "not found"))
						{
							flag = true;
						}
						registryKey2.Close();
						if (registryKey != null)
						{
							registryKey.Close();
						}
					}
				}
			}
			catch
			{
			}
			Logs.L_3(S.Action.READ, bsRegSummary.ToString(), flag, !string.IsNullOrEmpty(flag.ToString()));
			return flag;
		}

		internal static bool Write(BsRegSummary bsRegSummary, object value, bool NeedLog = true)
		{
			bool flag = false;
			if (value != null)
			{
				try
				{
					using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
					{
						using (RegistryKey registryKey2 = registryKey.CreateSubKey(bsRegSummary.RegPath))
						{
							registryKey2.SetValue(bsRegSummary.RegParameter, value, bsRegSummary.RegKind);
							registryKey2.Close();
							if (registryKey != null)
							{
								registryKey.Close();
							}
							flag = true;
						}
					}
				}
				catch (Exception e)
				{
					Logs.E(S.Action.WRITE, bsRegSummary.ToString(), e);
				}
				if (NeedLog)
				{
					Logs.L_3(S.Action.WRITE, bsRegSummary.ToString(), value, flag);
				}
			}
			return flag;
		}

		public static bool Delete(BsRegSummary bsRegSummary, bool NeedLog = true)
		{
			bool flag = false;
			try
			{
				using (RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(bsRegSummary.RegPath, true))
					{
						if (!string.IsNullOrEmpty(registryKey.GetValue(bsRegSummary.RegParameter, "").ToString()))
						{
							registryKey.DeleteValue(bsRegSummary.RegParameter);
						}
						registryKey.Close();
						flag = true;
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.WRITE, bsRegSummary.ToString(), e);
			}
			if (NeedLog)
			{
				Logs.L_3(S.Action.DELETE, bsRegSummary.ToString(), flag);
			}
			return flag;
		}
	}
}
