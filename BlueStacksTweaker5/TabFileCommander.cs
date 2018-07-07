using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using bs;
using bs2;
using BS2;

namespace BlueStacksTweaker5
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
			main.dataGridViewFCLeft.Click += DataGridViewFC_Click;
			main.dataGridViewFCRight.Click += DataGridViewFC_Click;
		}

		private void DataGridSettings(DataGridView dgv, bool IsWindows)
		{
			dgv.AutoGenerateColumns = false;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Name",
				DataPropertyName = "Name",
				FillWeight = 70f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				}
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "SLength",
				HeaderText = "Size",
				DataPropertyName = "SLength",
				FillWeight = 30f,
				SortMode = DataGridViewColumnSortMode.Programmatic,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleRight
				}
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Length",
				HeaderText = "Size",
				DataPropertyName = "Length",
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
					Name = "Attr",
					DataPropertyName = "Attr",
					FillWeight = 30f,
					DefaultCellStyle = new DataGridViewCellStyle
					{
						Alignment = DataGridViewContentAlignment.MiddleCenter
					}
				});
				dgv.Columns.Add(new DataGridViewTextBoxColumn
				{
					Name = "Owner",
					DataPropertyName = "Owner",
					FillWeight = 30f,
					DefaultCellStyle = new DataGridViewCellStyle
					{
						Alignment = DataGridViewContentAlignment.MiddleCenter
					}
				});
				dgv.Columns.Add(new DataGridViewTextBoxColumn
				{
					Name = "Group",
					DataPropertyName = "Group",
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
			dgv.MultiSelect = true;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;
		}

		internal void TabPageFileCommander_Enter(object sender, EventArgs e)
		{
			FillFCLeft(sender, e);
			if (Global.IsAdbConnected)
			{
				FillFCRight(sender, e);
			}
		}

		private void DataGridViewFC_Click(object sender, EventArgs e)
		{
			int rowCount = (sender as DataGridView).RowCount;
			int num = 0;
		}

		private void DataGridViewFC_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			DataGridView dataGridView = sender as DataGridView;
			if (dataGridView.CurrentRow == null)
			{
				return;
			}
			FileInfoExtend fileInfoExtend = dataGridView.CurrentRow.DataBoundItem as FileInfoExtend;
			if (fileInfoExtend.LeftRigth == FileInfoExtend.LeftRightEnums.Windows)
			{
				if (fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder)
				{
					Global.CurrentPathFCLeft = fileInfoExtend;
					FillFCLeft(sender, e);
				}
				else
				{
					new Cmd(fileInfoExtend.FullName).Run();
				}
			}
			else if (fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder)
			{
				Global.CurrentPathFCRight = fileInfoExtend;
				FillFCRight(sender, e);
			}
		}

		private void Dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			DataGridView dataGridView = sender as DataGridView;
			if (dataGridView.Columns[e.ColumnIndex].DataPropertyName == "SLength")
			{
				dataGridView.Sort(dataGridView.Columns["Length"], (dataGridView.SortOrder != SortOrder.Descending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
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
				form.buttonDialogYesAll.Visible = false;
				break;
			case FormMode.Rename:
				form.Text = "Rename";
				form.Size = new Size(400, 130);
				form.textBoxFolderFileName.Enabled = true;
				form.buttonDialogYesAll.Visible = false;
				break;
			case FormMode.Delete:
				form.Text = "Delete";
				form.Size = new Size(400, 160);
				form.panelAccept.Visible = true;
				form.buttonDialogYesAll.Visible = true;
				break;
			case FormMode.Chown:
				form.Text = "Change Owner";
				form.Size = new Size(400, 220);
				form.panelOwner.Visible = true;
				form.buttonDialogYesAll.Visible = false;
				break;
			case FormMode.Chmod:
				form.Text = "Change Permissions";
				form.Size = new Size(400, 300);
				form.panelPermissions.Visible = true;
				form.buttonDialogYesAll.Visible = false;
				break;
			}
			Button buttonDialogYesAll = form.buttonDialogYesAll;
			Button buttonDialogOk = form.buttonDialogOk;
			buttonDialogYesAll.Top = buttonDialogOk.Top = form.buttonDialogCancel.Top = form.Size.Height - 70;
		}

		internal void FCChmod()
		{
			FileInfoExtend fileInfoExtend = main.dataGridViewFCRight.CurrentRow.DataBoundItem as FileInfoExtend;
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
			FileCommander fileCommander = new FileCommander();
			byte[] array = fileCommander.ConvertStringModeToCharArray(fileInfoExtend.Attr);
			string text = fileCommander.ConvertByteToOctal(array);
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
				string text2 = main.gFormFolderFileDialog.labelOctalMode.Text;
				bool recursive = main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderPerm.Checked;
				bool dontSetExecute = main.gFormFolderFileDialog.checkBoxDontSetExecuteChild.Checked;
				new FcFileEx(fileInfoExtend).Chmod(text2, recursive, dontSetExecute);
				FillFCRight(new object(), new EventArgs());
				RestoreIndex(dataGridViewFCRight, rowIndex);
			}
		}

		internal void FCChown(string Owner = null, string Group = null)
		{
			FileInfoExtend fileInfoExtend = main.dataGridViewFCRight.CurrentRow.DataBoundItem as FileInfoExtend;
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
			FcPanel fcPanel = new FcPanel();
			List<Owner> listOwners = fcPanel.GetListOwners();
			List<Owner> listOwners2 = fcPanel.GetListOwners();
			main.gFormFolderFileDialog.comboBoxOwners.DataSource = listOwners;
			main.gFormFolderFileDialog.comboBoxOwners.DisplayMember = "FullInfo";
			main.gFormFolderFileDialog.comboBoxOwners.ValueMember = "";
			main.gFormFolderFileDialog.comboBoxGroups.DataSource = listOwners2;
			main.gFormFolderFileDialog.comboBoxGroups.DisplayMember = "FullInfo";
			main.gFormFolderFileDialog.comboBoxGroups.ValueMember = "";
			FormSettings(main.gFormFolderFileDialog, FormMode.Chown);
			main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderOwner.Visible = fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder;
			int num = listOwners2.FindIndex(new Owner(fileInfoExtend.Group).IndexOf);
			int num2 = listOwners.FindIndex(new Owner(fileInfoExtend.Owner).IndexOf);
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
				string owner = (main.gFormFolderFileDialog.comboBoxOwners.SelectedValue as Owner).UID.ToString();
				string text = (main.gFormFolderFileDialog.comboBoxGroups.SelectedValue as Owner).UID.ToString();
				bool recursive = main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderOwner.Checked;
				new FcFileEx(fileInfoExtend).Chown(owner, text, recursive);
				FillFCRight(new object(), new EventArgs());
				RestoreIndex(dataGridViewFCRight, rowIndex);
			}
		}

		internal void FCGoToFolder(string FullFolderName)
		{
			new FileCommander().CreateFolderBS(FullFolderName);
			Global.CurrentPathFCRight = new FcPanel().GetParentInfoAndroid(FullFolderName);
			FillFCRight(new object(), new EventArgs());
		}

		internal void FCRename()
		{
			FileInfoExtend fileInfoExtend = main.dataGridViewFCRight.CurrentRow.DataBoundItem as FileInfoExtend;
			FormSettings(main.gFormFolderFileDialog, FormMode.Rename);
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
			main.gFormFolderFileDialog.ShowDialog();
			if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(main.gFormFolderFileDialog.textBoxFolderFileName.Text))
			{
				DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
				int rowIndex = dataGridViewFCRight.CurrentCell.RowIndex;
				string newFullName = ((Global.CurrentPathFCRight.FullName == "/") ? string.Format("{0}{1}", Global.CurrentPathFCRight.FullName, main.gFormFolderFileDialog.textBoxFolderFileName.Text) : string.Format("{0}/{1}", Global.CurrentPathFCRight.FullName, main.gFormFolderFileDialog.textBoxFolderFileName.Text));
				new FcFileEx(fileInfoExtend).RenameTo(newFullName);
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
					FCCreateFolderRight(main.gFormFolderFileDialog.textBoxFolderFileName.Text);
				}
			}
		}

		private void FCCreateFolderLeft(string FolderName)
		{
			DataGridView dataGridViewFCLeft = main.dataGridViewFCLeft;
			string fullFolderName = Path.Combine(Global.CurrentPathFCLeft.FullName, FolderName);
			new FileCommander().CreateFolderWin(fullFolderName);
			FillFCLeft(new object(), new EventArgs());
			int num = FCRowIndex(dataGridViewFCLeft, FolderName);
			if (num != -1)
			{
				dataGridViewFCLeft.CurrentCell = dataGridViewFCLeft.Rows[num].Cells["Name"];
			}
		}

		private void FCCreateFolderRight(string FolderName)
		{
			DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
			string fullFolderName = string.Format((Global.CurrentPathFCRight.FullName == "/") ? "{0}{1}" : "{0}/{1}", Global.CurrentPathFCRight.FullName, FolderName);
			new FileCommander().CreateFolderBS(fullFolderName);
			FillFCRight(new object(), new EventArgs());
			int num = FCRowIndex(dataGridViewFCRight, FolderName);
			if (num != -1)
			{
				dataGridViewFCRight.CurrentCell = dataGridViewFCRight.Rows[num].Cells["Name"];
			}
		}

		internal void FCDelete(bool LeftRight)
		{
			DataGridView dataGridView = (LeftRight ? main.dataGridViewFCLeft : main.dataGridViewFCRight);
			int rowIndex = dataGridView.CurrentCell.RowIndex;
			FormSettings(main.gFormFolderFileDialog, FormMode.Delete);
			bool flag = false;
			foreach (DataGridViewRow selectedRow in dataGridView.SelectedRows)
			{
				FileInfoExtend fileInfoExtend = selectedRow.DataBoundItem as FileInfoExtend;
				if (flag)
				{
					new FcFileEx(fileInfoExtend).Delete();
					continue;
				}
				main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoExtend.Name;
				main.gFormFolderFileDialog.labelDialogAccept.Text = ((fileInfoExtend.Type == FileInfoExtend.TypeEnums.Folder) ? Lng.ACCEPT_DELETE_FOLDER : Lng.ACCEPT_DELETE_FILE);
				main.gFormFolderFileDialog.ShowDialog();
				if (main.gFormFolderFileDialog.DialogResult == DialogResult.Yes || main.gFormFolderFileDialog.DialogResult == DialogResult.OK)
				{
					new FcFileEx(fileInfoExtend).Delete();
					if (main.gFormFolderFileDialog.DialogResult == DialogResult.Yes)
					{
						flag = true;
					}
					continue;
				}
				break;
			}
			if (LeftRight)
			{
				FillFCLeft(new object(), new EventArgs());
			}
			else
			{
				FillFCRight(new object(), new EventArgs());
			}
			RestoreIndex(dataGridView, rowIndex);
		}

		internal async void FCCopyRight()
		{
			main.gFormProgress = new FormProgress();
			if (main.dataGridViewFCRight.CurrentRow == null)
			{
				return;
			}
			Global.tokenSource = new CancellationTokenSource();
			CancellationToken token = Global.tokenSource.Token;
			Task<ReturnCode> task = null;
			string selectionFileName = "";
			foreach (DataGridViewRow selectedRow in main.dataGridViewFCRight.SelectedRows)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				FileInfoExtend SumFileInfoInAndroid_From = selectedRow.DataBoundItem as FileInfoExtend;
				selectionFileName = SumFileInfoInAndroid_From.Name;
				FileInfoExtend SumFileInfoInWindows_To = (FileInfoExtend)Global.CurrentPathFCLeft.Clone();
				SumFileInfoInWindows_To.Name = SumFileInfoInAndroid_From.Name;
				SumFileInfoInWindows_To.FullName = Path.Combine(SumFileInfoInWindows_To.FullName, SumFileInfoInAndroid_From.Name);
				FcCopyEx fcCopy = new FcCopyEx();
				fcCopy.CopyFile_ProgressChanged += CopyFile_ProgressChanged;
				try
				{
					if (SumFileInfoInAndroid_From.Type == FileInfoExtend.TypeEnums.Folder)
					{
						SumFileInfoInWindows_To.Type = FileInfoExtend.TypeEnums.Folder;
						task = Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyDirectoryAndroidToWindows(SumFileInfoInAndroid_From, SumFileInfoInWindows_To, token), token);
					}
					else
					{
						SumFileInfoInWindows_To.Type = FileInfoExtend.TypeEnums.File;
						task = Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyFileAndroidToWindows(SumFileInfoInAndroid_From, SumFileInfoInWindows_To, token), token);
					}
					new Task(() =>
					{
						main.InvokeEx(() =>
						{
							if (!main.gFormProgress.Visible)
							{
								main.gFormProgress.ShowDialog(main);
							}
						});
					}).Start();
					await task;
				}
				catch (Exception e)
				{
					Logs.E(S.Action.Copy, e);
				}
			}
			if (task == null)
			{
				return;
			}
			await task.ContinueWith(r =>
			{
				main.InvokeEx(() =>
				{
					main.gFormProgress.Close();
					DataGridView dataGridViewFCLeft = main.dataGridViewFCLeft;
					FillFCLeft(new object(), new EventArgs());
					int num = FCRowIndex(dataGridViewFCLeft, selectionFileName);
					if (num != -1)
					{
						dataGridViewFCLeft.CurrentCell = dataGridViewFCLeft.Rows[num].Cells["Name"];
					}
				});
			});
		}

		internal async void FCCopyLeft(List<FileInfoExtend> listFileinfo)
		{
			main.gFormProgress = new FormProgress();
			if (listFileinfo == null || listFileinfo.Count == 0)
			{
				return;
			}
			Global.tokenSource = new CancellationTokenSource();
			CancellationToken token = Global.tokenSource.Token;
			Task<ReturnCode> task = null;
			string selectionFileName = "";
			foreach (FileInfoExtend item in listFileinfo)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				FileInfoExtend SumFileInfoInWindows_From = item;
				selectionFileName = SumFileInfoInWindows_From.Name;
				FileInfoExtend SumFileInfoInAndroid_To = (FileInfoExtend)Global.CurrentPathFCRight.Clone();
				SumFileInfoInAndroid_To.Name = SumFileInfoInWindows_From.Name;
				SumFileInfoInAndroid_To.FullName = string.Format("{0}/{1}", (Global.CurrentPathFCRight.FullName == "/") ? string.Empty : Global.CurrentPathFCRight.FullName, SumFileInfoInWindows_From.Name);
				SumFileInfoInAndroid_To.Owner = Global.CurrentPathFCRight.Owner;
				SumFileInfoInAndroid_To.Group = Global.CurrentPathFCRight.Group;
				SumFileInfoInAndroid_To.LeftRigth = FileInfoExtend.LeftRightEnums.Android;
				FcCopyEx fcCopy = new FcCopyEx();
				fcCopy.CopyFile_ProgressChanged += CopyFile_ProgressChanged;
				try
				{
					if (SumFileInfoInWindows_From.Type == FileInfoExtend.TypeEnums.Folder)
					{
						SumFileInfoInAndroid_To.Type = FileInfoExtend.TypeEnums.Folder;
						task = Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyDirectoryWindowsToAndroid(SumFileInfoInWindows_From, SumFileInfoInAndroid_To, token), token);
					}
					else
					{
						SumFileInfoInAndroid_To.Type = FileInfoExtend.TypeEnums.File;
						task = Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyFileWindowsToAndroid(SumFileInfoInWindows_From, SumFileInfoInAndroid_To, token), token);
					}
					new Task(() =>
					{
						main.InvokeEx(() =>
						{
							if (!main.gFormProgress.Visible)
							{
								main.gFormProgress.ShowDialog(main);
							}
						});
					}).Start();
					await task;
				}
				catch (Exception e)
				{
					Logs.E(S.Action.Copy, e);
				}
			}
			if (task == null)
			{
				return;
			}
			await task.ContinueWith(r =>
			{
				main.InvokeEx(() =>
				{
					main.gFormProgress.Close();
					DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
					FillFCRight(new object(), new EventArgs());
					int num = FCRowIndex(dataGridViewFCRight, selectionFileName);
					if (num != -1)
					{
						dataGridViewFCRight.CurrentCell = dataGridViewFCRight.Rows[num].Cells["Name"];
					}
				});
			});
		}

		private void CopyFile_ProgressChanged(object sender, ProgressInfoEventArgs progressInfo)
		{
			main.InvokeEx(() =>
			{
				main.gFormProgress.customProgressBarTransfer.Value = progressInfo.Percent;
				main.gFormProgress.labelTranferFile.Text = progressInfo.FileName;
				main.gFormProgress.customProgressBarTransfer.CustomText = progressInfo.TransferredBytesFromTotalBytes;
			});
		}

		private void CopyFile_WorkCompleted(object sender, ReturnCodeEventArgs e)
		{
			main.InvokeEx(() =>
			{
				main.gFormProgress.Close();
			});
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
				Global.CurrentPathFCRight = new FcPanel().GetParentInfoAndroid(folder);
				FillFCRight(sender, e);
				int num2 = FCRowIndex(main.dataGridViewFCRight, name);
				if (num2 != -1)
				{
					main.dataGridViewFCRight.CurrentCell = main.dataGridViewFCRight.Rows[num2].Cells["Name"];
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
					main.dataGridViewFCLeft.CurrentCell = main.dataGridViewFCLeft.Rows[num].Cells["Name"];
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
			FileCommander fileCommander = new FileCommander();
			main.labelFCFreeSpaceRight.Text = string.Format("{0}:{1:#,0}", Lng.FREE_SPACE, fileCommander.GetFreeSpace(false, Global.CurrentPathFCRight.FullName));
			List<FileInfoExtend> listDirectoryAndFileAndroid = new FcPanel().GetListDirectoryAndFileAndroid(Global.CurrentPathFCRight.FullName);
			main.dataGridViewFCRight.DataSource = new BindingListEx<FileInfoExtend>(listDirectoryAndFileAndroid);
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
			FileCommander fileCommander = new FileCommander();
			main.labelFCLeft.Text = Global.CurrentPathFCLeft.FullName;
			main.labelFCFreeSpaceLeft.Text = string.Format("{0}:{1:#,0}", Lng.FREE_SPACE, fileCommander.GetFreeSpace(true, Global.CurrentPathFCLeft.FullName));
			List<FileInfoExtend> listDirectoryAndFileWin = new FcPanel().GetListDirectoryAndFileWin(Global.CurrentPathFCLeft.FullName);
			main.dataGridViewFCLeft.DataSource = new BindingListEx<FileInfoExtend>(listDirectoryAndFileWin);
			if (dataGridViewColumn != null && sortOrder != SortOrder.None)
			{
				dataGridViewFCLeft.Sort(dataGridViewColumn, (sortOrder == SortOrder.Descending) ? ListSortDirection.Descending : ListSortDirection.Ascending);
			}
		}

		private int FCRowIndex(DataGridView dgv, string searchValue)
		{
			int result = -1;
			foreach (DataGridViewRow item in (IEnumerable)dgv.Rows)
			{
				if (item.Cells["Name"].Value.ToString().Equals(searchValue))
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
				Dgv.CurrentCell = ((Dgv.RowCount > OldIndex) ? Dgv.Rows[OldIndex].Cells["Name"] : Dgv.Rows[Dgv.RowCount - 1].Cells["Name"]);
			}
		}
	}
}
