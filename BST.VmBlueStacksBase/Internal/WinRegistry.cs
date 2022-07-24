using System;
using Microsoft.Win32;
using NLog;

namespace VmBlueStacksBase.Internal
{
	public abstract class WinRegistry
	{
		protected Logger log = LogManager.GetCurrentClassLogger();

		protected T Read<T>(ref RegistryKey regKey, string Parameter, T DefaultValue, bool NeedLog = true)
		{
			T val = DefaultValue;
			try
			{
				val = (T)(regKey?.GetValue(Parameter, DefaultValue));
			}
			catch (Exception exception)
			{
				log.Error(exception, "{0}", (regKey == null) ? "" : (regKey.Name + "/" + Parameter));
			}
			if (NeedLog)
			{
				log.Debug("Registry:{0}:{1}", (regKey == null) ? "" : (regKey.Name + "/" + Parameter), val);
			}
			return val;
		}

		protected T Read<T>(string keyName, string Parameter, T DefaultValue, bool NeedLog = true)
		{
			T val = DefaultValue;
			RegistryKey registryKey = null;
			try
			{
				registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey(keyName, true);
				val = ((registryKey != null) ? ((T)registryKey.GetValue(Parameter, DefaultValue)) : DefaultValue);
			}
			catch (Exception exception)
			{
				log.Error(exception, "{0}", (registryKey == null) ? "" : (registryKey.Name + "/" + Parameter));
			}
			if (NeedLog)
			{
				log.Debug("Registry:{0}:{1}", (registryKey == null) ? "" : (registryKey.Name + "/" + Parameter), val);
			}
			return val;
		}

		protected void Write<T>(ref RegistryKey regKey, string Parameter, T value, bool NeedLog = true)
		{
			try
			{
				regKey.SetValue(Parameter, value);
				regKey.Flush();
			}
			catch (Exception exception)
			{
				log.Error(exception, "{0}", (regKey == null) ? "" : (regKey.Name + "/" + Parameter));
			}
			if (NeedLog)
			{
				log.Debug("{0}", (regKey == null) ? "" : (regKey.Name + "/" + Parameter));
			}
		}

		protected void Write<T>(string keyName, string Parameter, T value, bool NeedLog = true)
		{
			RegistryKey registryKey = null;
			try
			{
				registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey(keyName, true);
				registryKey.SetValue(Parameter, value);
				registryKey.Flush();
			}
			catch (Exception exception)
			{
				log.Error(exception, "{0}", (registryKey == null) ? "" : (registryKey.Name + "/" + Parameter));
			}
			if (NeedLog)
			{
				log.Debug("{0}", (registryKey == null) ? "" : (registryKey.Name + "/" + Parameter));
			}
		}
	}
}
