using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Engine;
using Engine.Sub;
using Helpers;
using VirtualMachines;

namespace CustomControls
{
	public partial class AnyVMDeviceControl : AnyVMBaseControl
	{
		private AnyVMDevice device;

		public AnyVMDeviceControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			flpDeviceProps.Controls.Remove(anyVMDeviceUniversalControl1);
			device = MainEngine.Instance.AnyVMDevice;
			if (device != null && anyVMCollection != null)
			{
				Fill();
			}
		}

		private void Fill()
		{
			foreach (KeyValuePair<DevicePropertyKey, DevicePropertyState> deviceProperty in device.GetDeviceProperties())
			{
				if (deviceProperty.Key == DevicePropertyKey.imei)
				{
					AnyVMDeviceUniversalControl value = new AnyVMDeviceUniversalControl(new DeviceProperty("IMEI", Utils.RandomImei, device.GetIMEI, device.SetIMEI)
					{
						State = deviceProperty.Value.ToString(),
						ValueMask = "\\d*",
						ValueMaxLength = 15
					});
					flpDeviceProps.Controls.Add(value);
				}
				if (deviceProperty.Key == DevicePropertyKey.androidid)
				{
					AnyVMDeviceUniversalControl value2 = new AnyVMDeviceUniversalControl(new DeviceProperty("Android ID", () => Utils.RandomHEX(16), device.GetAndroidId, device.SetAndroidId)
					{
						State = deviceProperty.Value.ToString(),
						ValueMask = "[0-9A-Fa-f]*",
						ValueMaxLength = 16
					});
					flpDeviceProps.Controls.Add(value2);
				}
				if (deviceProperty.Key == DevicePropertyKey.imsi)
				{
					AnyVMDeviceUniversalControl value3 = new AnyVMDeviceUniversalControl(new DeviceProperty("IMSI", () => Utils.Random09(15), device.GetIMSI, device.SetIMSI)
					{
						State = deviceProperty.Value.ToString(),
						ValueMask = "\\d*",
						ValueMaxLength = 15
					});
					flpDeviceProps.Controls.Add(value3);
				}
				if (deviceProperty.Key == DevicePropertyKey.simserial)
				{
					AnyVMDeviceUniversalControl value4 = new AnyVMDeviceUniversalControl(new DeviceProperty("Sim Serial", () => Utils.Random09(20), device.GetSimSerial, device.SetSimSerial)
					{
						State = deviceProperty.Value.ToString(),
						ValueMask = "\\d*",
						ValueMaxLength = 20
					});
					flpDeviceProps.Controls.Add(value4);
				}
				if (deviceProperty.Key == DevicePropertyKey.wifissid)
				{
					AnyVMDeviceUniversalControl value5 = new AnyVMDeviceUniversalControl(new DeviceProperty("WiFi SSID", () => Utils.RandomLetter(6) + Utils.Random09(6), device.GetWifiName, device.SetWifiName)
					{
						State = deviceProperty.Value.ToString(),
						ValueMask = "[0-9A-Za-z]*",
						ValueMaxLength = 16
					});
					flpDeviceProps.Controls.Add(value5);
				}
			}
			AnyVMGpsControl value6 = new AnyVMGpsControl();
			flpDeviceProps.Controls.Add(value6);
		}
	}
}
