using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker3
{
	internal class TabSettings
	{
		private static MainForm main;

		public TabSettings(MainForm Main)
		{
			main = Main;
			main.tabPageSettings.Enter += TabPageSettings_Enter;
			main.comboBoxPhones.DisplayMember = "Name";
			main.comboBoxPhones.ValueMember = "FullPath";
			main.maskedTextBoxGUID_Data.KeyPress += MaskedTextBoxGUID_Data_KeyPress;
			main.DataGridViewSettings(main.dataGridViewGUID);
			main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			main.dataGridViewGUID.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Parameter",
				DataPropertyName = "Parameter",
				FillWeight = 40f
			});
			main.dataGridViewGUID.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "CalculatedValue",
				DataPropertyName = "CalculatedValue",
				FillWeight = 60f
			});
			main.dataGridViewGUID.SelectionChanged += main.DataGridView_SelectionChanged;
		}

		internal void ButtonPatchGUID_Click(object sender, EventArgs e)
		{
			if (Convert.ToBoolean((sender as Button).Tag))
			{
				if (Global.IsSystemGuidExist)
				{
					BsGUID.HdCommonPatch();
				}
				else
				{
					BsGUID.HdPlusDevicesPatch();
				}
			}
			else if (Global.IsSystemGuidExist)
			{
				BsGUID.HdCommonUnPatch();
			}
			else
			{
				BsGUID.HdPlusDevicesUnPatch();
			}
			main.maskedTextBoxGUID_Data.Text = Info.Guid;
			main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			TabPageSettings_Enter(sender, e);
		}

		internal void ButtonGoogleAdvIDChange_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerForButtonGoogleAdvIDChange_DoWork, Worker_RunWorkerForButtonGoogleAdvIDChangeCompleted);
			ButtonGoogleAdvIDRead_Click(sender, e);
		}

		private void WorkerForButtonGoogleAdvIDChange_DoWork(object sender, DoWorkEventArgs e)
		{
			Info.GoogleAdvID = "Clean";
		}

		private void Worker_RunWorkerForButtonGoogleAdvIDChangeCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			ButtonGoogleAdvIDRead_Click(sender, e);
		}

		internal void ButtonGoogleAdvIDRead_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerForButtonReadGoogleAdvID_DoWork, Worker_RunWorkerForButtonReadGoogleAdvIDCompleted);
		}

		private void Worker_RunWorkerForButtonReadGoogleAdvIDCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			main.labelGoogleAdvId.Text = (string)e.Result;
		}

		private void WorkerForButtonReadGoogleAdvID_DoWork(object sender, DoWorkEventArgs e)
		{
			if (Global.IsAdbConnected)
			{
				e.Result = Info.GoogleAdvID;
			}
		}

		internal void ButtonRefreshPhones_Click(object sender, EventArgs e)
		{
			main.maskedTextBoxGUID_Data.Text = Info.Guid;
			main.comboBoxPhones.DataSource = Info.GetPhoneList();
			main.comboBoxPhones.SelectedValue = BSTweakerReg.ReadPhone();
		}

		internal void ButtonOpenPhones_Click(object sender, EventArgs e)
		{
			if (Directory.Exists(P.DIR.Tweaker.Phones))
			{
				Process.Start(P.DIR.Tweaker.Phones);
			}
			else
			{
				MessageBox.Show(P.DIR.Tweaker.Phones + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
			}
		}

		internal void ButtonPhoneApply_Click(object sender, EventArgs e)
		{
			if (main.comboBoxPhones.SelectedIndex != -1)
			{
				UniversalMethods.WorkerUniversal(WorkerForButtonPhoneApply_DoWork, main.comboBoxPhones.SelectedValue);
			}
		}

		private void WorkerForButtonPhoneApply_DoWork(object sender, DoWorkEventArgs e)
		{
			Info.Phone = (string)e.Argument;
		}

		public void TabPageSettings_Enter(object sender, EventArgs e)
		{
			ButtonRefreshPhones_Click(sender, e);
			main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			Global.hHdUUIDState = (Global.IsSystemGuidExist ? BsGUID.HdCommonStateChecker : BsGUID.HdPlusDevicesStateChecker);
		}

		internal void ButtonGUIDApply_Click(object sender, EventArgs e)
		{
			if (main.maskedTextBoxGUID_Data.MaskFull)
			{
				Info.Guid = main.maskedTextBoxGUID_Data.Text;
				main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			}
		}

		internal void ButtonGUIDRandom_Click(object sender, EventArgs e)
		{
			main.maskedTextBoxGUID_Data.Text = BsGUID.RandomGUID();
		}

		private void MaskedTextBoxGUID_Data_KeyPress(object sender, KeyPressEventArgs e)
		{
			Check.IsHex(e);
		}
	}
}
