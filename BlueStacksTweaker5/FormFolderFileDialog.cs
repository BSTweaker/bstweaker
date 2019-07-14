using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using bs2;

namespace BlueStacksTweaker5
{
	public partial class FormFolderFileDialog : Form
	{
		public FormFolderFileDialog()
		{
			InitializeComponent();
		}

		private void textBoxFolderFileName_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		private void checkBox_CheckedChanged(object sender, EventArgs e)
		{
			byte[] modeByte = new byte[12]
			{
				Convert.ToByte(checkBoxUID.Checked),
				Convert.ToByte(checkBoxGID.Checked),
				Convert.ToByte(checkBoxSticky.Checked),
				Convert.ToByte(checkBoxOwR.Checked),
				Convert.ToByte(checkBoxOwW.Checked),
				Convert.ToByte(checkBoxOwE.Checked),
				Convert.ToByte(checkBoxGrR.Checked),
				Convert.ToByte(checkBoxGrW.Checked),
				Convert.ToByte(checkBoxGrE.Checked),
				Convert.ToByte(checkBoxOtR.Checked),
				Convert.ToByte(checkBoxOtW.Checked),
				Convert.ToByte(checkBoxOtE.Checked)
			};
			labelOctalMode.Text = FileCommander.Instance.ConvertByteToOctal(modeByte);
		}

		private void checkBoxDialogIncludeSubfolderOwner_TextChanged(object sender, EventArgs e)
		{
			checkBoxDialogIncludeSubfolderPerm.Text = (sender as CheckBox).Text;
		}

		private void checkBoxDialogIncludeSubfolderPerm_CheckedChanged(object sender, EventArgs e)
		{
			if ((sender as CheckBox).Checked)
			{
				checkBoxDontSetExecuteChild.Checked = true;
				checkBoxDontSetExecuteChild.Enabled = true;
			}
			else
			{
				checkBoxDontSetExecuteChild.Enabled = false;
			}
		}

		private void labelDialogOwner_TextChanged(object sender, EventArgs e)
		{
			labelDialogOwnerPerm.Text = (sender as Label).Text;
		}

		private void labelDialogGroup_TextChanged(object sender, EventArgs e)
		{
			labelDialogGroupPerm.Text = (sender as Label).Text;
		}

		private void labelDialogOctal_Click(object sender, EventArgs e)
		{
		}

		private void panelPermissions_Paint(object sender, PaintEventArgs e)
		{
		}

		private void FormFolderFileDialog_Shown(object sender, EventArgs e)
		{
			textBoxFolderFileName.Focus();
		}
	}
}
