using System;
using System.IO;
using Microsoft.Win32;

namespace bs
{
	internal class BsRegistry
	{
		internal class BsRegSummary
		{
			private string regPath;

			private RegistryValueKind regKind;

			private string regParameter;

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

		private static string PATH_TO_BLUESTACKS = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg);

		private static string PATH_TO_BLUESTACKS_GP = Path.Combine("SOFTWARE", "WOW6432Node", BSTweaker.BlueStacksGPReg);

		private static string PATH_TO_ANDROID = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android");

		private static string PATH_TO_CONFIG = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "Config");

		private static string PATH_TO_NEW_CONFIG = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Config");

		private static string PATH_TO_FRAME_BUFFER_0 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "FrameBuffer", "0");

		private static string PATH_TO_BLOCK_DEVICE_0 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "BlockDevice", "0");

		private static string PATH_TO_BLOCK_DEVICE_1 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "BlockDevice", "1");

		private static string PATH_TO_BLOCK_DEVICE_2 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "BlockDevice", "2");

		private static string PATH_TO_BLOCK_DEVICE_3 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "BlockDevice", "3");

		private static string PATH_TO_SHARED_FOLDER_0 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "SharedFolder", "0");

		private static string PATH_TO_SHARED_FOLDER_5 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "SharedFolder", "5");

		private static string PATH_TO_SHARED_FOLDER_1 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "SharedFolder", "1");

		private static string PATH_TO_SHARED_FOLDER_3 = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "Guests", "Android", "SharedFolder", "3");

		private static string PATH_TO_BLUESTACKS_GAME_MANAGER = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "BlueStacksGameManager");

		private static string PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "BlueStacksGameManager", "Config");

		private static string PATH_TO_BLUESTACKS_GAME_MANAGER_USER = Path.Combine("SOFTWARE", BSTweaker.BlueStacksReg, "BlueStacksGameManager", "User");

		private static string PATH_TO_ANDROID_GP = Path.Combine(PATH_TO_BLUESTACKS_GP, "Android");

		internal static BsRegSummary INSTALL_DIR = new BsRegSummary(PATH_TO_BLUESTACKS, "InstallDir", RegistryValueKind.String);

		internal static BsRegSummary DATA_DIR = new BsRegSummary(PATH_TO_BLUESTACKS, "DataDir", RegistryValueKind.String);

		internal static BsRegSummary LOG_DIR = new BsRegSummary(PATH_TO_BLUESTACKS, "LogDir", RegistryValueKind.String);

		internal static BsRegSummary USER_DEFINED_DIR = new BsRegSummary(PATH_TO_BLUESTACKS, "UserDefinedDir", RegistryValueKind.String);

		internal static BsRegSummary USER_GUID = new BsRegSummary(PATH_TO_BLUESTACKS, "USER_GUID", RegistryValueKind.String);

		internal static BsRegSummary VERSION = new BsRegSummary(PATH_TO_BLUESTACKS, "Version", RegistryValueKind.String);

		internal static BsRegSummary CLIENT_VERSION = new BsRegSummary(PATH_TO_BLUESTACKS_GP, "ClientVersion", RegistryValueKind.String);

		internal static BsRegSummary BOOT_PARAMETERS = new BsRegSummary(PATH_TO_ANDROID, "BootParameters", RegistryValueKind.String);

		internal static BsRegSummary RAM = new BsRegSummary(PATH_TO_ANDROID, "Memory", RegistryValueKind.DWord);

		internal static BsRegSummary GL_RENDER_MODE = new BsRegSummary(PATH_TO_CONFIG, "GlRenderMode", RegistryValueKind.DWord);

		internal static BsRegSummary OPEN_SENSOR_DEVICE_ID = new BsRegSummary(PATH_TO_CONFIG, "OpenSensorDeviceId", RegistryValueKind.String);

		internal static BsRegSummary GPS_LATITUDE = new BsRegSummary(PATH_TO_CONFIG, "GpsLatitude", RegistryValueKind.String);

		internal static BsRegSummary GPS_LONGITUDE = new BsRegSummary(PATH_TO_CONFIG, "GpsLongitude", RegistryValueKind.String);

		internal static BsRegSummary GPS_SOURCE = new BsRegSummary(PATH_TO_CONFIG, "GpsSource", RegistryValueKind.DWord);

		internal static BsRegSummary PARTNER_EXE_PATH = new BsRegSummary(PATH_TO_NEW_CONFIG, "PartnerExePath", RegistryValueKind.String);

		internal static BsRegSummary SYSTEM_GUID = new BsRegSummary(PATH_TO_NEW_CONFIG, "SYSTEM_GUID", RegistryValueKind.String);

		internal static BsRegSummary SYSTEM_UUID = new BsRegSummary(PATH_TO_NEW_CONFIG, "SYSTEM_UUID", RegistryValueKind.String);

		internal static BsRegSummary GUEST_WIDTH = new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestWidth", RegistryValueKind.DWord);

		internal static BsRegSummary GUEST_HEIGHT = new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestHeight", RegistryValueKind.DWord);

		internal static BsRegSummary GUEST_OPENGL_WIDTH = new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestOpenGlWidth", RegistryValueKind.DWord);

		internal static BsRegSummary GUEST_OPENGL_HEIGHT = new BsRegSummary(PATH_TO_FRAME_BUFFER_0, "GuestOpenGlHeight", RegistryValueKind.DWord);

		internal static BsRegSummary WINDOW_WIDTH = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "GMWidth", RegistryValueKind.DWord);

		internal static BsRegSummary WINDOW_HEIGHT = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "GMHeight", RegistryValueKind.DWord);

		internal static BsRegSummary DEFAULT_GM_WIDTH = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "DefaultGMWidth", RegistryValueKind.DWord);

		internal static BsRegSummary DEFAULT_GM_HEIGHT = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "DefaultGMHeight", RegistryValueKind.DWord);

		internal static BsRegSummary GM_IS_FIRST_TIME_LAUNCH = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "IsFirstTimeLaunch", RegistryValueKind.DWord);

		internal static BsRegSummary GM_ONE_TIME_SETUP_DONE = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_CONFIG, "OneTimeSetupDone", RegistryValueKind.DWord);

		internal static BsRegSummary GM_USER_AVATAR_URL = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "AvatarUrl", RegistryValueKind.String);

		internal static BsRegSummary GM_USER_NICKNAME = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "Nickname", RegistryValueKind.String);

		internal static BsRegSummary GM_USER_REGISTERED_EMAIL = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "RegisteredEmail", RegistryValueKind.String);

		internal static BsRegSummary GM_USER_TOKEN = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "Token", RegistryValueKind.String);

		internal static BsRegSummary GM_IS_PREMIUM = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "IsPremium", RegistryValueKind.DWord);

		internal static BsRegSummary GM_IS_UPGRADED = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "IsUpgraded", RegistryValueKind.DWord);

		internal static BsRegSummary GM_IS_USER_SIGNED_IN = new BsRegSummary(PATH_TO_BLUESTACKS_GAME_MANAGER_USER, "IsUserSignedIn", RegistryValueKind.DWord);

		internal static BsRegSummary Shared_FOLDER_1_Path = new BsRegSummary(PATH_TO_SHARED_FOLDER_1, "Path", RegistryValueKind.String);

		internal static BsRegSummary Shared_FOLDER_3_Path = new BsRegSummary(PATH_TO_SHARED_FOLDER_3, "Path", RegistryValueKind.String);

		internal static BsRegSummary IsOneTimeSetupDone = new BsRegSummary(PATH_TO_ANDROID_GP, "IsOneTimeSetupDone", RegistryValueKind.DWord);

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

		internal static object Read(BsRegSummary bsRegSummary, bool NeedLog = true)
		{
			object obj = string.Empty;
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(bsRegSummary.RegPath, false);
				obj = ((registryKey.GetValue(bsRegSummary.RegParameter, null) == null) ? string.Empty : registryKey.GetValue(bsRegSummary.RegParameter));
				registryKey.Close();
			}
			catch (Exception e)
			{
				if (!bsRegSummary.RegPath.Contains("BSTweaker"))
				{
					new LogCatch(S.ACTION.READ, bsRegSummary.ToString(), e).Write();
				}
			}
			if (NeedLog)
			{
				new Log(S.ACTION.READ, bsRegSummary.ToString(), obj, !string.IsNullOrEmpty(obj.ToString()), LogLevel.L_1).Write();
			}
			return obj;
		}

		internal static bool IsExist(BsRegSummary bsRegSummary)
		{
			bool flag = false;
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(bsRegSummary.RegPath, false);
				if (!(registryKey.GetValue(bsRegSummary.RegParameter, "not found").ToString() == "not found"))
				{
					flag = true;
				}
				registryKey.Close();
			}
			catch
			{
			}
			new Log(S.ACTION.READ, bsRegSummary.ToString(), flag, !string.IsNullOrEmpty(flag.ToString()), LogLevel.L_1).Write();
			return flag;
		}

		internal static bool Write(BsRegSummary bsRegSummary, object value, bool NeedLog = true)
		{
			bool flag = false;
			if (value != null)
			{
				try
				{
					RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(bsRegSummary.RegPath);
					registryKey.SetValue(bsRegSummary.RegParameter, value, bsRegSummary.RegKind);
					registryKey.Close();
					flag = true;
				}
				catch (Exception e)
				{
					new LogCatch(S.ACTION.WRITE, bsRegSummary.ToString(), e).Write();
				}
				if (NeedLog)
				{
					new Log(S.ACTION.WRITE, bsRegSummary.ToString(), value, flag, LogLevel.L_1).Write();
				}
			}
			return flag;
		}
	}
}
