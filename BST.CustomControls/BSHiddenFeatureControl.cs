using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using VirtualMachines;

namespace CustomControls
{
	public partial class BSHiddenFeatureControl : AnyVMBaseControl
	{
		private SpecificVMBSHiddenFeature feature;

		public BSHiddenFeatureControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			feature = MainEngine.Instance.SpecificVMBSHiddenFeature;
			if (feature != null && anyVMCollection != null)
			{
				sbHomeScreenPatch.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbHomeScreentUnPatch.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				if (Settings.Instance.Emulator < Emulator.BlueStacks5_arabica)
				{
					lcSingleTabTitle.Visible = true;
					sbHomeScreenPatch.Click += sbCustomUIUnPatch_Click;
					sbHomeScreentUnPatch.Click += sbCustomUIPatch_Click;
				}
				else
				{
					lcBSHideLauncher.Visible = true;
					sbHomeScreenPatch.Click += sbBlueStackHomeFreeze_Click;
					sbHomeScreentUnPatch.Click += sbBlueStackHomeUnFreeze_Click;
				}
				ButtonState_Update(sender, e);
			}
		}

		private void sbCustomUIUnPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => feature.IsCustomUIForNCSoftDisable(anyVMCollection.GetPrimaryVmName));
		}

		private void sbCustomUIPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => feature.CustomUIForNCSoftEnable(anyVMCollection.GetPrimaryVmName));
		}

		private void sbBlueStackHomeFreeze_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => feature.BlueStacksHomeHide(anyVMCollection.GetPrimaryVmName));
		}

		private void sbBlueStackHomeUnFreeze_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => feature.BlueStacksHomeUnHide(anyVMCollection.GetPrimaryVmName));
		}
	}
}
