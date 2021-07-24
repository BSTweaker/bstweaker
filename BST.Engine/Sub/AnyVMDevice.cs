using System;
using System.Collections.Generic;
using System.Globalization;
using NLog;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace Engine.Sub
{
	public class AnyVMDevice
	{
		private AnyVMCollection anyVMCollection;

		private Logger log = LogManager.GetCurrentClassLogger();

		private readonly object _syncObject = new object();

		public AnyVMDevice(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
		}

		private string GetProperty(Func<string> func, string name, string comment)
		{
			string text = "";
			lock (_syncObject)
			{
				anyVMCollection.SetIsBusy(name, true);
				text = func();
				log.Info(string.Format("Device.{0}:{1}:{2}", comment, name, text));
				anyVMCollection.SetIsBusy(name, false);
				return text;
			}
		}

		private bool SetProperty(Func<string, bool> func, string name, string value, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = func(value);
			log.Info(string.Format("Device.Set {0}:{1}:{2}:{3}", comment, name, value, flag));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		private bool SetProperty(Func<string, string, bool> func, string name, string value1, string value2, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = func(value1, value2);
			log.Info(string.Format("Device.Set {0}:{1}:{2}:{3}:{4}", comment, name, value1, value2, flag));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		private bool SetProperty(Func<string, string, string, bool> func, string name, string value1, string value2, string value3, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = func(value1, value2, value3);
			log.Info(string.Format("Device.Set {0}:{1}:{2}:{3}:{4}:{5}", comment, name, value1, value2, value3, flag));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		private bool SetProperty(Func<string, string, string, string, bool> func, string name, string value1, string value2, string value3, string value4, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = func(value1, value2, value3, value4);
			log.Info(string.Format("Device.Set {0}:{1}:{2}:{3}:{4}:{5}:{6}", comment, name, value1, value2, value3, value4, flag));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		private bool SetProperty(Func<string, string, string, string, string, bool> func, string name, string value1, string value2, string value3, string value4, string value5, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = func(value1, value2, value3, value4, value5);
			log.Info(string.Format("Device.Set {0}:{1}:{2}:{3}:{4}:{5}:{6}:{7}", comment, name, value1, value2, value3, value4, value5, flag));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public Dictionary<DevicePropertyKey, DevicePropertyState> GetDeviceProperties()
		{
			return anyVMCollection.GetMainDevice().GetDeviceProperties();
		}

		public string GetIMEI(string name)
		{
			return GetProperty(anyVMCollection.GetDevice(name).GetIMEI, name, "IMEI");
		}

		public string GetAndroidId(string name)
		{
			return GetProperty(anyVMCollection.GetDevice(name).GetAndroidId, name, "Android ID");
		}

		public string GetIMSI(string name)
		{
			return GetProperty(anyVMCollection.GetDevice(name).GetIMSI, name, "IMSI");
		}

		public string GetSimSerial(string name)
		{
			return GetProperty(anyVMCollection.GetDevice(name).GetSimSerial, name, "Sim Serial");
		}

		public string GetPhoneNumber(string name)
		{
			return GetProperty(anyVMCollection.GetDevice(name).GetPhoneNumber, name, "Phone Number");
		}

		public string GetWifiName(string name)
		{
			return GetProperty(anyVMCollection.GetDevice(name).GetWifiName, name, "WiFi SSID");
		}

		public bool SetIMEI(string name, string value)
		{
			return SetProperty(anyVMCollection.GetDevice(name).SetIMEI, name, value, "IMEI");
		}

		public bool SetAndroidId(string name, string value)
		{
			return SetProperty(anyVMCollection.GetDevice(name).SetAndroidId, name, value, "Android ID");
		}

		public bool SetIMSI(string name, string value)
		{
			return SetProperty(anyVMCollection.GetDevice(name).SetIMSI, name, value, "IMSI");
		}

		public bool SetSimSerial(string name, string value)
		{
			return SetProperty(anyVMCollection.GetDevice(name).SetSimSerial, name, value, "Sim Serial");
		}

		public bool SetPhoneNumber(string name, string value)
		{
			return SetProperty(anyVMCollection.GetDevice(name).SetPhoneNumber, name, value, "Phone Number");
		}

		public bool SetWifiName(string name, string value)
		{
			return SetProperty(anyVMCollection.GetDevice(name).SetWiFiName, name, value, "WiFi SSID");
		}

		public bool SetPhone(string name, string model, string brand, string manufacturer)
		{
			return SetProperty(anyVMCollection.GetDevice(name).SetPhone, name, model, brand, manufacturer, "Phone");
		}

		public bool SetPhone(string name, string model, string brand, string manufacturer, string country_iso, string operator_code)
		{
			if (anyVMCollection.GetDevice(name) is BlueStacksVMBaseDevice blueStacksVMBaseDevice)
			{
				return SetProperty(blueStacksVMBaseDevice.SetPhone, name, model, brand, manufacturer, country_iso, operator_code, "Phone");
			}
			return false;
		}

		public bool SetPhoneOperator(string name, string country_code, string phone_code, string operator_code, string operator_name)
		{
			if (anyVMCollection.GetDevice(name) is BlueStacksVMBaseDevice)
			{
				return true;
			}
			return SetProperty(anyVMCollection.GetDevice(name).SetPhoneOperator, name, country_code, phone_code, operator_code, operator_name, "Operator");
		}

		public bool SetGps(string name, string latitude, string longitude)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			IAnyVMDevice device = anyVMCollection.GetDevice(name);
			latitude = (string.IsNullOrEmpty(latitude) ? "0" : latitude.Replace(",", "."));
			longitude = (string.IsNullOrEmpty(longitude) ? "0" : longitude.Replace(",", "."));
			double.TryParse(latitude, NumberStyles.Any, new CultureInfo("en-US"), out var result);
			double.TryParse(longitude, NumberStyles.Any, new CultureInfo("en-US"), out var result2);
			bool flag = device.SetGps(result, result2);
			log.Info("Device.Set Gps:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool CheckUnlock(string name)
		{
			bool result = true;
			if (anyVMCollection.GetDevice(name) is BlueStacksVMBaseDevice)
			{
				result = BlueStacksVMRootDrive.GetRootDrive(name, anyVMCollection.GetInfoPath(name), anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo).CheckUnlock();
			}
			return result;
		}
	}
}
