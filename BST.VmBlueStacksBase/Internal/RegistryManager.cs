using System.Collections.Generic;
using Helpers;
using Microsoft.Win32;

namespace VmBlueStacksBase.Internal
{
	public class RegistryManager : WinRegistry
	{
		public static string Oem;

		private RegistryKey mBaseKey;

		private string mBaseKeyPath;

		private RegistryKey mBTVFilterKey;

		private RegistryKey mBTVKey;

		private string mBTVKeyPath;

		private string mClientBaseKeyPath;

		private RegistryKey mClientKey;

		private Dictionary<string, InstanceRegistry> mGuest;

		private RegistryKey mGuestsKey;

		private string mHost;

		private RegistryKey mHostConfigKey;

		private string mHostConfigKeyPath;

		private RegistryKey mMonitorsKey;

		public string mThemeName;

		private static string mUPGRADE_TAG;

		private RegistryKey mUserKey;

		private static RegistryManager sInstance = null;

		private static object sLock;

		public const string UPGRADE_TAG_NEW = ".new";

		private string userDefinedDir;

		private string dataDir;

		private string installDir;

		private string version;

		private string apiToken;

		private string partnerExePath;

		private string clientInstallDir;

		public static RegistryManager Instance
		{
			get
			{
				if (sInstance == null)
				{
					lock (sLock)
					{
						if (sInstance == null)
						{
							RegistryManager registryManager = new RegistryManager();
							registryManager.Init();
							sInstance = registryManager;
						}
					}
				}
				return sInstance;
			}
			set
			{
				sInstance = value;
			}
		}

		public string[] VmList
		{
			get
			{
				string[] array = new string[1] { BlueStacksVMBaseMain.DefaultName };
				if (mHostConfigKey == null)
				{
					return array;
				}
				return (string[])mHostConfigKey.GetValue("VmList", array);
			}
			set
			{
				mHostConfigKey.SetValue("VmList", value, RegistryValueKind.MultiString);
			}
		}

		public Dictionary<string, InstanceRegistry> Guest => mGuest;

		public string DataDir
		{
			get
			{
				if (dataDir == null)
				{
					dataDir = Read(ref mBaseKey, "DataDir", "");
				}
				return dataDir;
			}
		}

		public string UserDefinedDir
		{
			get
			{
				if (userDefinedDir == null)
				{
					userDefinedDir = Read(ref mBaseKey, "UserDefinedDir", "");
				}
				return userDefinedDir;
			}
		}

		public string InstallDir
		{
			get
			{
				if (installDir == null)
				{
					installDir = Read(ref mBaseKey, "InstallDir", "");
				}
				return installDir;
			}
		}

		public int PartnerServerPort
		{
			get
			{
				return Read(ref mHostConfigKey, "PartnerServerPort", 2871);
			}
			set
			{
				Write(ref mHostConfigKey, "PartnerServerPort", value);
			}
		}

		public int IsPremium
		{
			get
			{
				return Read(ref mUserKey, "IsPremium", 0);
			}
			set
			{
				Write(ref mUserKey, "IsPremium", value);
			}
		}

		public string Version
		{
			get
			{
				if (version == null)
				{
					version = Read(ref mBaseKey, "Version", "");
				}
				return version;
			}
		}

		public string ApiToken
		{
			get
			{
				if (apiToken == null)
				{
					apiToken = Read(ref mBaseKey, "ApiToken", "", false);
				}
				return apiToken;
			}
		}

		public string PartnerExePath
		{
			get
			{
				if (partnerExePath == null)
				{
					partnerExePath = Read(ref mHostConfigKey, "PartnerExePath", "");
				}
				return partnerExePath;
			}
		}

		public string ClientInstallDir
		{
			get
			{
				if (clientInstallDir == null)
				{
					clientInstallDir = Read(ref mClientKey, "ClientInstallDir", "");
				}
				return clientInstallDir;
			}
		}

		public string Base64GuidString
		{
			get
			{
				return Read(ref mHostConfigKey, "Base64GuidString", "");
			}
			set
			{
				Write(ref mHostConfigKey, "Base64GuidString", value);
			}
		}

		public int IsIncludeMachineGUID
		{
			get
			{
				return Read(ref mHostConfigKey, "IsIncludeMachineGUID", 0);
			}
			set
			{
				Write(ref mHostConfigKey, "IsIncludeMachineGUID", value);
			}
		}

		public int VmId
		{
			get
			{
				return Read(ref mHostConfigKey, "VmId", 1);
			}
			set
			{
				Write(ref mHostConfigKey, "VmId", value);
			}
		}

		public string InstallationType
		{
			get
			{
				return Read(ref mHostConfigKey, "InstallationType", "");
			}
			set
			{
				Write(ref mHostConfigKey, "InstallationType", value);
			}
		}

		private void Init()
		{
			mBaseKeyPath = "Software\\BlueStacks" + Oem;
			mHostConfigKeyPath = mBaseKeyPath + "\\Config";
			mClientBaseKeyPath = mBaseKeyPath + "\\Client";
			mBTVKeyPath = mBaseKeyPath + "\\BTV";
			mBaseKey = InitKey(mBaseKeyPath);
			mBTVKey = InitKey(mBaseKeyPath + "\\BTV");
			mBTVFilterKey = InitKey(mBaseKeyPath + "\\BTV\\Filters");
			mClientKey = InitKey(mBaseKeyPath + "\\Client");
			mUserKey = InitKey(mBaseKeyPath + "\\User");
			mHostConfigKey = InitKey(mBaseKeyPath + "\\Config");
			mGuestsKey = InitKey(mBaseKeyPath + "\\Guests");
			mMonitorsKey = InitKey(mBaseKeyPath + "\\Monitors");
			if (mClientKey == null)
			{
				if (NativeMethods.IsOs64Bit())
				{
					mClientKey = InitKey("Software\\Wow6432Node\\BlueStacksGP");
				}
				else
				{
					mClientKey = InitKey("Software\\BlueStacksGP");
				}
			}
			string[] vmList = VmList;
			foreach (string text in vmList)
			{
				Guest[text] = new InstanceRegistry(text);
			}
		}

		private RegistryManager()
		{
			mBaseKeyPath = "";
			mBTVKeyPath = "";
			mClientBaseKeyPath = "";
			mHostConfigKeyPath = "";
			mGuest = new Dictionary<string, InstanceRegistry>();
			mThemeName = string.Empty;
			mHost = string.Empty;
		}

		static RegistryManager()
		{
			Oem = "";
			mUPGRADE_TAG = string.Empty;
			sInstance = null;
			sLock = new object();
		}

		public static void ResetInit()
		{
			sInstance = null;
		}

		private static RegistryKey InitKey(string keyName)
		{
			RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			RegistryKey registryKey2 = null;
			try
			{
				return registryKey.OpenSubKey(keyName, true);
			}
			catch
			{
				return registryKey.OpenSubKey(keyName, false);
			}
		}
	}
}
