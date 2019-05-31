using System;
using Microsoft.Win32;

namespace bs
{
	public class RegistryManager
	{
		public static string Oem;

		private int mAgentServerPort;

		private RegistryKey mBaseKey;

		private string mBaseKeyPath;

		private RegistryKey mBTVFilterKey;

		private RegistryKey mBTVKey;

		private string mBTVKeyPath;

		private string mClientBaseKeyPath;

		private RegistryKey mClientKey;

		private RegistryKey mGuestsKey;

		private string mHost;

		private RegistryKey mHostConfigKey;

		private string mHostConfigKeyPath;

		private InstallationTypes mInstallationType;

		private bool mIsAdmin;

		private RegistryKey mMonitorsKey;

		private int mPartnerServerPort;

		public string mThemeName;

		private static string mUPGRADE_TAG;

		private RegistryKey mUserKey;

		private string sCurrentEngine;

		private string sInstallDir;

		private static RegistryManager sInstance = null;

		private static object sLock;

		private string sVersion;

		public const string UPGRADE_TAG_NEW = ".new";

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
			set
			{
				dataDir = value;
				Write(ref mBaseKey, "DataDir", value);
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
					apiToken = Read(ref mBaseKey, "ApiToken", "");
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
				if (Utils.IsOs64Bit())
				{
					mClientKey = InitKey("Software\\Wow6432Node\\BlueStacksGP");
				}
				else
				{
					mClientKey = InitKey("Software\\BlueStacksGP");
				}
			}
		}

		private RegistryManager()
		{
		}

		static RegistryManager()
		{
			Oem = "";
			mUPGRADE_TAG = string.Empty;
			sInstance = null;
			sLock = new object();
		}

		private static RegistryKey InitKey(string keyName)
		{
			return RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey(keyName, true);
		}

		private T Read<T>(ref RegistryKey regKey, string Parameter, T DefaultValue, bool NeedLog = true)
		{
			bool flag = false;
			T val = DefaultValue;
			try
			{
				val = (T)regKey.GetValue(Parameter, DefaultValue);
				flag = true;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.ReadRegistry, (regKey == null) ? "" : (regKey.Name + "/" + Parameter), e);
			}
			if (NeedLog)
			{
				Logs.L_3(S.Action.ReadRegistry, (regKey == null) ? "" : (regKey.Name + "/" + Parameter), val, flag);
			}
			return val;
		}

		private void Write<T>(ref RegistryKey regKey, string Parameter, T value, bool NeedLog = true)
		{
			bool flag = false;
			try
			{
				regKey.SetValue(Parameter, value);
				regKey.Flush();
				flag = true;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.WriteToRegistry, (regKey == null) ? "" : (regKey.Name + "/" + Parameter), e);
			}
			if (NeedLog)
			{
				Logs.L_3(S.Action.WriteToRegistry, (regKey == null) ? "" : (regKey.Name + "/" + Parameter), value, flag);
			}
		}
	}
}
