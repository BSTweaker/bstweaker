using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker2
{
	internal class TabBackup
	{
		private static MainForm main;

		public TabBackup(MainForm Main)
		{
			main = Main;
			main.tabPageBackup.Enter += TabPageBackup_Enter;
			DataGridSettings(main.dataGridViewBackup);
			Global.DtBackups = BackupDevice.GetDataTableBackupDevice(P.DIR.BACKUP);
			main.dataGridViewBackup.DataSource = Global.DtBackups;
			main.listBoxBackupApps.DisplayMember = "Name";
			main.listBoxBackupApps.ValueMember = "";
			main.listBoxBackupApps.Click += ListBoxBackupApps_Click;
		}

		private void ListBoxBackupApps_Click(object sender, EventArgs e)
		{
			try
			{
				object selectedValue = (sender as ListBox).SelectedValue;
			}
			catch
			{
			}
		}

		private void TabPageBackup_Enter(object sender, EventArgs e)
		{
			DataGridView dataGridViewBackup = main.dataGridViewBackup;
			int num = 0;
			if (dataGridViewBackup.RowCount > 0 && dataGridViewBackup.CurrentCell != null && dataGridViewBackup.CurrentCell.RowIndex >= 0)
			{
				num = dataGridViewBackup.CurrentCell.RowIndex;
			}
			Global.DtBackups = BackupDevice.GetDataTableBackupDevice(P.DIR.BACKUP);
			dataGridViewBackup.DataSource = Global.DtBackups;
			if (dataGridViewBackup.RowCount > 0)
			{
				dataGridViewBackup.CurrentCell = ((dataGridViewBackup.RowCount > num) ? dataGridViewBackup[BackupDevice.HeaderEnums.Name.ToString(), num] : dataGridViewBackup[BackupDevice.HeaderEnums.Name.ToString(), dataGridViewBackup.RowCount - 1]);
			}
			ButtonLoadListApps_Click(sender, e);
		}

		internal void ButtonSaveListApps_Click(object sender, EventArgs e)
		{
		}

		internal void ButtonLoadListApps_Click(object sender, EventArgs e)
		{
			Global.BackupAppList = Serialize.LoadUniversal<App>(Path.Combine(P.DIR.APPS, P.FILE.XML.Apps));
			main.listBoxBackupApps.DataSource = Global.BackupAppList;
		}

		internal void CreateNewDevice(object sender, EventArgs e)
		{
			if (main.comboBoxPhones.Items.Count > 0 && Global.IsBlueStacksRunning)
			{
				main.comboBoxPhones.SelectedIndex = Utils.Rnd.Next(main.comboBoxPhones.Items.Count);
				main.gTabSettings.ButtonPhoneApply_Click(sender, e);
				main.gTabSettings.ButtonGUIDRandom_Click(sender, e);
				main.gTabSettings.ButtonGUIDApply_Click(sender, e);
				main.gTabSettings.ButtonGoogleAdvIDChange_Click(sender, e);
				main.comboBoxGuestResolution.SelectedIndex = Utils.Rnd.Next(main.comboBoxGuestResolution.Items.Count);
				main.gTabGonfig.ButtonResolutionApply_Click(sender, e);
			}
		}

		internal void SaveNewDevice(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerForSaveNewDevice_DoWork, WorkerForSaveNewDevice_RunWorkerCompleted);
		}

		private void WorkerForSaveNewDevice_DoWork(object sender, DoWorkEventArgs e)
		{
			bool flag = false;
			BackupDevice backupDevice = new BackupDevice
			{
				Name = "Backup-" + DateTime.Now.ToString("yyyyMMdd-hhmmss")
			};
			flag = backupDevice.GetFromRegistry();
			if (flag)
			{
				flag = backupDevice.SaveToFile();
				Global.DtBackups = BackupDevice.GetDataTableBackupDevice(P.DIR.BACKUP);
			}
			e.Result = flag;
		}

		private void WorkerForSaveNewDevice_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			DataGridView dataGridViewBackup = main.dataGridViewBackup;
			dataGridViewBackup.DataSource = Global.DtBackups;
			if (dataGridViewBackup.RowCount > 0)
			{
				dataGridViewBackup.CurrentCell = dataGridViewBackup[BackupDevice.HeaderEnums.Name.ToString(), dataGridViewBackup.RowCount - 1];
			}
			new Log(S.ACTION.CREATE_BACKUP, e.Result, LogLevel.L_5).Write();
		}

		internal void LoadBackup(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerForLoadBackup_DoWork, WorkerForLoadBackup_RunWorkerCompleted);
		}

		private void WorkerForLoadBackup_DoWork(object sender, DoWorkEventArgs e)
		{
			bool flag = false;
			try
			{
				DataGridView dataGridViewBackup = main.dataGridViewBackup;
				if (dataGridViewBackup.RowCount > 0 && dataGridViewBackup.CurrentRow.Index >= 0)
				{
					flag = (dataGridViewBackup[0, dataGridViewBackup.CurrentRow.Index].Value as BackupDevice).SetToRegistry();
				}
			}
			catch (Exception e2)
			{
				new LogCatch(S.ACTION.LOAD_BACKUP, e2).Write();
			}
			e.Result = flag;
		}

		private void WorkerForLoadBackup_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			if ((bool)e.Result)
			{
				main.gTabSettings.ButtonRefreshPhones_Click(new object(), new EventArgs());
				if (main.comboBoxPhones.SelectedIndex != -1)
				{
					Info.Phone = (string)main.comboBoxPhones.SelectedValue;
				}
			}
			new Log(S.ACTION.LOAD_BACKUP, e.Result, LogLevel.L_5).Write();
		}

		private void DataGridSettings(DataGridView dgv)
		{
			dgv.AutoGenerateColumns = false;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv.ReadOnly = true;
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Backup",
				DataPropertyName = BackupDevice.HeaderEnums.CurrentBackupDevice.ToString(),
				FillWeight = 25f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = false
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = BackupDevice.HeaderEnums.Name.ToString(),
				DataPropertyName = BackupDevice.HeaderEnums.Name.ToString(),
				FillWeight = 20f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = true
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = BackupDevice.HeaderEnums.FullPathToProfile.ToString(),
				DataPropertyName = BackupDevice.HeaderEnums.FullPathToProfile.ToString(),
				FillWeight = 40f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = false
			});
			dgv.AllowUserToAddRows = false;
			dgv.AllowUserToDeleteRows = false;
			dgv.RowHeadersVisible = false;
			dgv.MultiSelect = false;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		}

		internal void ButtonStartRunApp_Click(object sender, EventArgs e)
		{
			Bs.StartRunApp();
		}

		internal void ButtonBackupAccount_Click(object sender, EventArgs e)
		{
			BackupDevice.GetAccountDB("");
		}

		internal void ButtonBackupAccountLoad_Click(object sender, EventArgs e)
		{
			BackupDevice.PushAccountDB("");
		}

		internal void ButtonOpenApp_Click(object sender, EventArgs e)
		{
			if (Global.BackupAppList.Count > 0)
			{
				(main.listBoxBackupApps.SelectedValue as App).Open();
			}
		}

		internal void ButtonCloseApp_Click(object sender, EventArgs e)
		{
			if (Global.BackupAppList.Count > 0)
			{
				(main.listBoxBackupApps.SelectedValue as App).Close();
			}
		}

		internal void ButtonSaveAppData_Click(object sender, EventArgs e)
		{
		}

		internal void ButtonLoadAppData_Click(object sender, EventArgs e)
		{
		}

		internal void ButtonCleanApp_Click(object sender, EventArgs e)
		{
			if (Global.BackupAppList.Count > 0)
			{
				(main.listBoxBackupApps.SelectedValue as App).Clean();
			}
		}

		internal void ButtonInstallApp_Click(object sender, EventArgs e)
		{
			if (Global.BackupAppList.Count > 0)
			{
				(main.listBoxBackupApps.SelectedValue as App).Install();
			}
		}

		internal void ButtonUninstallApp_Click(object sender, EventArgs e)
		{
			if (Global.BackupAppList.Count > 0)
			{
				(main.listBoxBackupApps.SelectedValue as App).Uninstall();
			}
		}

		internal void ButtonSendText_Click(object sender, EventArgs e)
		{
			if (main.listBoxBackupText.SelectedIndex == -1)
			{
				main.listBoxBackupText.SelectedIndex = 0;
			}
			Utils.SendText(main.listBoxBackupText.SelectedItem.ToString());
		}

		internal void ButtonSendTap_Click(object sender, EventArgs e)
		{
			if (main.listBoxBackupTap.SelectedIndex == -1)
			{
				main.listBoxBackupTap.SelectedIndex = 0;
			}
			string[] array = main.listBoxBackupTap.SelectedItem.ToString().Split(',');
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			int.TryParse(array[0], out result);
			int.TryParse(array[1], out result2);
			int.TryParse(array[2], out result3);
			Utils.SendTap(result, result2, false);
			Thread.Sleep(result3);
		}

		internal void ButtonOffAnimation_Click(object sender, EventArgs e)
		{
			bool flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 settings put global development_settings_enabled 1", Adb.Redirect.RedirectStandardError).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 settings put global window_animation_scale 0", Adb.Redirect.RedirectStandardError).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 settings put global transition_animation_scale 0", Adb.Redirect.RedirectStandardError).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 settings put global animator_duration_scale 0", Adb.Redirect.RedirectStandardError).Run());
			new Log(S.ACTION.DISABLE_ANIMATION, flag, LogLevel.L_5).Write();
		}
	}
}
