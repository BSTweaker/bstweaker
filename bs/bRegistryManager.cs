using System;
using Microsoft.Win32;

namespace bs
{
	public class bRegistryManager
	{
		private RegistryKey mAgentKey;

		private RegistryKey mBaseKey;

		private string mBaseKeyPath = "";

		private RegistryKey mCloudKey;

		private string mCloudKeyPath = "";

		private RegistryKey mGMBaseKey;

		private string mGMBaseKeyPath = "";

		private RegistryKey mGMConfigKey;

		private string mGMConfigKeyPath = "";

		private RegistryKey mGMFilterKey;

		private RegistryKey mGMPreferencesKey;

		private string mGMPreferencesKeyPath = "";

		private RegistryKey mGMStatsKey;

		private RegistryKey mGuestsKey;

		private RegistryKey mClientKey;

		private string mClientBaseKeyPath = "";

		private RegistryKey mHostConfigKey;

		private string mHostConfigKeyPath = "";

		private RegistryKey mLogRotatorKey;

		private RegistryKey mLogRotatorServiceKey;

		private RegistryKey mMonitorsKey;

		private RegistryKey mUpdaterKey;

		private RegistryKey mUpdaterManifestKey;

		private RegistryKey mUserKey;

		private static volatile bRegistryManager sInstance;

		private static object syncRoot;

		private string version;

		private string partnerExePath;

		private string clientInstallDir;

		public static bRegistryManager Instance
		{
			get
			{
				if (sInstance == null)
				{
					lock (syncRoot)
					{
						if (sInstance == null)
						{
							bRegistryManager obj = new bRegistryManager();
							obj.Init();
							sInstance = obj;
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
				return Read(ref mBaseKey, "DataDir", "");
			}
			set
			{
				Write(ref mBaseKey, "DataDir", value);
			}
		}

		public string InstallDir
		{
			get
			{
				return Read(ref mBaseKey, "InstallDir", "");
			}
			set
			{
				Write(ref mBaseKey, "InstallDir", value);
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

		private bRegistryManager()
		{
		}

		static bRegistryManager()
		{
			sInstance = null;
			syncRoot = new object();
			sInstance = null;
		}

		private void Init()
		{
			mBaseKeyPath = "Software\\BlueStacks" + BSTweakerReg.Oem;
			mGMBaseKeyPath = mBaseKeyPath + "\\BlueStacksGameManager";
			mHostConfigKeyPath = mBaseKeyPath + "\\Config";
			mClientBaseKeyPath = mBaseKeyPath + "\\Client";
			mCloudKeyPath = mBaseKeyPath + "Agent\\Cloud";
			mGMConfigKeyPath = mBaseKeyPath + "\\BlueStacksGameManager\\Config";
			mGMPreferencesKeyPath = mBaseKeyPath + "\\BlueStacksGameManager\\Preferences";
			mBaseKey = InitKey(mBaseKeyPath);
			mAgentKey = InitKey(mBaseKeyPath + "\\Agent");
			mCloudKey = InitKey(mBaseKeyPath + "\\Agent\\Cloud");
			mGMBaseKey = InitKey(mBaseKeyPath + "\\BlueStacksGameManager");
			mGMConfigKey = InitKey(mBaseKeyPath + "\\BlueStacksGameManager\\Config");
			mGMFilterKey = InitKey(mBaseKeyPath + "\\BlueStacksGameManager\\Filter");
			mGMPreferencesKey = InitKey(mBaseKeyPath + "\\BlueStacksGameManager\\Preferences");
			mUserKey = InitKey(mBaseKeyPath + "\\User");
			mGMStatsKey = InitKey(mBaseKeyPath + "\\BlueStacksGameManager\\Stats");
			mHostConfigKey = InitKey(mBaseKeyPath + "\\Config");
			mClientKey = InitKey(mBaseKeyPath + "\\Client");
			mGuestsKey = InitKey(mBaseKeyPath + "\\Guests");
			mLogRotatorKey = InitKey(mBaseKeyPath + "\\LogRotator");
			mLogRotatorServiceKey = InitKey(mBaseKeyPath + "\\LogRotatorService");
			mMonitorsKey = InitKey(mBaseKeyPath + "\\Monitors");
			mUpdaterKey = InitKey(mBaseKeyPath + "\\Updater");
			mUpdaterManifestKey = InitKey(mBaseKeyPath + "\\Updater\\Manifest");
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
