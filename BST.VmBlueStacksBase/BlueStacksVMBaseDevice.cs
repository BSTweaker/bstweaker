using System;
using System.Globalization;
using FileEx;
using NLog;
using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public abstract class BlueStacksVMBaseDevice : IAnyVMDevice
	{
		protected readonly BlueStacksVMBase vm;

		protected readonly Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacksVMBaseDevice(BlueStacksVMBase vm)
		{
			this.vm = vm;
		}

		public virtual string GetIMEI()
		{
			return getProp("persist.sys.devId");
		}

		public virtual bool SetIMEI(string value)
		{
			bool flag = !string.IsNullOrEmpty(value) && setProp("setprop", "persist.sys.devId", value);
			log.Debug("Set IMEI:{0}:{1}", value, flag);
			return flag;
		}

		public virtual string GetAndroidId()
		{
			return getProp("ro.bst.device.android_id");
		}

		public virtual bool SetAndroidId(string value)
		{
			bool flag = !string.IsNullOrEmpty(value) && setProp("settings put secure", "android_id", value) && setProp("setprop", "ro.bst.device.android_id", value);
			log.Debug("Set Android Id:{0}:{1}", value, flag);
			return flag;
		}

		private string getProp(string propName)
		{
			new Actions(vm.Adb).RunAsRoot("getprop " + propName, out var answer);
			return answer;
		}

		private bool setProp(string cmd, string propName, string value)
		{
			Actions actions = new Actions(vm.Adb);
			actions.RunAsRoot("cat /system/etc/init.sh | grep -c '" + propName + "'", out var answer);
			try
			{
				FileExA.Remount(actions);
			}
			catch (Exception value2)
			{
				log.Error(value2);
			}
			string answer2;
			if (!(answer == "0"))
			{
				if (!(answer == "1"))
				{
				}
				actions.RunAsRoot("sed -i 's/" + cmd + " " + propName + ".*/" + cmd + " " + propName + " " + value + "/g' /system/etc/init.sh", out answer2);
			}
			else
			{
				actions.RunAsRoot("sed -i '1s/^/" + cmd + " " + propName + " " + value + "\n/' /system/etc/init.sh", out answer2);
			}
			actions.RunAsRoot(cmd + " " + propName + " " + value, out var answer3);
			return string.IsNullOrEmpty(answer3);
		}

		public virtual bool SetGps(double latitude, double longitude)
		{
			string text = latitude.ToString("N14", new CultureInfo("en-US"));
			string text2 = longitude.ToString("N14", new CultureInfo("en-US"));
			if (new Actions(vm.Adb).RunAsRoot("am broadcast -a android.action.BST_LOCATION_DATA -e latitude " + text + " -e longitude " + text2, out var answer))
			{
				return answer.Contains("Broadcast completed: result=0");
			}
			return false;
		}

		public string GetIMSI()
		{
			throw new NotImplementedException();
		}

		public string GetSimSerial()
		{
			throw new NotImplementedException();
		}

		public bool SetIMSI(string value)
		{
			throw new NotImplementedException();
		}

		public bool SetSimSerial(string value)
		{
			throw new NotImplementedException();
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
			string data = "arg={\"createcustomprofile\":\"true\",\"model\":\"" + model + "\",\"brand\":\"" + brand + "\",\"manufacturer\":\"" + manufacturer + "\"}";
			return new BlueStacksVMBaseHttpEx(Method.POST, PortType.BstAndroidPort, vm.Name, "changeDeviceProfile", data).Send().Contains("\"result\":\"ok\"");
		}

		public bool SetPhone(string model, string brand, string manufacturer, string country_iso, string operator_code)
		{
			string answer;
			bool flag = new Actions(vm.Adb).RunAsNoRoot("setprop bst.config.caCode " + country_iso, out answer);
			if (flag)
			{
				string data = "arg={\"createcustomprofile\":\"true\",\"model\":\"" + model + "\",\"brand\":\"" + brand + "\",\"manufacturer\":\"" + manufacturer + "\",\"caSelector\":\"se_" + operator_code + "\"}";
				answer = new BlueStacksVMBaseHttpEx(Method.POST, PortType.BstAndroidPort, vm.Name, "changeDeviceProfile", data).Send();
				flag = answer.Contains("\"result\":\"ok\"");
			}
			return flag;
		}

		public bool SetPhoneOperator(string country_code, string phone_code, string operator_code, string operator_name)
		{
			return true;
		}
	}
}
