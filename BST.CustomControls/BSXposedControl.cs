using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;

namespace CustomControls
{
	public partial class BSXposedControl : AnyVMBaseControl
	{
		private SpecificVMBSHelper helper;

		public BSXposedControl()
		{
			InitializeComponent();
			sbXposedPatch.Click += sbXposedPatch_Click;
			sbXposedUnPatch.Click += sbXposedUnPatch_Click;
			sbXposedInstall.Click += SbXposedInstall_Click;
			sbXposedFlash.Click += SbXposedFlash_Click;
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			helper = MainEngine.Instance.SpecificVMBSHelper;
			if (helper != null && anyVMCollection != null)
			{
				sbXposedPatch.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbXposedUnPatch.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbXposedInstall.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbXposedFlash.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
			}
		}

		private void sbXposedPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.XposedPatch(anyVMCollection.GetPrimaryVmName));
		}

		private void sbXposedUnPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.XposedUnPatch(anyVMCollection.GetPrimaryVmName));
		}

		private void SbXposedFlash_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.XposedFlash(anyVMCollection.GetPrimaryVmName));
		}

		private void SbXposedInstall_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.XposedInstallXposed(anyVMCollection.GetPrimaryVmName));
		}
	}
}
