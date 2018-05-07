using System;
using Microsoft.Win32;

namespace bs
{
	public sealed class bClientRegistryManager
	{
		public RegistryKey mBGPKey;

		public string mBGPString = "Software\\BlueStacksGP" + BSTweakerReg.Oem;

		private RegistryKey mBGPUserKey;

		private RegistryKey mBTVKey;

		private string mThemeName = string.Empty;

		private static volatile bClientRegistryManager sInstance;

		private static object syncRoot;

		public static bClientRegistryManager Instance
		{
			get
			{
				if (sInstance == null)
				{
					lock (syncRoot)
					{
						if (sInstance == null)
						{
							sInstance = new bClientRegistryManager();
						}
					}
				}
				return sInstance;
			}
		}

		public string ClientVersion
		{
			get
			{
				return Read(ref mBGPKey, "ClientVersion", "");
			}
			set
			{
				Write(ref mBGPKey, "ClientVersion", value);
			}
		}

		static bClientRegistryManager()
		{
			syncRoot = new object();
			syncRoot = new object();
		}

		private bClientRegistryManager()
		{
			mBGPKey = InitKey(mBGPString);
			mBGPUserKey = InitKey(mBGPString + "\\User");
			mBTVKey = InitKey(mBGPString + "\\BTV");
		}

		private static RegistryKey InitKey(string keyName)
		{
			return Registry.LocalMachine.OpenSubKey(keyName);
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
				Logs.E(S.Action.ReadRegistry, regKey.Name + "/" + Parameter, e);
			}
			if (NeedLog)
			{
				Logs.L_3(S.Action.ReadRegistry, regKey.Name + "/" + Parameter, val, flag);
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
				Logs.E(S.Action.WriteToRegistry, regKey.Name + "/" + Parameter, e);
			}
			if (NeedLog)
			{
				Logs.L_3(S.Action.WriteToRegistry, regKey.Name + "/" + Parameter, value, flag);
			}
		}
	}
}
