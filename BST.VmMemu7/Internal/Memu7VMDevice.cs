using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using MemuHyperv;
using NLog;
using VirtualMachines;
using VmMemu7.Internal.Pipe;

namespace VmMemu7.Internal
{
	public class Memu7VMDevice : IAnyVMDevice, IAnyVMDeviceExtend
	{
		private enum KeyOff
		{
			imei,
			imsi,
			linenum,
			simserial,
			ssid,
			microvirt_vm_model,
			microvirt_vm_brand,
			microvirt_vm_manufacturer,
			longitude,
			latitude,
			is_customed_resolution,
			resolution_width,
			resolution_height,
			vbox_dpi,
			fps,
			memory,
			cpus,
			cpucap,
			graphics_render_mode,
			country_code,
			operator_countrycode,
			operator_iso,
			operator_mcc,
			operator_mnc,
			operator_network,
			operator_network2,
			enable_su,
			macaddress
		}

		private Memu7VM vm;

		private Logger log = LogManager.GetCurrentClassLogger();

		private object _syncObject = new object();

		public Memu7VMDevice(Memu7VM vm)
		{
			this.vm = vm;
		}

		public string GetAndroidId()
		{
			string command = "settings get secure android_id";
			new MemuPipeCPipe(vm.Name).SendCommand(command, out var answer);
			Match match = Regex.Match(answer, "[a-fA-F0-9]*");
			if (!match.Success)
			{
				return "";
			}
			return match.Value;
		}

		public string GetIMEI()
		{
			return GetConfigVmOn(KeyOff.imei) ?? GetConfigVmOff(KeyOff.imei);
		}

		public string GetIMSI()
		{
			return GetConfigVmOn(KeyOff.imsi) ?? GetConfigVmOff(KeyOff.imsi);
		}

		public string GetSimSerial()
		{
			return GetConfigVmOn(KeyOff.simserial) ?? GetConfigVmOff(KeyOff.simserial);
		}

		public string GetPhoneNumber()
		{
			return (GetConfigVmOn(KeyOff.linenum) ?? GetConfigVmOff(KeyOff.linenum)).Replace("+", "");
		}

		public string GetWifiName()
		{
			return GetConfigVmOn(KeyOff.ssid) ?? GetConfigVmOff(KeyOff.ssid);
		}

		public bool SetIMEI(string value)
		{
			if (SetConfigVmOn(KeyOff.imei, value))
			{
				return SetConfigVmOff(KeyOff.imei, value);
			}
			return false;
		}

		public bool SetIMSI(string value)
		{
			if (SetConfigVmOn(KeyOff.imsi, value))
			{
				return SetConfigVmOff(KeyOff.imsi, value);
			}
			return false;
		}

		public bool SetAndroidId(string value)
		{
			string command = "settings put secure android_id " + value;
			new MemuPipeCPipe(vm.Name).SendCommand(command, out var _);
			return true;
		}

		public bool SetSimSerial(string value)
		{
			if (SetConfigVmOn(KeyOff.simserial, value))
			{
				return SetConfigVmOff(KeyOff.simserial, value);
			}
			return false;
		}

		public bool SetPhoneNumber(string value)
		{
			if (value != null && !value.StartsWith("+"))
			{
				value = "+" + value;
			}
			if (SetConfigVmOn(KeyOff.linenum, value))
			{
				return SetConfigVmOff(KeyOff.linenum, value);
			}
			return false;
		}

		public bool SetWiFiName(string value)
		{
			if (SetConfigVmOn(KeyOff.ssid, value))
			{
				return SetConfigVmOff(KeyOff.ssid, value);
			}
			return false;
		}

		public bool SetPhone(string model, string brand, string manufacturer)
		{
			if (true && SetConfigVmOn(KeyOff.microvirt_vm_model, model) && SetConfigVmOn(KeyOff.microvirt_vm_brand, brand) && SetConfigVmOn(KeyOff.microvirt_vm_manufacturer, manufacturer) && SetConfigVmOff(KeyOff.microvirt_vm_model, model) && SetConfigVmOff(KeyOff.microvirt_vm_brand, brand))
			{
				return SetConfigVmOff(KeyOff.microvirt_vm_manufacturer, manufacturer);
			}
			return false;
		}

		public bool SetPhoneOperator(string country_code, string phone_code, string operator_code, string operator_name)
		{
			if (operator_code == null || operator_code.Length < 5)
			{
				return false;
			}
			string value = operator_code.Substring(0, 3);
			string value2 = operator_code.Substring(3);
			if (vm.InfoProcess.IsProcessRunning)
			{
				new MemuPipeCPipe(vm.Name).SendCommand("setprop \"gsm.operator.numeric\" \"" + operator_code + "\"");
				new MemuPipeCPipe(vm.Name).SendCommand("setprop \"gsm.sim.operator.numeric\" \"" + operator_code + "\"");
				new MemuPipeCPipe(vm.Name).SendCommand("setprop \"gsm.sim.operator.alpha\" \"" + operator_name + "\"");
				new MemuPipeCPipe(vm.Name).SendCommand("setprop \"gsm.operator.alpha\" \"" + operator_name + "\"");
				new MemuPipeCPipe(vm.Name).SendCommand("setprop \"gsm.network.type\" \"" + operator_name + "\"");
				new MemuPipeCPipe(vm.Name).SendCommand("setprop \"gsm.sim.operator.iso-country\" \"" + country_code + "\"");
				new MemuPipeCPipe(vm.Name).SendCommand("setprop \"gsm.operator.iso-country\" \"" + country_code + "\"");
			}
			if (true && SetConfigVmOff(KeyOff.country_code, country_code) && SetConfigVmOff(KeyOff.operator_iso, country_code) && SetConfigVmOff(KeyOff.operator_mcc, value) && SetConfigVmOff(KeyOff.operator_mnc, value2) && SetConfigVmOff(KeyOff.operator_network, operator_name))
			{
				return SetConfigVmOff(KeyOff.operator_network2, operator_name);
			}
			return false;
		}

		public void SetPhoneOperator(string country_code, string phone_code, string mcc, string mnc, string name)
		{
			SetConfigVmOff(KeyOff.country_code, phone_code);
			SetConfigVmOff(KeyOff.operator_mcc, mcc);
			SetConfigVmOff(KeyOff.operator_mnc, mnc);
			SetConfigVmOff(KeyOff.country_code, country_code);
			SetConfigVmOff(KeyOff.operator_iso, country_code);
			SetConfigVmOff(KeyOff.operator_network, name);
			SetConfigVmOff(KeyOff.operator_network2, name);
		}

		public void SetMemory(int value)
		{
			SetConfigVmOff(KeyOff.memory, value);
		}

		public void SetCPUs(int value)
		{
			SetConfigVmOff(KeyOff.cpus, value);
		}

		public void SetCpuLimit(int value)
		{
			SetConfigVmOff(KeyOff.cpucap, value);
		}

		public void SetFps(int value)
		{
			SetConfigVmOff(KeyOff.fps, value);
		}

		public void SetRenderMode(int value)
		{
			SetConfigVmOff(KeyOff.graphics_render_mode, value);
		}

		public void SetRootStatus(bool onOff)
		{
			SetConfigVmOff(KeyOff.enable_su, Convert.ToInt32(onOff));
		}

		public void SetResolution(Size size, int dpi)
		{
			SetConfigVmOff(KeyOff.is_customed_resolution, 1);
			SetConfigVmOff(KeyOff.resolution_width, size.Width);
			SetConfigVmOff(KeyOff.resolution_height, size.Height);
			SetConfigVmOff(KeyOff.vbox_dpi, dpi);
		}

		public void SetMacAddress(string value)
		{
			SetConfigVmOff(KeyOff.macaddress, value);
		}

		public bool SetGps(double latitude, double longitude)
		{
			string text = latitude.ToString("N14", new CultureInfo("en-US"));
			string text2 = longitude.ToString("N14", new CultureInfo("en-US"));
			bool flag = true;
			if (vm.InfoProcess.IsProcessRunning)
			{
				new MemuPipeMemuExe(vm.Name).SendCommand("SetBTSInfo##" + text + "##" + text2, out var answer);
				flag = answer.Contains("SUCCESS");
			}
			return flag && SetConfigVmOff(KeyOff.latitude, text) && SetConfigVmOff(KeyOff.longitude, text2);
		}

		public void SendText(string value)
		{
			new MemuPipeMemuExe(vm.Name).SendCommand("INPUT##" + value);
		}

		public void SetWiFiStatus_On(bool onOff)
		{
			string text = (onOff ? "connect" : "disconnect");
			new MemuC(vm.Name).Run(text);
		}

		private bool DirectAccessVBoxSet(string key, object value)
		{
			bool result = false;
			Memu7VBoxBase memu7VBoxBase = null;
			string aValue = Convert.ToString(value);
			lock (_syncObject)
			{
				try
				{
					memu7VBoxBase = ((!vm.InfoProcess.IsProcessRunning) ? ((Memu7VBoxBase)new Memu7VBoxLock(vm.Name)) : ((Memu7VBoxBase)new Memu7VBoxShared(vm.Name)));
					IMachine machine = memu7VBoxBase.Machine;
					machine.SetGuestPropertyValue(key, aValue);
					machine.SaveSettings();
					result = true;
				}
				catch (Exception value2)
				{
					log.Error(value2);
				}
				finally
				{
					memu7VBoxBase?.InternalCloseMachine();
				}
			}
			return result;
		}

		private string DirectAccessVBoxGet(string key)
		{
			string result = "";
			lock (_syncObject)
			{
				try
				{
					result = new Memu7VBoxNoLock(vm.Name).Machine.GetGuestPropertyValue(key);
				}
				catch (Exception value)
				{
					log.Error(value);
				}
			}
			return result;
		}

		private bool SetConfigVmOn(KeyOff key, string value)
		{
			bool result = true;
			if (vm.InfoProcess.IsProcessRunning)
			{
				new MemuPipeMemuExe(vm.Name).SendCommand(string.Format("setconfigex##{0}##{1}##{2}", vm.Name, key, value), out var answer);
				result = answer.Contains("SUCCESS");
			}
			return result;
		}

		private bool SetConfigVmOff(KeyOff key, object value)
		{
			return DirectAccessVBoxSet(key.ToString(), value);
		}

		private string GetConfigVmOn(KeyOff key)
		{
			if (vm.InfoProcess.IsProcessRunning)
			{
				new MemuPipeMemuExe(vm.Name).SendCommand(string.Format("getconfigex##{0}##{1}", vm.Name, key), out var answer);
				if (!answer.StartsWith("Value:"))
				{
					return null;
				}
				return answer.Replace("Value: ", "").Trim();
			}
			return null;
		}

		private string GetConfigVmOff(KeyOff key)
		{
			return DirectAccessVBoxGet(key.ToString());
		}
	}
}
