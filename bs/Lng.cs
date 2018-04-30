using System.IO;

namespace bs
{
	public class Lng
	{
		public class Tab
		{
			public string Main;

			public string Settings;

			public string Config;

			public string Helpers;

			public string Utils;

			public string Backup;

			public string FileManager;

			public string Oem;
		}

		public class GroupBox
		{
			public string Info;

			public string Actions;

			public string DiskSize;

			public string Services;

			public string GUID;

			public string CalculatedValues;

			public string Resolution;

			public string Phone;

			public string RAM;

			public string CompressData;

			public string Profiles;

			public string FactoryReset;

			public string FactoryResetWipe;

			public string CheckForUpdBST;

			public string Autocheck;
		}

		public class Column
		{
			public string Name;

			public string SLength;

			public string Attr;

			public string Owner;

			public string Group;

			public string ProfileActive;

			public string ProfileName;

			public string ProfileDataDir;
		}

		public class MenuItem
		{
			public string CreateFolder;

			public string DeleteFolderFile;

			public string Rename;

			public string ChangeOwner;

			public string ChangePermissions;

			public string GoToFolder;

			public string System;

			public string Data;

			public string SDCard;
		}

		public class Button
		{
			public string Apply;

			public string Read;

			public string Change;

			public string Refresh;

			public string ProfileLoad;

			public string ProfileCreate;

			public string ProfileDelete;

			public string OpenFolder;

			public string Random;

			public string UpFC;

			public string CopyFC;

			public string RefreshFC;

			public string ProgressCancel;

			public string DialogCancel;

			public string GoTo;

			public string CheckUpd;

			public string BackupSave;

			public string BackupLoad;

			public string Close;

			public string Unlock;

			public string Shell;

			public string StartBS;

			public string StopBS;

			public string FullStopBS;

			public string ForceKillBS;

			public string WipeData;

			public string WipeSDCard;

			public string WipeDataResize;

			public string WipeSDCardResize;

			public string HowTo;

			public string SuInstall;

			public string SuOpen;
		}

		public class Label
		{
			public string StopBSForUse;

			public string StartBSForUse;

			public string GuestResolution;

			public string RootForBlueStacks;

			public string DisableWindowOfPurchase;

			public string DPI;

			public string DialogName;

			public string DialogOwner;

			public string DialogGroup;

			public string DialogOthers;

			public string DialogRead;

			public string DialogWrite;

			public string DialogExecute;

			public string CopyRecommend;

			public string RemovePreinstalledShortcuts;

			public string RemoveAppCenter;

			public string DisableLogRotatorSvc;

			public string IsAddGoLiveButton;

			public string IsAddChatButton;

			public string IsOnlyStopButtonToBeAddedInContextMenuOFSysTray;

			public string IsGamePadEnabled;

			public string IsUseFrontendBanner;

			public string RestartBStoApllyChanges;

			public string SignInWithGoogle;

			public string RemoveGoogleSignin;

			public string Instance;

			public string IsGiftPackEnabled;

			public string IsFriendsEnabled;

			public string IsWallpaperChangeAllowed;

			public string WallPaperTempHack;

			public string DisableUpdater;

			public string NotSupport;

			public string ManualCheck;

			public string Premium;

			public string Promo;

			public string Theme;

			public string LoginWithGoogle;

			public string AppCenter;

			public Label()
			{
				NotSupport = "This version {0} is not supported!!!";
			}
		}

		public class CheckBox
		{
			public string EnableLog;

			public string DialogIncudeSubfolders;

			public string DontSetExecuteChild;

			public string InstanceChild;

			public string LockFactoryReset;
		}

		public class StaticString
		{
			public string YES;

			public string NO;

			public string Version;

			public string ClientVersion;

			public string ProgramDir;

			public string UserDataDir;

			public string BSRunning;

			public string ADBConnected;

			public string TotalRam;

			public string FreeSpace;

			public string AcceptDeleteFolder;

			public string AcceptDeleteFile;

			public string Before;

			public string After;

			public string EnableProfile;

			public string UpdateProfile;

			public string NewVersion;

			public string NoUpdate;

			public string RemoveInstances;
		}

		public class RadioButton
		{
			public string Every1Day;

			public string Every7Day;

			public string Every30Day;

			public string EveryDayOff;
		}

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

		public Tab Tabs;

		public GroupBox GroupBoxes;

		public Column Columns;

		public MenuItem MenuItems;

		public Button Buttons;

		public Label Labels;

		public StaticString StaticStrings;

		public CheckBox CheckBoxes;

		public RadioButton RadioButtons;

		public Lng()
		{
			Tabs = new Tab();
			GroupBoxes = new GroupBox();
			Columns = new Column();
			MenuItems = new MenuItem();
			Buttons = new Button();
			Labels = new Label();
			CheckBoxes = new CheckBox();
			StaticStrings = new StaticString();
			RadioButtons = new RadioButton();
		}

		public static Lng Instance(string FileName)
		{
			Lng lng = new Lng();
			if (string.IsNullOrEmpty(FileName))
			{
				FileName = "English.xml";
			}
			string text = Path.Combine(P.DIR.Tweaker.Lng, FileName);
			if (File.Exists(text))
			{
				lng = Serialize.LoadClass<Lng>(text);
			}
			lng.InitializeStatic();
			return lng;
		}

		private void InitializeStatic()
		{
			bool load = true;
			FillControl(ref BS_RUNNING, ref StaticStrings.BSRunning, load);
			FillControl(ref ADB_CONNECTED, ref StaticStrings.ADBConnected, load);
			FillControl(ref PROGRAM_DIR, ref StaticStrings.ProgramDir, load);
			FillControl(ref USERDATA_DIR, ref StaticStrings.UserDataDir, load);
			FillControl(ref VERSION, ref StaticStrings.Version, load);
			FillControl(ref CLIENT_VERSION, ref StaticStrings.ClientVersion, load);
			FillControl(ref TOTAL_RAM, ref StaticStrings.TotalRam, load);
			FillControl(ref FREE_SPACE, ref StaticStrings.FreeSpace, load);
			FillControl(ref ACCEPT_DELETE_FOLDER, ref StaticStrings.AcceptDeleteFolder, load);
			FillControl(ref ACCEPT_DELETE_FILE, ref StaticStrings.AcceptDeleteFile, load);
			FillControl(ref BEFORE, ref StaticStrings.Before, load);
			FillControl(ref AFTER, ref StaticStrings.After, load);
			FillControl(ref UPDATE_PROFILE, ref StaticStrings.UpdateProfile, load);
			FillControl(ref ENABLE_PROFILE, ref StaticStrings.EnableProfile, load);
			FillControl(ref NEW_VERSION, ref StaticStrings.NewVersion, load);
			FillControl(ref NO_UPDATES, ref StaticStrings.NoUpdate, load);
			FillControl(ref REMOVE_INSTANCES, ref StaticStrings.RemoveInstances, load);
		}

		private static void FillControl(ref string Str, ref string LngText, bool Load)
		{
			if (Load)
			{
				if (!string.IsNullOrEmpty(LngText))
				{
					Str = LngText;
				}
			}
			else
			{
				LngText = Str;
			}
		}
	}
}
