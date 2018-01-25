namespace bs
{
	public class S
	{
		public class LINK
		{
			public static string CHANNEL = "http://bit.ly/2hEeu5R";

			public static string PDA = "http://bit.ly/2mOPewg";

			public static string XDA = "http://bit.ly/2rBzbbW";

			public static string CHECK_UPDATE = "http://ajacobs-com.1gb.ru/BSTVersion.php";

			public static string GOOGLE = "http://bit.ly/2mmetHl";

			public static string TAB_MY_APPS = "http://bit.ly/2ucJYe4";
		}

		public class INFO
		{
			public static string BS_RUNNING = "BlueStacks";

			public static string TOTAL_RAM = "Total RAM";

			public static string ADB_CONNECTED = "ADB";

			public static string PROGRAM_DIR = "Program Dir";

			public static string USERDATA_DIR = "User Data Dir";

			public static string VERSION = "Version";

			public static string CLIENT_VERSION = "Client Version";

			public static string IMEI = "IMEI";

			public static string ANDROID_ID = "AndroidID";

			public static string WIFI_MAC = "WifiMAC";

			public static string SIM_SERIAL_NUMBER = "SimSerialNumber";

			public static string FREE_SPACE = "Free";

			public static string ACCEPT_DELETE_FOLDER = "Are you sure you want to delete this folder?";

			public static string ACCEPT_DELETE_FILE = "Are you sure you want to delete this file?";

			public static string BEFORE = "Before";

			public static string AFTER = "After";

			public static string PREPARE = "Prepare";

			public static string COMPLETIONS = "Completions";

			public static string ENABLE_PROFILE = "Enable";

			public static string UPDATE_PROFILE = "Update";

			public static string NEW_VERSION = "New version found";

			public static string NO_UPDATES = "No updates were found";

			public static string REMOVE_INSTANCES = "Remove all additional instances!";
		}

		public class ADB
		{
			public static string DEVICES = "devices";

			public static string GET_STATE = "get-state";

			public static string KILL_SERVER = "kill-server";

			public static string GET_ANDROID_ID = "get Android ID";

			public static string SET_ANDROID_ID = "set Android ID";

			public static string SET_PHONE = "set Phone";

			public static string SET_GOOGLE_ADV_ID = "set Google Adv ID";

			public static string LS = "ls";
		}

		public enum ACatch
		{
			xNet,
			Kill,
			Task,
			GetPrivacy,
			Access
		}

		public enum ActionEnum
		{
			AddToBlackList,
			DeleteBlackIp,
			CheckIpIsNotInBlacklist,
			ErrorOnServer,
			AddToUsedList,
			DeleteUsedIp,
			CheckIpIsNotInUsedlist,
			ProxyPrivacy,
			GetScripts,
			LoadScript,
			Stage,
			CancelTask,
			CheckPrivacy,
			Premium,
			SaveSerializeClass,
			LoadSerializeClass,
			CloseConnection,
			TryToKill,
			NoNeedKill,
			Kill,
			Screenshot,
			Convert,
			LoadImage,
			SearchTime,
			FindImage,
			DoubleCheck,
			TrippleCheck,
			DoubleCheck2,
			Error,
			Test,
			AdditionalCheck,
			InitMaker,
			GetHash,
			CheckProxyFull,
			CheckProxyIpCountry,
			IsConnectionClosed,
			NeedSave,
			PauseCycleWithoutScript,
			Promo,
			GoodProxy,
			ProxyCheckTimer,
			PauseCycleWithScript,
			Copy,
			Theme
		}

		public class ACTION
		{
			private const string getXposedSettings = "Get current settings Xposed";

			public static readonly object CAN_USE_IP = "Can use IP";

			public static readonly object CHECK_PROXY = "Check Proxy";

			public static readonly object CHECK_CONNECT = "Check Connect";

			public static readonly object RUN_PROXY = "Run Proxy";

			public static readonly object STOP_PROXY = "Stop Proxy";

			public static string DEBUG = "Debug";

			public static string START = "Start";

			public static string STOP = "Stop";

			public static string CHANGE = "Change";

			public static string READ = "Read";

			public static string WRITE = "Write";

			public static string WRITE_TO_REG = "Write to Registry";

			public static string COPY = "Copy";

			public static string MOVE = "Move";

			public static string PATCH = "Patch";

			public static string UNPATCH = "UnPatch";

			public static string RUN = "Run";

			public static string ADB = "Adb";

			public static string VBOX = "VBOX";

			public static string GET = "Get";

			public static string SET = "Set";

			public static string SHOW = "Show";

			public static string SWITCH = "Switch";

			public static string FULL_STOP = "Full Stop";

			public static string FORCE_KILL = "Force Kill";

			public static string FIND_PATTERN = "Finding pattern";

			public static string REPLACE_PATTERN = "Replace Pattern";

			public static string WINDOW_OF_PURCHASE = "Window of Purchase";

			public static string GOOGLE_SIGN_IN = "Google sign in";

			public static string PREINSTALLED_SHORTCUTS = "Preinstalled Shortcuts";

			public static string FRONTEND_BANNER = "Frontend banner";

			public static string ROOT = "Root";

			public static string GUID = "GUID Apply";

			public static string RESOLUTION = "Resolution";

			public static string SAVE_CLASS = "Save Class";

			public static string LOAD_CLASS = "Load Class";

			public static string RAM = "RAM";

			public static string DPI = "DPI";

			public static string PROGRESS = "Progress";

			public static string DELETE = "Delete";

			public static string CREATE_FOLDER = "Create Folder";

			public static string REMOUNT = "Remount";

			public static string INFO = "Info";

			public static string COMPRESS = "Compression";

			public static string LOAD_PROFILE = "Load profile";

			public static string DELETE_PROFILE = "Delete profile";

			public static string SAVE_PROFILE = "Save/update profile";

			public static string SWITCH_PROFILE = "Switch profile";

			public static string UNREGISTERVM = "Unregister VM";

			public static string REGISTERVM = "Register VM";

			public static string CREATE_PROFILE = "Create Profile";

			public static string CREATE_ANDROID_BSTK = "Create Android.bstk";

			public static string CREATE_BACKUP = "Create Backup";

			public static string UPDATE_BACKUP = "Update Backup";

			public static string LOAD_BACKUP = "Load Backup";

			public static string GET_ACCOUNTS_DB = "Get accounts.db";

			public static string LOAD_ACCOUNTS_DB = "Load accounts.db";

			public static string SAVE_DATA = "Save data";

			public static string LOAD_DATA = "Load data";

			public static string CLEAN_APP = "Clean app";

			public static string CLEAN_CACHE = "Clean cache";

			public static string INSTALL_APP = "Install app";

			public static string UNINSTALL_APP = "Uninstall app";

			public static string OPEN_APP = "Open app";

			public static string CLOSE_APP = "Close app";

			public static string SEND_TEXT = "Send text";

			public static string CHECK = "Check";

			public static string DISABLE_ANIMATION = "Disable animation";

			public static string OEM_CHANGE = "Oem change";

			public static string HTTP_POST = "Http:POST";

			public static string HTTP_GET = "Http:GET";

			public static string STYLE = "Style";

			public static string UPDATER = "Updater";

			internal static readonly object Reboot = "Reboot";

			internal static readonly object ChangeXposed = "Change Xposed";

			public static readonly object GetApk = "GetApk";

			public static readonly object Error = "ERROR";

			public static string GetXposedSettings
			{
				get
				{
					return "Get current settings Xposed";
				}
			}
		}

		public class RESULT
		{
			public static string YES = "Yes";

			public static string NO = "No";

			public static string ALREADY_EXIST = "Already exist";

			private const string pROXY_END = "ProxyEND";

			private const string cAN_USE_IP_ERR = "CanUseErr";

			private const string cAN_USE_IP_OK = "CanUseOK";

			private const string cLEAN_FF_ERR = "CleanErr";

			private const string cLEAN_FF_OK = "CleanOK";

			private const string dONE_ERROR = "DoneErr";

			private const string dONE_OK = "DoneOK";

			private const string eND_MAIL = "EndMail";

			private const string fINISH_ERR = "FinErr";

			private const string fINISH_OK = "FinOK";

			private const string jET_ERR = "JetErr";

			private const string jET_OK = "JetOk";

			private const string nEW_ERROR = "NewErr";

			private const string nEW_OK = "NewOK";

			private const string pROXY_ERR = "ProxyErr";

			private const string pROXY_OK = "ProxyOK";

			private const string backupOK = "BackupOK";

			private const string backupErr = "BackupErr";

			private const string loadOK = "LoadOK";

			private const string loadErr = "LoadErr";

			public static string CAN_USE_IP_ERR
			{
				get
				{
					return "CanUseErr";
				}
			}

			public static string CAN_USE_IP_OK
			{
				get
				{
					return "CanUseOK";
				}
			}

			public static string CLEAN_FF_ERR
			{
				get
				{
					return "CleanErr";
				}
			}

			public static string CLEAN_FF_OK
			{
				get
				{
					return "CleanOK";
				}
			}

			public static string DONE_ERROR
			{
				get
				{
					return "DoneErr";
				}
			}

			public static string DONE_OK
			{
				get
				{
					return "DoneOK";
				}
			}

			public static string END_MAIL
			{
				get
				{
					return "EndMail";
				}
			}

			public static string FINISH_ERR
			{
				get
				{
					return "FinErr";
				}
			}

			public static string FINISH_OK
			{
				get
				{
					return "FinOK";
				}
			}

			public static string JET_ERR
			{
				get
				{
					return "JetErr";
				}
			}

			public static string JET_OK
			{
				get
				{
					return "JetOk";
				}
			}

			public static string NEW_ERROR
			{
				get
				{
					return "NewErr";
				}
			}

			public static string NEW_OK
			{
				get
				{
					return "NewOK";
				}
			}

			public static string PROXY_ERR
			{
				get
				{
					return "ProxyErr";
				}
			}

			public static string PROXY_OK
			{
				get
				{
					return "ProxyOK";
				}
			}

			public static string PROXY_END
			{
				get
				{
					return "ProxyEND";
				}
			}

			public static string BackupOK
			{
				get
				{
					return "BackupOK";
				}
			}

			public static string BackupErr
			{
				get
				{
					return "BackupErr";
				}
			}

			public static string LoadErr
			{
				get
				{
					return "LoadErr";
				}
			}

			public static string LoadOK
			{
				get
				{
					return "LoadOK";
				}
			}
		}

		public class CATCH
		{
			public static string WRITE_TO_FILE = "Write to file";

			public static string COPY_FILE = "Copy file";
		}

		public class APP
		{
			private const string sUPERUSER_APK = "superuser_X_PRO_vX-48.apk";

			private const string hOME = "com.bluestacks.home";

			private const string s2P = "com.bluestacks.s2p";

			private const string uncubeAccount = "com.uncube.account";

			private const string sETUPWIZARD = "com.google.android.setupwizard";

			private const string sUPERUSER_ACTIVITY = "com.bitcubate.superuser.pro.UI";

			private const string sUPERUSER_PACKAGE = "com.bitcubate.superuser.pro";

			public static string HOME
			{
				get
				{
					return "com.bluestacks.home";
				}
			}

			public static string S2P
			{
				get
				{
					return "com.bluestacks.s2p";
				}
			}

			public static string SETUPWIZARD
			{
				get
				{
					return "com.google.android.setupwizard";
				}
			}

			public static string SUPERUSER_ACTIVITY
			{
				get
				{
					return "com.bitcubate.superuser.pro.UI";
				}
			}

			public static string SUPERUSER_PACKAGE
			{
				get
				{
					return "com.bitcubate.superuser.pro";
				}
			}

			public static string SUPERUSER_APK
			{
				get
				{
					return "superuser_X_PRO_vX-48.apk";
				}
			}

			public static string UncubeAccount
			{
				get
				{
					return "com.uncube.account";
				}
			}
		}
	}
}
