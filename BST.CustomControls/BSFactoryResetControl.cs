using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;
using Engine.Sub;

namespace CustomControls
{
	public partial class BSFactoryResetControl : AnyVMBaseControl
	{
		private SpecificVMBSHelper helper;

		private readonly Dictionary<string, int> listDiskSizes = new Dictionary<string, int>
		{
			{ "4 Gb", 4 },
			{ "8 Gb", 8 },
			{ "16 Gb", 16 },
			{ "32 Gb", 32 },
			{ "64 Gb", 64 },
			{ "128 Gb", 128 },
			{ "256 Gb", 256 },
			{ "512 Gb", 512 }
		};

		public BSFactoryResetControl()
		{
			InitializeComponent();
			InitCombo();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			helper = MainEngine.Instance.SpecificVMBSHelper;
			if (helper != null && anyVMCollection != null)
			{
				sbApply.DataBindings.Add("Enabled", this, "isStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				ButtonState_Update(sender, e);
			}
		}

		private void InitCombo()
		{
			lueFactoryResetDiskSize.Properties.DataSource = listDiskSizes;
			lueFactoryResetDiskSize.Properties.DisplayMember = "Key";
			lueFactoryResetDiskSize.Properties.ValueMember = "Value";
			lueFactoryResetDiskSize.QueryPopUp += Lue_QueryPopUp;
			lueFactoryResetDiskSize.EditValue = 64;
		}

		private void SpecificVMBSHelper_ProgressChanged(object sender, EventArgsVmProgress e)
		{
			anyVMCollection.SetProgress(e.VmName, e.Percent);
		}

		private void sbApply_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(lueFactoryResetDiskSize.EditValue.ToString(), out var size))
			{
				size = 64;
			}
			Task.Factory.StartNew(() => helper.FactoryReset(anyVMCollection.GetPrimaryVmName, size));
		}

		private void Lue_QueryPopUp(object sender, CancelEventArgs e)
		{
			if ((sender as LookUpEdit).Properties.ShowHeader)
			{
				LookUpEdit obj = sender as LookUpEdit;
				obj.Properties.PopulateColumns();
				obj.Properties.ShowHeader = false;
				obj.Properties.Columns["Value"].Visible = false;
			}
		}
	}
}
