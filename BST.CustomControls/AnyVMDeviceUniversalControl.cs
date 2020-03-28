using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using Engine;

namespace CustomControls
{
	public partial class AnyVMDeviceUniversalControl : AnyVMBaseControl
	{
		private string deviceProp;

		private Func<string> SetRandom;

		private Func<string, string> ReadProp;

		private Func<string, string, bool> Apply;

		private DeviceProperty dp;

		public string DeviceProp
		{
			get
			{
				return deviceProp;
			}
			set
			{
				lock (_syncObject)
				{
					if (!(value == deviceProp))
					{
						deviceProp = value;
						OnPropertyChanged("DeviceProp");
					}
				}
			}
		}

		public AnyVMDeviceUniversalControl()
		{
		}

		public AnyVMDeviceUniversalControl(DeviceProperty dp)
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				this.dp = dp;
				base.Load += AnyVMDeviceUniversalControl_Load;
			}
		}

		private void AnyVMDeviceUniversalControl_Load(object sender, EventArgs e)
		{
			lcProperty.Text = dp.Name;
			teProperty.DataBindings.Add("Text", this, "DeviceProp", false, DataSourceUpdateMode.OnPropertyChanged);
			teProperty.Properties.Mask.EditMask = dp.ValueMask;
			teProperty.Properties.MaxLength = dp.ValueMaxLength;
			SetRandom = dp.Random;
			ReadProp = dp.Read;
			Apply = dp.Apply;
			if (dp.State == "on")
			{
				sbReadProperty.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbReadProperty.DotColor = Color.Lime;
				sbApplyProperty.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbApplyProperty.DotColor = Color.Lime;
			}
		}

		private void AnyVMCollection_IsPrimaryChanged(object sender, EventArgsBool e)
		{
			sbReadProperty_Click(sender, e);
		}

		private void sbGenerateRandomProperty_Click(object sender, EventArgs e)
		{
			DeviceProp = SetRandom?.Invoke();
		}

		private void sbReadProperty_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				if (ReadProp != null)
				{
					string value = ReadProp(anyVMCollection.GetPrimaryVmName);
					if (!string.IsNullOrEmpty(value))
					{
						DeviceProp = value;
					}
				}
			});
		}

		private void sbApplyProperty_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				Apply?.Invoke(anyVMCollection.GetPrimaryVmName, DeviceProp);
			});
		}
	}
}
