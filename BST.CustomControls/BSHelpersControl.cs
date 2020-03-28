using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;

namespace CustomControls
{
	public partial class BSHelpersControl : AnyVMBaseControl
	{
		private SpecificVMBSHelper helper;

		public BSHelpersControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			helper = MainEngine.Instance.SpecificVMBSHelper;
			if (helper != null && anyVMCollection != null)
			{
				sbPremiumPatch.DataBindings.Add("Enabled", this, "IsStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbPremiumUnPatch.DataBindings.Add("Enabled", this, "IsStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbPromoPatch.DataBindings.Add("Enabled", this, "IsStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				sbPromoUnPatch.DataBindings.Add("Enabled", this, "IsStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
			}
		}

		protected override void ButtonState_Update(object sender, EventArgs e)
		{
			base.IsStopButtonsEnabled = !anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsBusy || vmds.IsRunning);
		}

		private void sbPromoPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.PromoEnable());
		}

		private void sbPromoUnPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.PromoDisable());
		}

		private void sbPremiumPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.PremiumEnable());
		}

		private void sbPremiumUnPatch_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() => helper.PremiumDisable());
		}
	}
}
