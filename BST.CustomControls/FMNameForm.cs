using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace CustomControls
{
	public partial class FMNameForm : XtraForm, ILanguage
	{
		private string fileName;

		private char[] forbidden;

		public string FileName
		{
			get
			{
				return fileName;
			}
			set
			{
				fileName = value;
			}
		}

		public FMNameForm(string vmName)
		{
			InitializeComponent();
			teName.DataBindings.Add("Text", this, "FileName", false, DataSourceUpdateMode.OnPropertyChanged);
			teName.KeyPress += TeName_KeyPress;
			SetForbidden(vmName);
			base.Load += FMNameForm_Load;
			base.KeyUp += FMNameForm_KeyUp;
			LanguageHelper.Instance.Refresh(this);
		}

		private void FMNameForm_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}

		private void FMNameForm_Load(object sender, EventArgs e)
		{
			teName.Focus();
		}

		private void TeName_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (forbidden.Contains(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\r')
			{
				sbOk.Focus();
			}
		}

		public void SetForbidden(string vmName)
		{
			if (vmName == "Windows")
			{
				forbidden = Path.GetInvalidFileNameChars().Where((char c) => c != '\b').ToArray();
			}
			else
			{
				forbidden = "|\\?*<\":>+[]/'".ToCharArray();
			}
		}

		public void UpdateLanguage(ResXResourceSet set)
		{
			this.LanguageTranslator(set);
		}
	}
}
