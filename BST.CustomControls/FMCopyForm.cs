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
	public partial class FMCopyForm : XtraForm, ILanguage
	{
		private string directoryName;

		private bool overwrite = true;

		private char[] forbidden;

		public string DirectoryName
		{
			get
			{
				return directoryName;
			}
			set
			{
				directoryName = value;
			}
		}

		public bool Overwrite
		{
			get
			{
				return overwrite;
			}
			set
			{
				overwrite = value;
			}
		}

		public FMCopyForm(string vmName)
		{
			InitializeComponent();
			lcDirectoryName.DataBindings.Add("Text", this, "DirectoryName", false, DataSourceUpdateMode.OnPropertyChanged);
			ceOverwriteExist.DataBindings.Add("Checked", this, "Overwrite", false, DataSourceUpdateMode.OnPropertyChanged);
			base.Load += FMNameForm_Load;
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
			sbOk.Focus();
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
				forbidden = "|\\?*<\":>+[]/'".ToCharArray();
			}
			else
			{
				forbidden = Path.GetInvalidFileNameChars();
			}
		}

		public void UpdateLanguage(ResXResourceSet set)
		{
			this.LanguageTranslator(set);
		}

		private void sbOk_Click(object sender, EventArgs e)
		{
		}

		private void sbCancel_Click(object sender, EventArgs e)
		{
		}
	}
}
