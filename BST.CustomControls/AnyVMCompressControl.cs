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
	public partial class AnyVMCompressControl : AnyVMBaseControl
	{
		private AnyVMCompress anyVMCompressor;

		public AnyVMCompressControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			anyVMCompressor = MainEngine.Instance.AnyVMCompressor;
			if (anyVMCompressor != null && anyVMCollection != null)
			{
				anyVMCompressor.ProgressChanged += AnyVMCompressor_ProgressChanged;
				sbZeroFill.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbCompress.DataBindings.Add("Enabled", this, "isStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				ButtonState_Update(sender, e);
			}
		}

		private void AnyVMCompressor_ProgressChanged(object sender, EventArgsVmProgress e)
		{
			anyVMCollection.SetProgress(e.VmName, e.Percent);
		}

		private void sbZeroFill_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => anyVMCompressor.DriveZeroFill(anyVMCollection.GetPrimaryVmName));
		}

		private void sbCompress_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => anyVMCompressor.DriveCompress(anyVMCollection.GetPrimaryVmName));
		}
	}
}
