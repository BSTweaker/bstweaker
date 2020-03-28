using System;
using System.Globalization;
using System.Text.RegularExpressions;
using NLog;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMDevice : IAnyVMDevice
	{
		private enum KeyOff
		{
			imei,
			androidid,
			imsi,
			simserial,
			model,
			manufacturer
		}

		private string name;

		private int index;

		private Logger log = LogManager.GetCurrentClassLogger();

		public Nox6VMDevice(string name)
		{
			this.name = name;
			Match match = Regex.Match(name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}

		public string GetAndroidId()
		{
			throw new NotImplementedException();
		}

		public string GetIMEI()
		{
			throw new NotImplementedException();
		}

		public string GetIMSI()
		{
			throw new NotImplementedException();
		}

		public string GetSimSerial()
		{
			throw new NotImplementedException();
		}

		public bool SetAndroidId(string value)
		{
			return SetConfigVmOff(KeyOff.androidid, value);
		}

		public bool SetIMEI(string value)
		{
			return SetConfigVmOff(KeyOff.imei, value);
		}

		public bool SetIMSI(string value)
		{
			return SetConfigVmOff(KeyOff.imsi, value);
		}

		public bool SetSimSerial(string value)
		{
			return SetConfigVmOff(KeyOff.simserial, value);
		}

		public bool SetGps(double latitude, double longitude)
		{
			string text = longitude.ToString(CultureInfo.InvariantCulture);
			string text2 = latitude.ToString(CultureInfo.InvariantCulture);
			return string.IsNullOrEmpty(new NoxC(name).Run("locate", "-gps:" + text + "," + text2));
		}

		private bool SetConfigVmOff(KeyOff key, object value)
		{
			return string.IsNullOrEmpty(new NoxC(name).Run("modify", string.Format("-{0} {1}", key, value)));
		}

		private string GetConfigVmOff(KeyOff key)
		{
			return "";
		}

		public bool SetPhoneNumber(string value)
		{
			throw new NotImplementedException();
		}

		public string GetPhoneNumber()
		{
			throw new NotImplementedException();
		}

		public string GetWifiName()
		{
			throw new NotImplementedException();
		}

		public bool SetWiFiName(string value)
		{
			throw new NotImplementedException();
		}

		public bool SetPhone(string model, string brand, string manufacturer)
		{
			if (SetConfigVmOff(KeyOff.model, model))
			{
				return SetConfigVmOff(KeyOff.manufacturer, model);
			}
			return false;
		}

		public bool SetPhoneOperator(string country_code, string phone_code, string operator_code, string operator_name)
		{
			log.Debug("Not implemented yet");
			return false;
		}
	}
}
