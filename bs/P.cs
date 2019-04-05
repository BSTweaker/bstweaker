using System;
using System.IO;

namespace bs
{
	public class P
	{
		public class DIR
		{
			public static class Tweaker
			{
				public static string Lng
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lng");
					}
				}

				public static string Tmp
				{
					get
					{
						return "Tmp";
					}
				}

				public static string Vdi
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Vdi");
					}
				}

				public static string Phones { get; set; }

				public static string Apps
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Apps");
					}
				}

				public static string Profiles
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Profiles");
					}
				}

				public static string Backup
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
					}
				}

				public static string Utils
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils");
					}
				}
			}

			public class ANDROID_DIR
			{
				public static string BstSharedFolder
				{
					get
					{
						return "/sdcard/windows/BstSharedFolder";
					}
				}
			}

			public static class BS
			{
				public static string DataDir
				{
					get
					{
						return Info.DataDir;
					}
				}

				public static string InstallDir
				{
					get
					{
						return Info.InstallDir;
					}
				}

				public static string Android
				{
					get
					{
						return Path.Combine(Info.DataDir, BSTweakerReg.BlueStacksAndroid);
					}
				}

				public static string SharedFolder
				{
					get
					{
						return Path.Combine(Info.DataDir, "UserData", "SharedFolder");
					}
				}

				public static string UserDefinedDir
				{
					get
					{
						return Info.UserDefinedDir;
					}
				}

				public static string BsProfiles
				{
					get
					{
						return Path.Combine(Info.UserDefinedDir, "BS_PROFILES");
					}
				}
			}

			public static class ACCHANGER
			{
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

				public static string Scripts
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Scripts");
					}
				}

				public static string Apps
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Apk");
					}
				}

				public static string Utils
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils");
					}
				}

				public static string Sql
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SQL");
					}
				}

				public static string Xposed
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils", "Xposed");
					}
				}

				public static string Phones
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones");
					}
				}

				public static string Stat
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Statistic");
					}
				}

				public static string Save
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Save");
					}
				}

				public static string Rand
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Rand");
					}
				}

				public static string GlobalData
				{
					get
					{
						return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppData");
					}
				}
			}

			public static string Backup { get; set; }

			public static string NoSync { get; set; }

			public static string AcchangerNoSync { get; set; }

			public static string Orders { get; set; }

			public static string Share { get; set; }

			public static string Images { get; set; }

			public static string Log { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log");

			public static string LocalData { get; set; }
		}

		public class FILE
		{
			public class DLL
			{
				public static string Hd_Plus_Devices
				{
					get
					{
						return "HD-Plus-Devices.dll";
					}
				}

				public static string Hd_Common
				{
					get
					{
						return "HD-Common.dll";
					}
				}

				public static string Hd_Frontend_UserControl
				{
					get
					{
						return "HD-Frontend-UserControl.dll";
					}
				}
			}

			public class EXE
			{
				private static string _bluestacks;

				public static string Cports
				{
					get
					{
						if (!Environment.Is64BitOperatingSystem)
						{
							return "cports_x86.exe";
						}
						return "cports_x64.exe";
					}
				}

				public static string Acchanger
				{
					get
					{
						return "ACChanger2.exe";
					}
				}

				public static string tcpvcon
				{
					get
					{
						return "tcpvcon.exe";
					}
				}

				public static string AcchangerVshost
				{
					get
					{
						return "ACChanger2.vshost.exe";
					}
				}

				public static string Hd_Adb
				{
					get
					{
						return "HD-Adb.exe";
					}
				}

				public static string BlueStacks
				{
					get
					{
						return "BlueStacks.exe";
					}
				}

				public static string Bluestacks
				{
					get
					{
						if (_bluestacks == null)
						{
							if (File.Exists(bRegistryManager.Instance.PartnerExePath))
							{
								_bluestacks = Path.GetFileName(bRegistryManager.Instance.PartnerExePath);
							}
							else
							{
								_bluestacks = "Bluestacks.exe";
							}
						}
						return _bluestacks;
					}
				}

				public static string BstkSvc
				{
					get
					{
						return "BstkSVC.exe";
					}
				}

				public static string Hd_Player
				{
					get
					{
						return "HD-Player.exe";
					}
				}

				public static string Hd_RunApp
				{
					get
					{
						return "HD-RunApp.exe";
					}
				}

				public static string Hd_Quit
				{
					get
					{
						return "HD-Quit.exe";
					}
				}

				public static string HD_DataManager
				{
					get
					{
						return "HD-DataManager.exe";
					}
				}

				public static string BstkVMMgr
				{
					get
					{
						return "BstkVMMgr.exe";
					}
				}

				public static string Aapt
				{
					get
					{
						return "aapt.exe";
					}
				}

				public static string Proxifier
				{
					get
					{
						return "Proxifier.exe";
					}
				}
			}

			public static class XPOSED
			{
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
			}

			public class MDB
			{
				public static string Phones
				{
					get
					{
						return "phones.mdb";
					}
				}
			}

			public class XML
			{
				public static string OrderList
				{
					get
					{
						return "order_list.xml";
					}
				}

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

				public static string Android_bstk_prev
				{
					get
					{
						return "Android.bstk-prev";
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

				public static string Phones
				{
					get
					{
						return "phones.xml";
					}
				}

				public static string PhonesStatic
				{
					get
					{
						return "phones_static.xml";
					}
				}

				public static string Org_proxydroid_preferences
				{
					get
					{
						return "org.proxydroid_preferences.xml";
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

				public static string Bst_config
				{
					get
					{
						return "bst_config";
					}
				}

				public static string Game_config
				{
					get
					{
						return "game_config.json";
					}
				}
			}

			public static string Logger
			{
				get
				{
					return "bst.log.txt";
				}
			}

			public static string LoggerCatch
			{
				get
				{
					return "bst.log.catch.txt";
				}
			}

			public static string Root_vdi
			{
				get
				{
					return "Root.vdi";
				}
			}

			public static string Data_vdi
			{
				get
				{
					return "Data.vdi";
				}
			}

			public static string SDCard_vdi
			{
				get
				{
					return "SDCard.vdi";
				}
			}

			public static string SU_X86
			{
				get
				{
					return "suX86";
				}
			}

			public static string Build_prop
			{
				get
				{
					return "build.prop";
				}
			}

			public static string Offset
			{
				get
				{
					return "offset.txt";
				}
			}

			public static string ProxyListLocal
			{
				get
				{
					return "ProxyListLocal.txt";
				}
			}

			public static string ProxyListServer
			{
				get
				{
					return "ProxyListServer.txt";
				}
			}

			public static string ProxyAddressServer
			{
				get
				{
					return "ProxyAddressServer.txt";
				}
			}

			public static string ProxyOriginal_ppx
			{
				get
				{
					return "proxy_original.ppx";
				}
			}

			public static string ProxyForUse_ppx
			{
				get
				{
					return "proxy_for_use.ppx";
				}
			}

			public static string Script
			{
				get
				{
					return "script.txt";
				}
			}

			public static string Screenshot
			{
				get
				{
					return "screen.png";
				}
			}

			public static string BaseOfCarrierDB
			{
				get
				{
					return "carrier.csv";
				}
			}

			public static string ServicesJar
			{
				get
				{
					return string.Format("services.jar");
				}
			}
		}
	}
}
