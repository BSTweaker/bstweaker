using System;
using System.ComponentModel;
using DevExpress.Utils.Win;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Popup;
using FileManager;

namespace CustomControls.Helpers
{
	internal class FilePanelHelper
	{
		private FilePanelControl panel;

		public FilePanelHelper(FilePanelControl panel)
		{
			this.panel = panel;
			LookUpEdit lueEngine = panel.lueEngine;
			lueEngine.Properties.DataSource = FileManagerEngine.VmNames;
			lueEngine.Properties.DisplayMember = "Value";
			lueEngine.Properties.ValueMember = "Key";
			lueEngine.EditValue = panel.FmCollection.VmName;
			lueEngine.Properties.EditValueChanged += Properties_EditValueChanged;
			lueEngine.QueryPopUp += Lue_QueryPopUp;
			lueEngine.Popup += Lue_Popup;
		}

		private void Lue_QueryPopUp(object sender, CancelEventArgs e)
		{
			if ((sender as LookUpEdit).Properties.ShowHeader)
			{
				LookUpEdit obj = sender as LookUpEdit;
				obj.Properties.PopulateColumns();
				obj.Properties.ShowHeader = false;
				obj.Properties.Columns["Key"].Visible = false;
			}
		}

		private void Lue_Popup(object sender, EventArgs e)
		{
			PopupLookUpEditForm popupLookUpEditForm = (sender as IPopupControl).PopupWindow as PopupLookUpEditForm;
			int width = GetWidth(sender as LookUpEdit);
			if (popupLookUpEditForm != null && popupLookUpEditForm.Width > width)
			{
				popupLookUpEditForm.Width = width;
			}
		}

		private int GetWidth(LookUpEdit editor)
		{
			return editor?.Width ?? 0;
		}

		private void Properties_EditValueChanged(object sender, EventArgs e)
		{
			if (sender is LookUpEdit lookUpEdit)
			{
				string source = lookUpEdit.EditValue.ToString();
				panel.FmCollection.SetSource(source);
				panel.FmCollection.SetRootDirectory(panel.FmCollection.Drives[0]);
				panel.Init();
			}
		}
	}
}
