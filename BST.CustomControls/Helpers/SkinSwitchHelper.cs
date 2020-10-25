using System;
using System.ComponentModel;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Engine;

namespace CustomControls.Helpers
{
	public class SkinSwitchHelper
	{
		public SkinSwitchHelper(LookUpEdit lookUpEdit)
		{
			lookUpEdit.Properties.DataSource = ThemeSource.Instance.Source;
			lookUpEdit.Properties.DisplayMember = "Key";
			lookUpEdit.Properties.ValueMember = "Key";
			lookUpEdit.EditValue = Settings.Instance.Theme;
			lookUpEdit.Properties.EditValueChanged += Lue_EditValueChanged;
			lookUpEdit.QueryPopUp += Lue_QueryPopUp;
		}

		private void Lue_EditValueChanged(object sender, EventArgs e)
		{
			string text = (sender as LookUpEdit).EditValue.ToString();
			if (ThemeSource.Instance.Source.TryGetValue(text, out var value))
			{
				Settings.Instance.Theme = text;
				UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Bezier, value);
				Settings.Instance.Save();
			}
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
