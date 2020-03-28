using System;
using System.ComponentModel;
using DevExpress.XtraEditors;
using Engine;
using VirtualMachines;

namespace CustomControls.Helpers
{
	public class EmulatorSelectorHelper
	{
		private readonly EmulatorSelector selector;

		public EmulatorSelectorHelper(LookUpEdit lookUpEdit)
		{
			selector = MainEngine.Instance.EmulatorSelector;
			if (selector != null)
			{
				lookUpEdit.Properties.DataSource = selector.GetList();
				lookUpEdit.Properties.DisplayMember = "Name";
				lookUpEdit.Properties.ValueMember = "Emulator";
				lookUpEdit.QueryPopUp += Lue_QueryPopUp;
				lookUpEdit.EditValue = selector.Emulator;
				lookUpEdit.EditValueChanged += Lue_EditValueChanged;
			}
		}

		private void Lue_EditValueChanged(object sender, EventArgs e)
		{
			Emulator emulator = (Emulator)(sender as LookUpEdit).EditValue;
			selector.Emulator = emulator;
			selector.Save();
		}

		private void Lue_QueryPopUp(object sender, CancelEventArgs e)
		{
			if ((sender as LookUpEdit).Properties.ShowHeader)
			{
				LookUpEdit obj = sender as LookUpEdit;
				obj.Properties.PopulateColumns();
				obj.Properties.ShowHeader = false;
				obj.Properties.Columns["Emulator"].Visible = false;
			}
		}
	}
}
