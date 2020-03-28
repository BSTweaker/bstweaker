using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using Engine;
using Engine.Sub;
using Helpers;
using VirtualMachines;

namespace CustomControls
{
	public partial class AnyVMGpsControl : AnyVMBaseControl
	{
		private AnyVMDevice device;

		private string longitude;

		private string latitude;

		public string Longitude
		{
			get
			{
				return longitude;
			}
			set
			{
				lock (_syncObject)
				{
					if (!(value == longitude))
					{
						longitude = value;
						OnPropertyChanged("Longitude");
					}
				}
			}
		}

		public string Latitude
		{
			get
			{
				return latitude;
			}
			set
			{
				lock (_syncObject)
				{
					if (!(value == latitude))
					{
						latitude = value;
						OnPropertyChanged("Latitude");
					}
				}
			}
		}

		public AnyVMGpsControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			device = MainEngine.Instance.AnyVMDevice;
			if (device != null && anyVMCollection != null)
			{
				if (Settings.Instance.Emulator <= Emulator.BlueStacks4_64 || Settings.Instance.Emulator == Emulator.Nox6)
				{
					sbApplyGps.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
					sbApplyGps.DotColor = Color.Lime;
				}
				teLatitude.DataBindings.Add("Text", this, "Latitude", false, DataSourceUpdateMode.OnPropertyChanged);
				teLongitude.DataBindings.Add("Text", this, "Longitude", false, DataSourceUpdateMode.OnPropertyChanged);
				ButtonState_Update(sender, e);
			}
		}

		private void sbGenerateRandomGps_Click(object sender, EventArgs e)
		{
			Latitude = (Utils.Rnd.NextDouble() * 180.0 - 90.0).ToString("N14");
			Longitude = (Utils.Rnd.NextDouble() * 360.0 - 180.0).ToString("N14");
		}

		private void sbApplyGps_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				device.SetGps(anyVMCollection.GetPrimaryVmName, Latitude, Longitude);
			});
		}
	}
}
