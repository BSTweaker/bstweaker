using System;
using System.IO;

namespace bs
{
	public class P
	{
		public class ANDROID_DIR
		{
			public static string BST_SHARED_FOLDER = "/sdcard/windows/BstSharedFolder";
		}

		public class DIR
		{
			public static class BS
			{
				private static string dataDir = Info.DataDir;

				private static string installDir = Info.InstallDir;

				private static string android = Path.Combine(DataDir, BSTweaker.BlueStacksAndroid);

				private static string sharedFolder = Path.Combine(DataDir, "UserData", "SharedFolder");

				private static string userDefinedDir = Info.UserDefinedDir;

				private static string bsProfiles = Path.Combine(UserDefinedDir, "BS_PROFILES");

				public static string DataDir
				{
					get
					{
						return dataDir;
					}
				}

				public static string InstallDir
				{
					get
					{
						return installDir;
					}
				}

				public static string SharedFolder
				{
					get
					{
						return sharedFolder;
					}
				}

				public static string Android
				{
					get
					{
						return android;
					}
				}

				public static string UserDefinedDir
				{
					get
					{
						return userDefinedDir;
					}
				}

				public static string BsProfiles
				{
					get
					{
						return bsProfiles;
					}
				}
			}

			public static class ACCHANGER
			{
				private static string apps = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Apk");

				private static string utils = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils");

				private static string sql = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SQL");

				private static string xposed = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils", "Xposed");

				private static string phones = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones");

				private static string stat = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Statistic");

				private static string save = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Save");

				private static string rand = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Rand");

				private static string scripts = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Scripts");

				private static string localData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppData");

				public static string Orders
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Orders");
					}
				}

				public static string Device
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Device");
					}
				}

				public static string Proxy
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Proxy");
					}
				}

				public static string Apps
				{
					get
					{
						return apps;
					}
				}

				public static string Utils
				{
					get
					{
						return utils;
					}
					set
					{
						utils = value;
					}
				}

				public static string Sql
				{
					get
					{
						return sql;
					}
				}

				public static string Xposed
				{
					get
					{
						return xposed;
					}
				}

				public static string Phones
				{
					get
					{
						return phones;
					}
				}

				public static string Stat
				{
					get
					{
						return stat;
					}
				}

				public static string Save
				{
					get
					{
						return save;
					}
				}

				public static string Rand
				{
					get
					{
						return rand;
					}
				}

				public static string LocalData
				{
					get
					{
						return localData;
					}
					set
					{
						localData = value;
					}
				}

				public static string Scripts
				{
					get
					{
						return scripts;
					}
					set
					{
						scripts = value;
					}
				}
			}

			public static string CURRENT = AppDomain.CurrentDomain.BaseDirectory;

			public static string LOG = Path.Combine(CURRENT, "Log");

			public static string INSTALL_DIR = Info.InstallDir;

			public static string PHONES = Path.Combine(CURRENT, "Phones");

			public static string UTILS = Path.Combine(CURRENT, "Utils");

			public static string VDI = Path.Combine(CURRENT, "Vdi");

			public static string LNG = Path.Combine(CURRENT, "Lng");

			public static string PROFILES = Path.Combine(CURRENT, "Profiles");

			public static string BACKUP = Path.Combine(CURRENT, "Backup");

			public static string BST_SHARED_FOLDER = Path.Combine(Info.DataDir, "UserData", "SharedFolder");

			public static string APPS = Path.Combine(CURRENT, "Apps");

			public static string TMP = "Tmp";

			public static string Backup { get; set; }

			public static string NoSync { get; set; }

			public static string Share { get; set; }

			public static string Images { get; set; }

			public static string ANDROID
			{
				get
				{
					return Path.Combine(Info.DataDir, BSTweaker.BlueStacksAndroid);
				}
			}
		}

		public class FILE
		{
			public class DLL
			{
				public static string HD_PLUS_DEVICES
				{
					get
					{
						return "HD-Plus-Devices.dll";
					}
				}

				public static string HD_COMMON
				{
					get
					{
						return "HD-Common.dll";
					}
				}

				public static string HD_FRONTEND_USER_CONTROL
				{
					get
					{
						return "HD-Frontend-UserControl.dll";
					}
				}
			}

			public class EXE
			{
				private const string acchanger = "ACChanger2.exe";

				private const string acchangerVshost = "ACChanger2.vshost.exe";

				public static string HD_ADB = "HD-Adb.exe";

				public static string BLUESTACKS = "BlueStacks.exe";

				public static string HD_RUN_APP = "HD-RunApp.exe";

				public static string HD_QUIT = "HD-Quit.exe";

				public static string HD_DATA_MANAGER = "HD-DataManager.exe";

				public static string BSTK_VM_MGR = "BstkVMMgr.exe";

				public static string AAPT = "aapt.exe";

				public static string PROXIFIER = "Proxifier.exe";

				public static string CPORTS = "cports.exe";

				public static string Acchanger
				{
					get
					{
						return "ACChanger2.exe";
					}
				}

				public static string AcchangerVshost
				{
					get
					{
						return "ACChanger2.vshost.exe";
					}
				}
			}

			public static class XPOSED
			{
				private const string tarGz = "targz.txt";

				private const string xposedInstaller = "de.robv.android.xposed.installer";

				private const string acchangerModule = "com.lab.acchanger";

				private const string app_process_xposed_sdk16_x86 = "app_process_xposed_sdk16_x86";

				private const string app_process_xposed_sdk16_arm = "app_process_xposed_sdk16_arm";

				private const string xposedTarGz = "xposed.tar.gz";

				public static string App_process_xposed_sdk16_x86
				{
					get
					{
						return "app_process_xposed_sdk16_x86";
					}
				}

				public static string App_process_xposed_sdk16_arm
				{
					get
					{
						return "app_process_xposed_sdk16_arm";
					}
				}

				public static string XposedTarGz
				{
					get
					{
						return "xposed.tar.gz";
					}
				}

				public static string TarGz
				{
					get
					{
						return "targz.txt";
					}
				}

				public static string XposedInstaller
				{
					get
					{
						return "de.robv.android.xposed.installer";
					}
				}

				public static string AcchangerModule
				{
					get
					{
						return "com.lab.acchanger";
					}
				}
			}

			public class XML
			{
				private const string android_bstk = "Android.bstk";

				private const string android_bstk_in = "Android.bstk.in";

				private const string android_bstk_orig = "Android.bstk.orig";

				private const string apps = "apps.xml";

				private const string apps_config = "apps_config.xml";

				private const string oem = "oem.cfg";

				private const string phones = "phones.xml";

				private const string phonesStatic = "phones_static.xml";

				private const string org_proxydroid_preferences = "org.proxydroid_preferences.xml";

				private const string settings = "settings.xml";

				private const string local_settings = "local_settings.xml";

				private const string global_settings = "global_settings.xml";

				private const string xpref_config = "xpref_config.xml";

				private const string backupList = "backup_list.xml";

				private const string deviceList = "device_list.xml";

				private const string orderList = "order_list.xml";

				private const string bst_config = "bst_config";

				public static string Android_bstk
				{
					get
					{
						return "Android.bstk";
					}
				}

				public static string Android_bstk_in
				{
					get
					{
						return "Android.bstk.in";
					}
				}

				public static string Android_bstk_orig
				{
					get
					{
						return "Android.bstk.orig";
					}
				}

				public static string Apps
				{
					get
					{
						return "apps.xml";
					}
				}

				public static string Apps_config
				{
					get
					{
						return "apps_config.xml";
					}
				}

				public static string Oem
				{
					get
					{
						return "oem.cfg";
					}
				}

				public static string Org_proxydroid_preferences
				{
					get
					{
						return "org.proxydroid_preferences.xml";
					}
				}

				public static string Phones
				{
					get
					{
						return "phones.xml";
					}
				}

				public static string Settings
				{
					get
					{
						return "settings.xml";
					}
				}

				public static string Local_settings
				{
					get
					{
						return "local_settings.xml";
					}
				}

				public static string Global_settings
				{
					get
					{
						return "global_settings.xml";
					}
				}

				public static string Xpref_config
				{
					get
					{
						return "xpref_config.xml";
					}
				}

				public static string BackupList
				{
					get
					{
						return "backup_list.xml";
					}
				}

				public static string DeviceList
				{
					get
					{
						return "device_list.xml";
					}
				}

				public static string PhonesStatic
				{
					get
					{
						return "phones_static.xml";
					}
				}

				public static string OrderList
				{
					get
					{
						return "order_list.xml";
					}
				}

				public static string Bst_config
				{
					get
					{
						return "bst_config";
					}
				}
			}

			public static string LOGGER = "bst.log.txt";

			public static string LOGGER_CATCH = "bst.log.catch.txt";

			public static string ROOT_VDI = "Root.vdi";

			public static string DATA_VDI = "Data.vdi";

			public static string SD_CARD_VDI = "SDCard.vdi";

			public static string SU_X86 = "suX86";

			public static string BSPROP = "build.prop";

			public static string OFFSET = "offset.txt";

			public static string PROXY_LIST_LOCAL = "ProxyListLocal.txt";

			public static string PROXY_LIST_SERVER = "ProxyListServer.txt";

			public static string PROXY_ADDRESS_SERVER = "ProxyAddressServer.txt";

			public static string PROXY_ORIGINAL_PPX = "proxy_original.ppx";

			public static string PROXY_FOR_USE = "proxy_for_use.ppx";

			public static string PROXY_BLACKLIST = "ProxyBlackList.txt";

			public static string Script = "script.txt";

			public static string Screenshot = "screen.png";

			public static string Screenshot1 = "screen1.png";

			internal static readonly string BaseOfCarrierDB = "carrier.csv";
		}
	}
}
