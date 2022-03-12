using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;
using Engine.Sub;
using VirtualMachines;

namespace CustomControls
{
	public partial class BSRootControl : AnyVMBaseControl
	{
		private SpecificVMBSRoot bsRoot;

		public BSRootControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			bsRoot = MainEngine.Instance.SpecificVMBSRoot;
			if (bsRoot != null && anyVMCollection != null)
			{
				bsRoot.ProgressChanged += BsRoot_ProgressChanged;
				sbRootPatch.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbRootUnPatch.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbInstallSuperSu.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbUpdateSuperSu.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbRootUnlock.DataBindings.Add("Enabled", this, "IsStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbRootLock.DataBindings.Add("Enabled", this, "IsStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				pRootAuto.DataBindings.Add("Visible", rgRootSelector, "SelectedIndex", false, DataSourceUpdateMode.OnPropertyChanged);
				pRootManual.DataBindings.Add("Visible", rgRootSelector, "SelectedIndex", false, DataSourceUpdateMode.OnPropertyChanged);
				pRootAuto.DataBindings["Visible"].Format += (object o, ConvertEventArgs ev) =>
				{
					ev.Value = (int)ev.Value == 0;
				};
				pRootManual.DataBindings["Visible"].Format += (object o, ConvertEventArgs ev) =>
				{
					ev.Value = (int)ev.Value == 1;
				};
				rgRootSelector.Height = 0;
				lcRootHyperVAttention.Visible = Settings.Instance.Emulator == Emulator.BlueStacks5_nxt_hyperv;
			}
		}

		private void BsRoot_ProgressChanged(object sender, EventArgsVmProgress e)
		{
			anyVMCollection.SetProgress(e.VmName, e.Percent);
		}

		private void sbRootLock_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => bsRoot.RootLock(anyVMCollection.GetPrimaryVmName));
		}

		private void sbRootUnlock_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => bsRoot.RootUnlock(anyVMCollection.GetPrimaryVmName));
		}

		private void sbPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => bsRoot.RootPatch(anyVMCollection.GetPrimaryVmName));
		}

		private void sbUnPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => bsRoot.RootUnPatch(anyVMCollection.GetPrimaryVmName));
		}

		private void sbInstallSuperSu_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => bsRoot.RootInstallSuperSu(anyVMCollection.GetPrimaryVmName));
		}

		private void sbUpdateSuperSu_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => bsRoot.RootUpdateSuperSu(anyVMCollection.GetPrimaryVmName));
		}

		private void sbRootAutoOn_Click(object sender, EventArgs e)
		{
		}

		private void sbRootAutoOff_Click(object sender, EventArgs e)
		{
		}
	}
}
