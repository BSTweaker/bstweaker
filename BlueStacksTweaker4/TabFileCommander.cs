using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using bs;
using BS2;

namespace BlueStacksTweaker4
{
	public class TabFileCommander
	{
		private enum FormMode
		{
			Chown,
			Chmod,
			Create,
			Rename,
			Delete
		}

		private class CopyArg
		{
			public FileInfoExtend From;

			public FileInfoExtend To;

			public int CountDown;
		}

		private static MainForm main;

		public TabFileCommander(MainForm Main)
		{
			main = Main;
			DataGridSettings(main.dataGridViewFCLeft, true);
			DataGridSettings(main.dataGridViewFCRight, false);
			main.labelFCLeft.Text = Global.CurrentPathFCLeft.FullName;
			main.labelFCRight.Text = Global.CurrentPathFCRight.FullName;
			main.tabPageFileCommander.Enter += TabPageFileCommander_Enter;
			main.dataGridViewFCLeft.CellDoubleClick += DataGridViewFC_CellDoubleClick;
			main.dataGridViewFCRight.CellDoubleClick += DataGridViewFC_CellDoubleClick;
			main.dataGridViewFCLeft.Click += DataGridViewFCLeft_Click;
			main.dataGridViewFCRight.Click += DataGridViewFCRight_Click;
		}

		private void DataGridViewFCRight_Click(object sender, EventArgs e)
		{
			DataGridView dataGridView = sender as DataGridView;
			if (dataGridView.RowCount > 0)
			{
				object value = dataGridView.CurrentRow.Cells[0].Value;
			}
		}

		private void DataGridViewFCLeft_Click(object sender, EventArgs e)
		{
			DataGridView dataGridView = sender as DataGridView;
			if (dataGridView.RowCount > 0)
			{
				object value = dataGridView.CurrentRow.Cells[0].Value;
			}
		}

		private void FormSettings(FormFolderFileDialog form, FormMode formMode)
		{
			form.textBoxFolderFileName.Enabled = false;
			form.panelOwner.Visible = false;
			form.panelPermissions.Visible = false;
			form.panelAccept.Visible = false;
			CheckBox checkBoxDialogIncludeSubfolderPerm = form.checkBoxDialogIncludeSubfolderPerm;
			CheckBox checkBoxDialogIncludeSubfolderOwner = form.checkBoxDialogIncludeSubfolderOwner;
			checkBoxDialogIncludeSubfolderPerm.Checked = checkBoxDialogIncludeSubfolderOwner.Checked = form.checkBoxDontSetExecuteChild.Checked = false;
			Panel panelAccept = form.panelAccept;
			Panel panelOwner = form.panelOwner;
			panelAccept.Location = panelOwner.Location = form.panelPermissions.Location = new Point(15, 59);
			switch (formMode)
			{
			case FormMode.Create:
				form.Text = "Create Folder";
				form.Size = new Size(400, 130);
				form.textBoxFolderFileName.Enabled = true;
				break;
			case FormMode.Rename:
				form.Text = "Rename";
				form.Size = new Size(400, 130);
				form.textBoxFolderFileName.Enabled = true;
				break;
			case FormMode.Delete:
				form.Text = "Delete";
				form.Size = new Size(400, 160);
				form.panelAccept.Visible = true;
				break;
			case FormMode.Chown:
				form.Text = "Change Owner";
				form.Size = new Size(400, 220);
				form.panelOwner.Visible = true;
				break;
			case FormMode.Chmod:
				form.Text = "Change Permissions";
				form.Size = new Size(400, 300);
				form.panelPermissions.Visible = true;
				break;
			}
			Button buttonDialogOk = form.buttonDialogOk;
			buttonDialogOk.Top = form.buttonDialogCancel.Top = form.Size.Height - 70;
		}

		internal static string ConvertByteToOctal(byte[] ModeByte)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < ModeByte.Length - 2; i += 3)
			{
				stringBuilder.Append((double)(int)ModeByte[i] * Math.Pow(2.0, 2.0) + (double)(int)ModeByte[i + 1] * Math.Pow(2.0, 1.0) + (double)(int)ModeByte[i + 2] * Math.Pow(2.0, 0.0));
			}
			return stringBuilder.ToString();
		}

		internal static byte[] ConvertStringModeToCharArray(string ModeString)
		{
			char[] array = ModeString.ToCharArray();
			byte[] array2 = new byte[12];
			if ((array[3] == 'S') | (array[3] == 's'))
			{
				array2[0] = 1;
			}
			if (array[3] == 's')
			{
				array2[5] = 1;
			}
			if ((array[6] == 'S') | (array[6] == 's'))
			{
				array2[1] = 1;
			}
			if (array[6] == 's')
			{
				array2[8] = 1;
			}
			if ((array[9] == 'T') | (array[9] == 't'))
			{
				array2[2] = 1;
			}
			if (array[9] == 't')
			{
				array2[11] = 1;
			}
			for (int i = 1; i < array.Length; i++)
			{
				if ((array[i] == 'r') | (array[i] == 'w') | (array[i] == 'x'))
				{
					array2[i + 2] = 1;
				}
			}
			return array2;
		}

		internal void FCChmod()
		{
			FileInfoExtend fileInfoExtend = main.dataGridViewFCRight.CurrentRow.Cells[0].Value as FileInfoExtend;
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
			byte[] array = ConvertStringModeToCharArray(fileInfoExtend.Attr);
			string text = ConvertByteToOctal(array);
			FormSettings(main.gFormFolderFileDialog, FormMode.Chmod);
			CheckBox checkBoxDialogIncludeSubfolderPerm = main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderPerm;
			checkBoxDialogIncludeSubfolderPerm.Visible = main.gFormFolderFileDialog.checkBoxDontSetExecuteChild.Visible = fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder;
			main.gFormFolderFileDialog.checkBoxUID.Checked = Convert.ToBoolean(array[0]);
			main.gFormFolderFileDialog.checkBoxGID.Checked = Convert.ToBoolean(array[1]);
			main.gFormFolderFileDialog.checkBoxSticky.Checked = Convert.ToBoolean(array[2]);
			main.gFormFolderFileDialog.checkBoxOwR.Checked = Convert.ToBoolean(array[3]);
			main.gFormFolderFileDialog.checkBoxOwW.Checked = Convert.ToBoolean(array[4]);
			main.gFormFolderFileDialog.checkBoxOwE.Checked = Convert.ToBoolean(array[5]);
			main.gFormFolderFileDialog.checkBoxGrR.Checked = Convert.ToBoolean(array[6]);
			main.gFormFolderFileDialog.checkBoxGrW.Checked = Convert.ToBoolean(array[7]);
			main.gFormFolderFileDialog.checkBoxGrE.Checked = Convert.ToBoolean(array[8]);
			main.gFormFolderFileDialog.checkBoxOtR.Checked = Convert.ToBoolean(array[9]);
			main.gFormFolderFileDialog.checkBoxOtW.Checked = Convert.ToBoolean(array[10]);
			main.gFormFolderFileDialog.checkBoxOtE.Checked = Convert.ToBoolean(array[11]);
			main.gFormFolderFileDialog.labelOctalMode.Text = text;
			main.gFormFolderFileDialog.ShowDialog();
			if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK)
			{
				DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
				int rowIndex = dataGridViewFCRight.CurrentCell.RowIndex;
				if (main.gFormFolderFileDialog.checkBoxDontSetExecuteChild.Checked)
				{
					string text2 = main.gFormFolderFileDialog.labelOctalMode.Text;
					string text3 = text2.Substring(0, 1) + text2.Substring(1).Replace("7", "6").Replace("5", "4")
						.Replace("3", "2")
						.Replace("1", "0");
					new Adb("shell \"/system/xbin/bstk/su 0 find " + fileInfoExtend.FullName + " -type d -exec chmod " + text2 + " {} \\; \"", Adb.Redirect.RedirectStandardOutput).Run();
					new Adb("shell \"/system/xbin/bstk/su 0 find " + fileInfoExtend.FullName + " -type f -exec chmod " + text3 + " {} \\;\"", Adb.Redirect.RedirectStandardOutput).Run();
				}
				else
				{
					new Adb("shell /system/xbin/bstk/su 0 busybox chmod " + (main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderPerm.Checked ? "-R " : "") + main.gFormFolderFileDialog.labelOctalMode.Text + " " + fileInfoExtend.FullName, Adb.Redirect.RedirectStandardOutput).Run();
				}
				FillFCRight(new object(), new EventArgs());
				RestoreIndex(dataGridViewFCRight, rowIndex);
			}
		}

		internal void FCChown(string Owner = null, string Group = null)
		{
			FileInfoExtend fileInfoExtend = main.dataGridViewFCRight.CurrentRow.Cells[0].Value as FileInfoExtend;
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
			List<Owner> owners = GetOwners();
			List<Owner> owners2 = GetOwners();
			main.gFormFolderFileDialog.comboBoxOwners.DataSource = owners;
			main.gFormFolderFileDialog.comboBoxOwners.DisplayMember = "FullInfo";
			main.gFormFolderFileDialog.comboBoxOwners.ValueMember = "U0_A";
			main.gFormFolderFileDialog.comboBoxGroups.DataSource = owners2;
			main.gFormFolderFileDialog.comboBoxGroups.DisplayMember = "FullInfo";
			main.gFormFolderFileDialog.comboBoxGroups.ValueMember = "U0_A";
			FormSettings(main.gFormFolderFileDialog, FormMode.Chown);
			main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderOwner.Visible = fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder;
			int num = owners2.FindIndex(new Owner(fileInfoExtend.Group).IndexOf);
			int num2 = owners.FindIndex(new Owner(fileInfoExtend.Owner).IndexOf);
			if (num != -1)
			{
				main.gFormFolderFileDialog.comboBoxGroups.SelectedIndex = num;
			}
			if (num2 != -1)
			{
				main.gFormFolderFileDialog.comboBoxOwners.SelectedIndex = num2;
			}
			main.gFormFolderFileDialog.ShowDialog();
			if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK)
			{
				DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
				int rowIndex = dataGridViewFCRight.CurrentCell.RowIndex;
				new Adb(string.Concat("shell /system/xbin/bstk/su 0 busybox chown ", main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderOwner.Checked ? "-R " : "", main.gFormFolderFileDialog.comboBoxOwners.SelectedValue, ".", main.gFormFolderFileDialog.comboBoxGroups.SelectedValue, " ", fileInfoExtend.FullName), Adb.Redirect.RedirectStandardOutput).Run();
				FillFCRight(new object(), new EventArgs());
				RestoreIndex(dataGridViewFCRight, rowIndex);
			}
		}

		private List<Owner> GetOwners()
		{
			List<Owner> list = new List<Owner>();
			list.Add(new Owner(0, "root"));
			list.Add(new Owner(1000, "system"));
			list.Add(new Owner(1001, "radio"));
			list.Add(new Owner(1002, "bluetooth"));
			list.Add(new Owner(1003, "graphics"));
			list.Add(new Owner(1004, "input"));
			list.Add(new Owner(1005, "audio"));
			list.Add(new Owner(1006, "camera"));
			list.Add(new Owner(1007, "log"));
			list.Add(new Owner(1008, "compass"));
			list.Add(new Owner(1009, "mount"));
			list.Add(new Owner(1010, "wifi"));
			list.Add(new Owner(1011, "adb"));
			list.Add(new Owner(1012, "install"));
			list.Add(new Owner(1013, "media"));
			list.Add(new Owner(1014, "dhcp"));
			list.Add(new Owner(1015, "sdcard_rw"));
			list.Add(new Owner(1016, "vpn"));
			list.Add(new Owner(1017, "keystore"));
			list.Add(new Owner(1018, "usb"));
			list.Add(new Owner(1019, "drm"));
			list.Add(new Owner(1020, "mdnsr"));
			list.Add(new Owner(1021, "gps"));
			list.Add(new Owner(1023, "media_rw"));
			list.Add(new Owner(1024, "mtp"));
			list.Add(new Owner(1026, "drmrpc"));
			list.Add(new Owner(1027, "nfc"));
			list.Add(new Owner(1028, "sdcard_r"));
			list.Add(new Owner(1029, "clat"));
			list.Add(new Owner(1030, "loop_radio"));
			list.Add(new Owner(1031, "mediadrm"));
			list.Add(new Owner(1032, "package_info"));
			list.Add(new Owner(1033, "sdcard_pics"));
			list.Add(new Owner(1034, "sdcard_av"));
			list.Add(new Owner(1035, "sdcard_all"));
			list.Add(new Owner(1036, "logd"));
			list.Add(new Owner(1037, "shared_relro"));
			list.Add(new Owner(1038, "dbus"));
			list.Add(new Owner(1039, "tlsdate"));
			list.Add(new Owner(1040, "mediaex"));
			list.Add(new Owner(1041, "audioserver"));
			list.Add(new Owner(1042, "metrics_coll"));
			list.Add(new Owner(1043, "metricsd"));
			list.Add(new Owner(1044, "webserv"));
			list.Add(new Owner(1045, "debuggerd"));
			list.Add(new Owner(1046, "mediacodec"));
			list.Add(new Owner(1047, "cameraserver"));
			list.Add(new Owner(1048, "firewall"));
			list.Add(new Owner(1049, "trunks"));
			list.Add(new Owner(1050, "nvram"));
			list.Add(new Owner(1051, "dns"));
			list.Add(new Owner(1052, "dns_tether"));
			list.Add(new Owner(1053, "webview_zygote"));
			list.Add(new Owner(1054, "vehicle_network"));
			list.Add(new Owner(1055, "media_audio"));
			list.Add(new Owner(1056, "media_video"));
			list.Add(new Owner(1057, "media_image"));
			list.Add(new Owner(2000, "shell"));
			list.Add(new Owner(2001, "cache"));
			list.Add(new Owner(2002, "diag"));
			list.Add(new Owner(3001, "net_bt_admin"));
			list.Add(new Owner(3002, "net_bt"));
			list.Add(new Owner(3003, "inet"));
			list.Add(new Owner(3004, "net_raw"));
			list.Add(new Owner(3005, "net_admin"));
			list.Add(new Owner(3006, "net_bw_stats"));
			list.Add(new Owner(3007, "net_bw_acct"));
			list.Add(new Owner(3008, "net_bt_stack"));
			list.Add(new Owner(3009, "readproc"));
			list.Add(new Owner(3010, "wakelock"));
			list.Add(new Owner(9997, "everybody"));
			list.Add(new Owner(9998, "misc"));
			list.Add(new Owner(9999, "nobody"));
			string[] array = new Adb("shell \" /system/xbin/bstk/su 0 cat /data/system/packages.list | awk '{OFS=\"\"|\"\"\"\"; print $1,$2}' \"", Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
			foreach (string text in array)
			{
				if (text.Contains("|") && text.Split('|').Length >= 2)
				{
					string[] array2 = text.Split('|');
					int result;
					if (int.TryParse(array2[1], out result) && result >= 10000)
					{
						list.Add(new Owner(result, array2[0]));
					}
				}
			}
			list.Sort();
			return list;
		}

		internal void FCGoToFolder(string FullFolderName)
		{
			CreateFolderBS(FullFolderName);
			Global.CurrentPathFCRight = FileCommander.GetParentInfo(FullFolderName);
			FillFCRight(new object(), new EventArgs());
		}

		internal void FCRename()
		{
			FileInfoExtend fileInfoExtend = main.dataGridViewFCRight.CurrentRow.Cells[0].Value as FileInfoExtend;
			FormSettings(main.gFormFolderFileDialog, FormMode.Rename);
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
			main.gFormFolderFileDialog.ShowDialog();
			if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(main.gFormFolderFileDialog.textBoxFolderFileName.Text))
			{
				DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
				int rowIndex = dataGridViewFCRight.CurrentCell.RowIndex;
				string text = ((Global.CurrentPathFCRight.FullName == "/") ? string.Format("{0}{1}", Global.CurrentPathFCRight.FullName, main.gFormFolderFileDialog.textBoxFolderFileName.Text.Replace(" ", "")) : string.Format("{0}/{1}", Global.CurrentPathFCRight.FullName, main.gFormFolderFileDialog.textBoxFolderFileName.Text.Replace(" ", "")));
				new Adb("shell /system/xbin/bstk/su 0 mv " + fileInfoExtend.FullName + " " + text, Adb.Redirect.RedirectStandardOutput).Run();
				FillFCRight(new object(), new EventArgs());
				RestoreIndex(dataGridViewFCRight, rowIndex);
			}
		}

		internal void FCCreateFolder(bool LeftRight)
		{
			FormSettings(main.gFormFolderFileDialog, FormMode.Create);
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = string.Empty;
			main.gFormFolderFileDialog.ShowDialog();
			if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(main.gFormFolderFileDialog.textBoxFolderFileName.Text))
			{
				if (LeftRight)
				{
					FCCreateFolderLeft(main.gFormFolderFileDialog.textBoxFolderFileName.Text);
				}
				else
				{
					FCCreateFolderRight(main.gFormFolderFileDialog.textBoxFolderFileName.Text.Replace(" ", ""));
				}
			}
		}

		private void FCCreateFolderLeft(string FolderName)
		{
			DataGridView dataGridViewFCLeft = main.dataGridViewFCLeft;
			Directory.CreateDirectory(Path.Combine(Global.CurrentPathFCLeft.FullName, FolderName));
			FillFCLeft(new object(), new EventArgs());
			int num = FCRowIndex(dataGridViewFCLeft, FolderName);
			if (num != -1)
			{
				dataGridViewFCLeft.CurrentCell = dataGridViewFCLeft.Rows[num].Cells[ColIndex(dataGridViewFCLeft, FileCommander.HeaderEnums.Name)];
			}
		}

		private void FCCreateFolderRight(string FolderName)
		{
			DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
			string fullFolderName = string.Format((Global.CurrentPathFCRight.FullName == "/") ? "{0}{1}" : "{0}/{1}", Global.CurrentPathFCRight.FullName, FolderName);
			CreateFolderBS(fullFolderName);
			FillFCRight(new object(), new EventArgs());
			int num = FCRowIndex(dataGridViewFCRight, FolderName);
			if (num != -1)
			{
				dataGridViewFCRight.CurrentCell = dataGridViewFCRight.Rows[num].Cells[ColIndex(dataGridViewFCRight, FileCommander.HeaderEnums.Name)];
			}
		}

		private void CreateFolderBS(string FullFolderName)
		{
			string text = new Adb("shell \"/system/xbin/bstk/su 0 stat -t " + FullFolderName + " \"", Adb.Redirect.RedirectStandardOutput).Run();
			if (text.Contains("No such file or directory"))
			{
				text = new Adb("shell /system/xbin/bstk/su 0 mkdir \"" + FullFolderName + "\"", Adb.Redirect.RedirectStandardOutput).Run();
				Logs.L_5(S.Action.CREATE_FOLDER, text, string.IsNullOrEmpty(text));
			}
		}

		internal void FCDelete(bool LeftRight)
		{
			DataGridView dataGridView = (LeftRight ? main.dataGridViewFCLeft : main.dataGridViewFCRight);
			int rowIndex = dataGridView.CurrentCell.RowIndex;
			FormSettings(main.gFormFolderFileDialog, FormMode.Delete);
			FileInfoExtend fileInfoExtend = (FileInfoExtend)dataGridView.CurrentRow.Cells[0].Value;
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
			main.gFormFolderFileDialog.labelDialogAccept.Text = ((fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder) ? Lng.ACCEPT_DELETE_FOLDER : Lng.ACCEPT_DELETE_FILE);
			main.gFormFolderFileDialog.ShowDialog();
			if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK)
			{
				if (LeftRight)
				{
					if (fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder)
					{
						FCDeleteFolderLeft(fileInfoExtend.FullName);
					}
					else
					{
						FCDeleteFileLeft(fileInfoExtend.FullName);
					}
					FillFCLeft(new object(), new EventArgs());
				}
				else
				{
					if (fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder)
					{
						FCDeleteFolderRight(fileInfoExtend.FullName);
					}
					else
					{
						FCDeleteFileRight(fileInfoExtend.FullName);
					}
					FillFCRight(new object(), new EventArgs());
				}
			}
			RestoreIndex(dataGridView, rowIndex);
		}

		private void FCDeleteFileLeft(string FullFileName)
		{
			try
			{
				if (File.Exists(FullFileName))
				{
					File.Delete(FullFileName);
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.DELETE, e);
			}
		}

		private void FCDeleteFolderLeft(string FullFileName)
		{
			try
			{
				if (Directory.Exists(FullFileName))
				{
					Directory.Delete(FullFileName, true);
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.DELETE, e);
			}
		}

		private void FCDeleteFileRight(string FullFileName)
		{
			new Adb("shell /system/xbin/bstk/su 0 rm -f " + FullFileName, Adb.Redirect.RedirectStandardError).Run();
		}

		private void FCDeleteFolderRight(string FullFileName)
		{
			new Adb("shell /system/xbin/bstk/su 0 rm -rf " + FullFileName, Adb.Redirect.RedirectStandardError).Run();
		}

		internal void FCCopyRight()
		{
			if (main.dataGridViewFCRight.CurrentRow != null)
			{
				FileInfoExtend fileInfoExtend = main.dataGridViewFCRight.CurrentRow.Cells[0].Value as FileInfoExtend;
				FileInfoExtend fileInfoExtend2 = (FileInfoExtend)Global.CurrentPathFCLeft.Clone();
				fileInfoExtend2.FullName = Path.Combine(Global.CurrentPathFCLeft.FullName, fileInfoExtend.Name);
				if (fileInfoExtend.Length >= GetFreeSpace(true))
				{
					MessageBox.Show("Not enough free space", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				}
				else if (fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder)
				{
					UniversalMethods.WorkerUniversal(WorkerForButtonFCCopyRightFolder_DoWork, WorkerForButtonFCCopy_ProgressChanged, WorkerForButtonFCCopy_RunWorkerCompleted, new CopyArg
					{
						From = fileInfoExtend,
						To = fileInfoExtend2,
						CountDown = 0
					});
					main.gFormProgress.ShowDialog();
				}
				else
				{
					UniversalMethods.WorkerUniversal(WorkerForButtonFCCopyRight_DoWork, WorkerForButtonFCCopy_ProgressChanged, WorkerForButtonFCCopy_RunWorkerCompleted, new CopyArg
					{
						From = fileInfoExtend,
						To = fileInfoExtend2,
						CountDown = 0
					});
					main.gFormProgress.ShowDialog();
				}
			}
		}

		internal void FCCopyLeft()
		{
			if (Global.Refactoring)
			{
				Global.tokenSource = new CancellationTokenSource();
				CancellationToken token = Global.tokenSource.Token;
				R_FileCommander_WindowsToAndroid fc = new R_FileCommander_WindowsToAndroid();
				fc.ProgressChanged += Fc_ProgressChanged;
				fc.WorkCompleted += Fc_WorkCompleted;
				FileInfoExtend SumFileInfoInWindows_From = main.dataGridViewFCLeft.CurrentRow.Cells[0].Value as FileInfoExtend;
				FileInfoExtend SumFileInfoInAndroid_To = (FileInfoExtend)Global.CurrentPathFCRight.Clone();
				SumFileInfoInAndroid_To.FullName = string.Format("{0}/{1}", (Global.CurrentPathFCRight.FullName == "/") ? string.Empty : Global.CurrentPathFCRight.FullName, SumFileInfoInWindows_From.Name);
				Task<bool> task = Task<bool>.Factory.StartNew(() => fc.CopyFileWindowsToAndroid(SumFileInfoInWindows_From, SumFileInfoInAndroid_To, token), token);
				Console.WriteLine("Process running...");
				Global.WorkerBusy = true;
				main.gFormProgress.ShowDialog();
				Console.WriteLine(task.Status);
			}
			else if (main.dataGridViewFCLeft.CurrentRow != null)
			{
				FileInfoExtend fileInfoExtend = main.dataGridViewFCLeft.CurrentRow.Cells[0].Value as FileInfoExtend;
				FileInfoExtend fileInfoExtend2 = (FileInfoExtend)Global.CurrentPathFCRight.Clone();
				fileInfoExtend2.FullName = string.Format("{0}/{1}", (Global.CurrentPathFCRight.FullName == "/") ? string.Empty : Global.CurrentPathFCRight.FullName, fileInfoExtend.Name);
				if (fileInfoExtend.Length >= GetFreeSpace(false))
				{
					MessageBox.Show("Not enough free space", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				}
				else if (fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder)
				{
					UniversalMethods.WorkerUniversal(WorkerForButtonFCCopyLeftFolder_DoWork, WorkerForButtonFCCopy_ProgressChanged, WorkerForButtonFCCopy_RunWorkerCompleted, new CopyArg
					{
						From = fileInfoExtend,
						To = fileInfoExtend2,
						CountDown = 0
					});
					main.gFormProgress.ShowDialog();
				}
				else
				{
					UniversalMethods.WorkerUniversal(WorkerForButtonFCCopyLeft_DoWork, WorkerForButtonFCCopy_ProgressChanged, WorkerForButtonFCCopy_RunWorkerCompleted, new CopyArg
					{
						From = fileInfoExtend,
						To = fileInfoExtend2,
						CountDown = 0
					});
					main.gFormProgress.ShowDialog();
				}
			}
		}

		private void Fc_WorkCompleted(bool obj)
		{
			Global.WorkerBusy = false;
			main.InvokeEx(() =>
			{
				main.gFormProgress.Close();
			});
		}

		private void Fc_ProgressChanged(ProgressInfo progressInfo)
		{
			Console.WriteLine("Progress " + progressInfo.Percent);
			main.InvokeEx(() =>
			{
				main.gFormProgress.customProgressBarTransfer.Value = progressInfo.Percent;
				main.gFormProgress.labelTranferFile.Text = progressInfo.FileName;
				main.gFormProgress.customProgressBarTransfer.CustomText = progressInfo.TransferredBytesFromTotalBytes;
			});
		}

		private void WorkerForButtonFCCopyRightFolder_DoWork(object sender, DoWorkEventArgs e)
		{
			CopyArg obj = e.Argument as CopyArg;
			FileInfoExtend fileInfoExtend = obj.From;
			FileInfoExtend to2 = obj.To;
			string fullName = fileInfoExtend.FullName;
			int length = fileInfoExtend.FullName.Length;
			string[] array = new Adb("shell \"/system/xbin/bstk/su 0 du " + fileInfoExtend.FullName + " | awk '{print $2}' \"", Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
			List<string> list = new List<string> { fileInfoExtend.Name };
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text) && text.Length > length)
				{
					list.Add(fileInfoExtend.Name + text.Substring(length).Replace("/", "\\"));
				}
			}
			int countDown = list.Count();
			while (true)
			{
				IL_00d1:
				foreach (string item in list)
				{
					if (string.IsNullOrEmpty(item))
					{
						continue;
					}
					string text2 = Path.Combine(Global.CurrentPathFCLeft.FullName, item);
					string text3 = string.Format("{0}/{1}", Global.CurrentPathFCRight.FullName, item.Replace("\\", "/")).Replace("\\\\", "/").Replace("//", "/");
					Directory.CreateDirectory(text2);
					array2 = new Adb("shell \" /system/xbin/bstk/su 0 ls -la " + text3 + "  | grep ^- | awk '{OFS=\"\"|\"\"\"\";  $1=$1} {print}' \"", Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
					foreach (string text4 in array2)
					{
						if (string.IsNullOrEmpty(text4) || !text4.Contains("|"))
						{
							continue;
						}
						string[] array3 = text4.Split('|');
						if (Global.BlueStacks3N)
						{
							for (int j = 1; j < array3.Length - 1; j++)
							{
								array3[j] = array3[j + 1];
							}
						}
						long result = 0L;
						long.TryParse(array3[3], out result);
						FileInfoExtend fileInfoExtend2 = new FileInfoExtend
						{
							Name = array3[6],
							FullName = string.Format("{0}/{1}", text3, array3[6]),
							Length = result
						};
						FileInfoExtend to = new FileInfoExtend
						{
							Name = array3[6],
							FullName = Path.Combine(text2, array3[6]),
							Length = result
						};
						if (fileInfoExtend2.Length >= GetFreeSpace(true))
						{
							MessageBox.Show("Not enough free space", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
							goto IL_00d1;
						}
						(e.Argument as CopyArg).From = fileInfoExtend2;
						(e.Argument as CopyArg).To = to;
						(e.Argument as CopyArg).CountDown = countDown;
						if (Global.Worker.CancellationPending)
						{
							break;
						}
						_subWorkerForButtonFCCopyRight_DoWork(sender, e);
					}
				}
				break;
			}
			(e.Argument as CopyArg).From = fileInfoExtend;
			(e.Argument as CopyArg).CountDown = -1;
			_subWorkerForButtonFCCopyRight_DoWork(sender, e);
		}

		private void WorkerForButtonFCCopyRight_DoWork(object sender, DoWorkEventArgs e)
		{
			_subWorkerForButtonFCCopyRight_DoWork(sender, e);
			(e.Argument as CopyArg).CountDown = -1;
			_subWorkerForButtonFCCopyRight_DoWork(sender, e);
		}

		private void _subWorkerForButtonFCCopyRight_DoWork(object sender, DoWorkEventArgs e)
		{
			if ((e.Argument as CopyArg).CountDown == -1)
			{
				e.Result = e.Argument;
				return;
			}
			Global.WorkerFCResult = string.Empty;
			e.Result = false;
			FileInfoExtend fileInfoExtend = (e.Argument as CopyArg).From;
			FileInfoExtend to = (e.Argument as CopyArg).To;
			string text = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name);
			string text2 = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name);
			string path = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp);
			try
			{
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.DELETE, e2);
			}
			try
			{
				if (File.Exists(to.FullName))
				{
					File.Delete(to.FullName);
				}
			}
			catch (Exception e3)
			{
				Logs.E(S.Action.DELETE, e3);
			}
			Directory.CreateDirectory(path);
			UniversalMethods.WorkerFC(WorkerFCForInnerCopyFileAndroid_DoWork, WorkerFCForInnerCopyFileAndroid_RunWorkerCompleted, new string[2] { fileInfoExtend.FullName, text });
			while (Global.WorkerFC.IsBusy)
			{
				long num = ProgressCopyAndroidToWindows(text2);
				Global.Worker.ReportProgress((int)((fileInfoExtend.Length > 0) ? (num * 100 / fileInfoExtend.Length) : 0), new string[2]
				{
					fileInfoExtend.Name,
					string.Format("{0:#,0}Kb/{1:#,0}Kb ", num / 1024, fileInfoExtend.Length / 1024)
				});
				if (Global.WorkerFC.CancellationPending)
				{
					new Adb("shell \" system/xbin/bstk/su 0 kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
					new Adb("shell \" system/xbin/bstk/su 0 kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
				}
				Thread.Sleep(100);
			}
			Global.QueueLog.Clear();
			string[] array = Global.WorkerFCResult.ToString().Split('\r', '\n');
			foreach (string text3 in array)
			{
				if ((text3.Contains("bytes transferred") | text3.Contains("copied")) && text3.Contains(fileInfoExtend.Length.ToString()))
				{
					Global.WorkerFCResult = text3;
					e.Result = true;
					break;
				}
			}
			if ((bool)e.Result)
			{
				try
				{
					if (File.Exists(text2))
					{
						File.Move(text2, to.FullName);
						Global.Worker.ReportProgress(100);
					}
				}
				catch (Exception e4)
				{
					e.Result = false;
					Logs.E(S.Action.MOVE, e4);
				}
			}
			else if (File.Exists(to.FullName))
			{
				Global.Worker.ReportProgress(0);
			}
			Logs.L_5(S.Action.COPY, fileInfoExtend.Name, e.Result);
			e.Result = e.Argument;
		}

		private void WorkerForButtonFCCopyLeftFolder_DoWork(object sender, DoWorkEventArgs e)
		{
			FileInfoExtend fileInfoExtend = (e.Argument as CopyArg).From;
			DirectoryInfo directoryInfo = new DirectoryInfo(fileInfoExtend.FullName);
			string text = string.Format("{0}/{1}", Global.CurrentPathFCRight.FullName, fileInfoExtend.Name).Replace("//", "/");
			CreateFolderBS(text);
			DirectoryInfo[] directories = directoryInfo.GetDirectories("*", SearchOption.AllDirectories);
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				string fullFolderName = string.Format("{0}/{1}", text, directoryInfo2.FullName.Replace(directoryInfo.FullName, "")).Replace("\\", "/").Replace("//", "/");
				CreateFolderBS(fullFolderName);
			}
			FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
			int countDown = files.Length;
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				FileInfoExtend fileInfoExtend2 = new FileInfoExtend
				{
					Name = fileInfo.Name,
					FullName = fileInfo.FullName,
					Length = fileInfo.Length
				};
				FileInfoExtend to = new FileInfoExtend
				{
					Name = fileInfo.Name,
					FullName = string.Format("{0}{1}", text, fileInfo.FullName.Replace(directoryInfo.FullName, "")).Replace("\\", "/").Replace("//", "/"),
					Owner = Global.CurrentPathFCRight.Owner,
					Group = Global.CurrentPathFCRight.Group
				};
				if (fileInfoExtend2.Length >= GetFreeSpace(false))
				{
					MessageBox.Show("Not enough free space", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
					break;
				}
				(e.Argument as CopyArg).From = fileInfoExtend2;
				(e.Argument as CopyArg).To = to;
				(e.Argument as CopyArg).CountDown = countDown;
				if (Global.Worker.CancellationPending)
				{
					break;
				}
				_subWorkerForButtonFCCopyLeft_DoWork(sender, e);
			}
			(e.Argument as CopyArg).From = fileInfoExtend;
			(e.Argument as CopyArg).CountDown = -1;
			_subWorkerForButtonFCCopyLeft_DoWork(sender, e);
		}

		private void WorkerForButtonFCCopyLeft_DoWork(object sender, DoWorkEventArgs e)
		{
			_subWorkerForButtonFCCopyLeft_DoWork(sender, e);
			(e.Argument as CopyArg).CountDown = -1;
			_subWorkerForButtonFCCopyLeft_DoWork(sender, e);
		}

		private void _subWorkerForButtonFCCopyLeft_DoWork(object sender, DoWorkEventArgs e)
		{
			if ((e.Argument as CopyArg).CountDown == -1)
			{
				e.Result = e.Argument;
				return;
			}
			Global.WorkerFCResult = string.Empty;
			e.Result = false;
			FileInfoExtend fileInfoExtend = (e.Argument as CopyArg).From;
			FileInfoExtend to = (e.Argument as CopyArg).To;
			string text = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name);
			string text2 = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name);
			string path = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp);
			try
			{
				if (Directory.Exists(path))
				{
					Directory.Delete(path, true);
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.DELETE, e2);
			}
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch (Exception e3)
			{
				Logs.E(S.Action.DELETE, e3);
			}
			Directory.CreateDirectory(path);
			if (Utils.ProcessStartWithRedirectStandardOutput("cmd", string.Format("/C MKLINK /H \"{0}\" \"{1}\"", text, fileInfoExtend.FullName)).Contains("<<===>>") && File.Exists(text))
			{
				UniversalMethods.WorkerFC(WorkerFCForInnerCopyFileAndroid_DoWork, WorkerFCForInnerCopyFileAndroid_RunWorkerCompleted, new string[2] { text2, to.FullName });
				while (Global.WorkerFC.IsBusy)
				{
					long num = ProgressCopyWindowsToAndroid(to.FullName);
					Global.Worker.ReportProgress((int)((fileInfoExtend.Length > 0) ? (num * 100 / fileInfoExtend.Length) : 0), new string[2]
					{
						fileInfoExtend.Name,
						string.Format("{0:#,0}Kb/{1:#,0}Kb ", num / 1024, fileInfoExtend.Length / 1024)
					});
					if (Global.WorkerFC.CancellationPending)
					{
						new Adb("shell \" system/xbin/bstk/su 0 kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
						new Adb("shell \" system/xbin/bstk/su 0 kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
					}
					Thread.Sleep(100);
				}
				Global.QueueLog.Clear();
				string[] array = Global.WorkerFCResult.ToString().Split('\r', '\n');
				foreach (string text3 in array)
				{
					if (text3.Contains("bytes") && text3.Contains(fileInfoExtend.Length.ToString()))
					{
						Global.WorkerFCResult = text3;
						e.Result = true;
						break;
					}
				}
				if ((bool)e.Result)
				{
					to.Chown(to.Owner, to.Group);
					to.Chmod("664");
					Global.Worker.ReportProgress(100);
				}
				else
				{
					Global.Worker.ReportProgress(0);
				}
			}
			Logs.L_5(S.Action.COPY, fileInfoExtend.Name, e.Result);
			e.Result = e.Argument;
		}

		private void WorkerForButtonFCCopy_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			main.gFormProgress.customProgressBarTransfer.Value = ((e.ProgressPercentage > 100) ? 100 : e.ProgressPercentage);
			if (e.UserState != null)
			{
				main.gFormProgress.labelTranferFile.Text = (e.UserState as string[])[0];
				main.gFormProgress.customProgressBarTransfer.CustomText = (e.UserState as string[])[1];
			}
		}

		private void WorkerForButtonFCCopy_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			string path = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp);
			try
			{
				if (Directory.Exists(path))
				{
					Directory.Delete(path, true);
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.DELETE, e2);
			}
			object result = e.Result;
			int countDown = (e.Result as CopyArg).CountDown;
			if ((e.Result as CopyArg).CountDown == -1)
			{
				main.gFormProgress.Close();
				string name = (e.Result as CopyArg).From.Name;
				DataGridView dataGridViewFCLeft = main.dataGridViewFCLeft;
				FillFCLeft(sender, e);
				int num = FCRowIndex(dataGridViewFCLeft, name);
				if (num != -1)
				{
					dataGridViewFCLeft.CurrentCell = dataGridViewFCLeft.Rows[num].Cells[ColIndex(dataGridViewFCLeft, FileCommander.HeaderEnums.Name)];
				}
				dataGridViewFCLeft = main.dataGridViewFCRight;
				FillFCRight(sender, e);
				num = FCRowIndex(dataGridViewFCLeft, name);
				if (num != -1)
				{
					dataGridViewFCLeft.CurrentCell = dataGridViewFCLeft.Rows[num].Cells[ColIndex(dataGridViewFCLeft, FileCommander.HeaderEnums.Name)];
				}
			}
		}

		private void WorkerFCForInnerCopyFileAndroid_DoWork(object sender, DoWorkEventArgs e)
		{
			string text = (e.Argument as string[])[0];
			string text2 = (e.Argument as string[])[1];
			e.Result = new Adb("shell \"/system/xbin/bstk/su 0 dd bs=" + Global.DDBlockSize + " if=" + text + " of=" + text2 + "\"", Adb.Redirect.RedirectStandardOutput).Run();
		}

		private void WorkerFCForInnerCopyFileAndroid_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			Global.WorkerFCResult = e.Result;
		}

		private long ProgressCopyWindowsToAndroid(string FileName)
		{
			long result = 0L;
			try
			{
				string text = new Adb("shell \"/system/xbin/bstk/su 0 stat -t " + FileName + " | awk '{print $2}' \"", Adb.Redirect.RedirectStandardOutput).Run();
				if (!text.Contains("No such file or directory"))
				{
					result = Convert.ToInt64(text);
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.READ, e);
			}
			return result;
		}

		private long ProgressCopyAndroidToWindows(string FileName)
		{
			long result = 0L;
			try
			{
				if (File.Exists(FileName))
				{
					result = new FileInfo(FileName).Length;
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.READ, e);
			}
			return result;
		}

		internal void TabPageFileCommander_Enter(object sender, EventArgs e)
		{
			FillFCLeft(sender, e);
			if (Global.IsAdbConnected)
			{
				FillFCRight(sender, e);
			}
		}

		private void DataGridViewFC_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			DataGridView dataGridView = sender as DataGridView;
			if (dataGridView.CurrentRow == null)
			{
				return;
			}
			if (dataGridView.Tag.ToString() == "Left")
			{
				if ((dataGridView.CurrentRow.Cells[0].Value as FileInfoExtend).Type == FileInfoExtend.TypeEnums.Folder)
				{
					Global.CurrentPathFCLeft = FileCommander.GetParentInfoWin((dataGridView.CurrentRow.Cells[0].Value as FileInfoExtend).FullName);
					FillFCLeft(sender, e);
				}
				else
				{
					new Cmd((dataGridView.CurrentRow.Cells[0].Value as FileInfoExtend).FullName).Run();
				}
			}
			else if ((dataGridView.CurrentRow.Cells[0].Value as FileInfoExtend).Type == FileInfoExtend.TypeEnums.Folder)
			{
				Global.CurrentPathFCRight = FileCommander.GetParentInfo((dataGridView.CurrentRow.Cells[0].Value as FileInfoExtend).FullName);
				FillFCRight(sender, e);
			}
		}

		internal void FCUpRight(object sender, EventArgs e)
		{
			if (Global.CurrentPathFCRight.FullName != "/")
			{
				string name = new DirectoryInfo(Global.CurrentPathFCRight.FullName).Name;
				int num = Global.CurrentPathFCRight.FullName.LastIndexOf("/");
				string folder = "/";
				if (num != 0)
				{
					folder = Global.CurrentPathFCRight.FullName.Substring(0, Global.CurrentPathFCRight.FullName.LastIndexOf("/", num));
				}
				Global.CurrentPathFCRight = FileCommander.GetParentInfo(folder);
				FillFCRight(sender, e);
				int num2 = FCRowIndex(main.dataGridViewFCRight, name);
				if (num2 != -1)
				{
					main.dataGridViewFCRight.CurrentCell = main.dataGridViewFCRight.Rows[num2].Cells[ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.Name)];
				}
			}
		}

		internal void FCUpLeft(object sender, EventArgs e)
		{
			string name = new DirectoryInfo(Global.CurrentPathFCLeft.FullName).Name;
			DirectoryInfo parent = Directory.GetParent(Global.CurrentPathFCLeft.FullName);
			if (parent != null)
			{
				Global.CurrentPathFCLeft.FullName = parent.ToString();
				FillFCLeft(sender, e);
				int num = FCRowIndex(main.dataGridViewFCLeft, name);
				if (num != -1)
				{
					main.dataGridViewFCLeft.CurrentCell = main.dataGridViewFCLeft.Rows[num].Cells[ColIndex(main.dataGridViewFCLeft, FileCommander.HeaderEnums.Name)];
				}
			}
		}

		internal void FillFCRight(object sender, EventArgs e)
		{
			DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
			DataGridViewColumn dataGridViewColumn = null;
			SortOrder sortOrder = SortOrder.None;
			new DataGridView();
			if (dataGridViewFCRight != null && dataGridViewFCRight.SortedColumn != null && dataGridViewFCRight.SortOrder != SortOrder.None)
			{
				dataGridViewColumn = dataGridViewFCRight.SortedColumn;
				sortOrder = dataGridViewFCRight.SortOrder;
			}
			if (Info.IsRootUnlocked == RootState.Unlocked && !Global.IsRWMount)
			{
				Global.IsRWMount = string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 mount -o remount,rw / & /system/xbin/bstk/su 0 mount -o remount,rw /system \"", Adb.Redirect.RedirectStandardOutput).Run());
				Logs.L_3(S.Action.REMOUNT, Global.IsRWMount);
			}
			main.labelFCRight.Text = Global.CurrentPathFCRight.FullName;
			main.labelFCFreeSpaceRight.Text = string.Format("{0}:{1:#,0}", Lng.FREE_SPACE, GetFreeSpace(false));
			Global.DtDirectoryAndFileRight = FileCommander.GetDataTableDirectoryAndFileAndroid(Global.CurrentPathFCRight.FullName);
			main.dataGridViewFCRight.DataSource = Global.DtDirectoryAndFileRight;
			if (dataGridViewColumn != null && sortOrder != SortOrder.None)
			{
				dataGridViewFCRight.Sort(dataGridViewColumn, (sortOrder == SortOrder.Descending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
			}
		}

		internal void FillFCLeft(object sender, EventArgs e)
		{
			DataGridView dataGridViewFCLeft = main.dataGridViewFCLeft;
			DataGridViewColumn dataGridViewColumn = null;
			SortOrder sortOrder = SortOrder.None;
			new DataGridView();
			if (dataGridViewFCLeft != null && dataGridViewFCLeft.SortedColumn != null && dataGridViewFCLeft.SortOrder != SortOrder.None)
			{
				dataGridViewColumn = dataGridViewFCLeft.SortedColumn;
				sortOrder = dataGridViewFCLeft.SortOrder;
			}
			main.labelFCLeft.Text = Global.CurrentPathFCLeft.FullName;
			main.labelFCFreeSpaceLeft.Text = string.Format("{0}:{1:#,0}", Lng.FREE_SPACE, GetFreeSpace(true));
			Global.DtDirectoryAndFileLeft = FileCommander.GetDataTableDirectoryAndFileWin(Global.CurrentPathFCLeft.FullName);
			main.dataGridViewFCLeft.DataSource = Global.DtDirectoryAndFileLeft;
			if (dataGridViewColumn != null && sortOrder != SortOrder.None)
			{
				dataGridViewFCLeft.Sort(dataGridViewColumn, (sortOrder == SortOrder.Descending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
			}
		}

		internal static long GetTotalSpace(bool LeftRight, string path = null)
		{
			long result = 0L;
			try
			{
				if (LeftRight)
				{
					path = ((path == null) ? Path.GetPathRoot(Global.CurrentPathFCLeft.FullName) : path);
					result = new DriveInfo(path).TotalSize;
				}
				else
				{
					path = ((path == null) ? Global.CurrentPathFCRight.FullName : path);
					string[] array = new Adb("shell \"/system/xbin/bstk/su 0 df " + path + " | awk '{print $2'} \"", Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
					if (Global.BlueStacks3N)
					{
						if (array.Length >= 3)
						{
							result = ConvertKMGToBytes(array[2]);
						}
					}
					else if (array.Length >= 4)
					{
						result = ConvertKMGToBytes(array[3]);
					}
				}
			}
			catch
			{
			}
			return result;
		}

		internal static long GetFreeSpace(bool LeftRight, string path = null)
		{
			long num = 0L;
			try
			{
				if (LeftRight)
				{
					path = ((path == null) ? Path.GetPathRoot(Global.CurrentPathFCLeft.FullName) : path);
					num = new DriveInfo(path).AvailableFreeSpace;
				}
				else
				{
					path = ((path == null) ? Global.CurrentPathFCRight.FullName : path);
					string[] array = new Adb("shell \"/system/xbin/bstk/su 0 df " + path + " | awk '{print $4'} \"", Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
					if (Global.BlueStacks3N)
					{
						if (array.Length >= 3)
						{
							num = ConvertKMGToBytes(array[2]);
						}
					}
					else if (array.Length >= 4)
					{
						num = ConvertKMGToBytes(array[3]);
					}
					Logs.L_1("Free space", string.Format("{0}MB", num / 1024 / 1024));
				}
			}
			catch
			{
			}
			return num;
		}

		private void DataGridSettings(DataGridView dgv, bool IsWindows)
		{
			dgv.AutoGenerateColumns = false;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = FileCommander.HeaderEnums.SummaryInfo.ToString(),
				DataPropertyName = FileCommander.HeaderEnums.SummaryInfo.ToString(),
				FillWeight = 25f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = false
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = FileCommander.HeaderEnums.Name.ToString(),
				DataPropertyName = FileCommander.HeaderEnums.Name.ToString(),
				FillWeight = 70f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				}
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = FileCommander.HeaderEnums.SLength.ToString(),
				HeaderText = "Size",
				DataPropertyName = FileCommander.HeaderEnums.SLength.ToString(),
				FillWeight = 30f,
				SortMode = DataGridViewColumnSortMode.Programmatic,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleRight
				}
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = FileCommander.HeaderEnums.Length.ToString(),
				HeaderText = "Size",
				DataPropertyName = FileCommander.HeaderEnums.Length.ToString(),
				FillWeight = 30f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleRight
				},
				Visible = false
			});
			if (!IsWindows)
			{
				dgv.Columns.Add(new DataGridViewTextBoxColumn
				{
					Name = FileCommander.HeaderEnums.Attr.ToString(),
					DataPropertyName = FileCommander.HeaderEnums.Attr.ToString(),
					FillWeight = 30f,
					DefaultCellStyle = new DataGridViewCellStyle
					{
						Alignment = DataGridViewContentAlignment.MiddleCenter
					}
				});
				dgv.Columns.Add(new DataGridViewTextBoxColumn
				{
					Name = FileCommander.HeaderEnums.Owner.ToString(),
					DataPropertyName = FileCommander.HeaderEnums.Owner.ToString(),
					FillWeight = 30f,
					DefaultCellStyle = new DataGridViewCellStyle
					{
						Alignment = DataGridViewContentAlignment.MiddleCenter
					}
				});
				dgv.Columns.Add(new DataGridViewTextBoxColumn
				{
					Name = FileCommander.HeaderEnums.Group.ToString(),
					DataPropertyName = FileCommander.HeaderEnums.Group.ToString(),
					FillWeight = 30f,
					DefaultCellStyle = new DataGridViewCellStyle
					{
						Alignment = DataGridViewContentAlignment.MiddleCenter
					}
				});
			}
			dgv.AllowUserToAddRows = false;
			dgv.AllowUserToDeleteRows = false;
			dgv.RowHeadersVisible = false;
			dgv.MultiSelect = false;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;
		}

		private void Dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			DataGridView dataGridView = sender as DataGridView;
			if (dataGridView.Columns[e.ColumnIndex].DataPropertyName == FileCommander.HeaderEnums.SLength.ToString())
			{
				dataGridView.Sort(dataGridView.Columns[FileCommander.HeaderEnums.Length.ToString()], (dataGridView.SortOrder != SortOrder.Descending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
			}
		}

		private static long ConvertKMGToBytes(string Value)
		{
			long result = 0L;
			try
			{
				if (Value.Length > 1)
				{
					string text = Value.Substring(Value.Length - 1);
					string text2 = Value;
					if (!Global.BlueStacks3N)
					{
						text2 = Value.Replace(text, "");
					}
					double result2;
					if (!double.TryParse(text2, out result2))
					{
						double.TryParse(text2.Replace(".", ","), out result2);
					}
					switch (text)
					{
					case "K":
						result = (long)(result2 * 1024.0);
						break;
					case "M":
						result = (long)(result2 * 1024.0 * 1024.0);
						break;
					case "G":
						result = (long)(result2 * 1024.0 * 1024.0 * 1024.0);
						break;
					default:
						result = (long)result2 * 1024;
						break;
					}
				}
			}
			catch
			{
			}
			return result;
		}

		private int FCRowIndex(DataGridView dgv, string searchValue)
		{
			int result = -1;
			foreach (DataGridViewRow item in (IEnumerable)dgv.Rows)
			{
				if (item.Cells[ColIndex(dgv, FileCommander.HeaderEnums.Name)].Value.ToString().Equals(searchValue))
				{
					result = item.Index;
					break;
				}
			}
			return result;
		}

		private void RestoreIndex(DataGridView Dgv, int OldIndex)
		{
			if (Dgv.RowCount > 0)
			{
				Dgv.CurrentCell = ((Dgv.RowCount > OldIndex) ? Dgv.Rows[OldIndex].Cells[ColIndex(Dgv, FileCommander.HeaderEnums.Name)] : Dgv.Rows[Dgv.RowCount - 1].Cells[ColIndex(Dgv, FileCommander.HeaderEnums.Name)]);
			}
		}

		internal static int ColIndex(DataGridView Dgv, FileCommander.HeaderEnums Name)
		{
			return Dgv.Columns[Name.ToString()].Index;
		}
	}
}
