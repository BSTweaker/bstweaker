using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseDevice : IAnyVMDevice
	{
		private enum KeyOff
		{
			imei,
			androidid,
			imsi,
			simserial,
			pnumber,
			model,
			manufacturer
		}

		private string name;

		private int index;

		private Logger log = LogManager.GetCurrentClassLogger();

		public LDPlayerVMBaseDevice(string name)
		{
			this.name = name;
			Match match = Regex.Match(name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}

		public string GetAndroidId()
		{
			return GetConfigVmOff("propertySettings.phoneAndroidId");
		}

		public string GetIMEI()
		{
			return GetConfigVmOff("propertySettings.phoneIMEI");
		}

		public string GetIMSI()
		{
			return GetConfigVmOff("propertySettings.phoneIMSI");
		}

		public string GetSimSerial()
		{
			return GetConfigVmOff("propertySettings.phoneSimSerial");
		}

		public string GetPhoneNumber()
		{
			return GetConfigVmOff("propertySettings.phoneNumber");
		}

		public int GetAdbDebug()
		{
			if (!int.TryParse(GetConfigVmOff("basicSettings.adbDebug"), out var result))
			{
				return -1;
			}
			return result;
		}

		public bool SetAdbDebug(int state)
		{
			return SetConfigVmOffJson("basicSettings.adbDebug", state);
		}

		public bool SetAndroidId(string value)
		{
			return SetConfigVmOff(KeyOff.androidid, value);
		}

		public bool SetGps(double latitude, double longitude)
		{
			string text = longitude.ToString(CultureInfo.InvariantCulture);
			string text2 = latitude.ToString(CultureInfo.InvariantCulture);
			return string.IsNullOrEmpty(new LDPlayerC(name).Run("locate", "--LLI " + text + "," + text2));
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

		public bool SetPhoneNumber(string value)
		{
			return SetConfigVmOff(KeyOff.pnumber, value);
		}

		private bool SetConfigVmOff(KeyOff key, object value)
		{
			return string.IsNullOrEmpty(new LDPlayerC(name).Run("modify", string.Format("--{0} {1}", key, value)));
		}

		private string GetConfigVmOff(string key)
		{
			string result = "";
			if (JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, "config", string.Format("leidian{0}.config", index)))).TryGetValue(key, out var value))
			{
				result = value.ToString();
			}
			return result;
		}

		private bool SetConfigVmOffJson(string key, object value)
		{
			string text = Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, "config", string.Format("leidian{0}.config", index));
			Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(text));
			dictionary[key] = value;
			return Save(text, dictionary);
		}

		public bool Save(string fileName, Dictionary<string, object> dict)
		{
			try
			{
				using (StreamWriter textWriter = new StreamWriter(new FileStream(fileName, FileMode.Create, FileAccess.Write)))
				{
					JsonSerializer jsonSerializer = new JsonSerializer();
					jsonSerializer.NullValueHandling = NullValueHandling.Ignore;
					jsonSerializer.Formatting = Formatting.Indented;
					jsonSerializer.Serialize(textWriter, dict);
					return true;
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return false;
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
