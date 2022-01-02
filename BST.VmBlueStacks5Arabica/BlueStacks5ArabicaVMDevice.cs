using System;
using System.Globalization;
using FileEx;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMDevice : BlueStacksVMBaseDevice
	{
		public BlueStacks5ArabicaVMDevice(BlueStacksVMBase vm)
			: base(vm)
		{
		}

		public override string GetIMEI()
		{
			return getProp("bst.imei_id");
		}

		public override bool SetIMEI(string value)
		{
			bool flag = !string.IsNullOrEmpty(value) && setProp("setprop", "bst.imei_id", value);
			log.Debug("Set IMEI:{0}:{1}", value, flag);
			return flag;
		}

		public override string GetAndroidId()
		{
			return getProp("bst.android_id");
		}

		public override bool SetAndroidId(string value)
		{
			bool flag = !string.IsNullOrEmpty(value) && setProp("settings put secure", "android_id", value) && setProp("setprop", "bst.android_id", value);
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

		public override bool SetGps(double latitude, double longitude)
		{
			string text = latitude.ToString("N14", new CultureInfo("en-US"));
			string text2 = longitude.ToString("N14", new CultureInfo("en-US"));
			if (new Actions(vm.Adb).RunAsRoot("am startservice -n com.bluestacks.BstCommandProcessor/.BstCommandProcessorService -a setBstLocation --es latitude " + text + " --es longitude " + text2, out var answer))
			{
				return answer.Contains("act=setBstLocation cmp=com.bluestacks.BstCommandProcessor/.BstCommandProcessorService");
			}
			return false;
		}
	}
}
