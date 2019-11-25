using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BlueStacksTweaker5.Properties;
using bs;
using bs2;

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

		private static readonly Lazy<TabFileCommander> _lazy = new Lazy<TabFileCommander>(() => new TabFileCommander());

		public FileInfoEx_Windows CurrentPathFCLeft { get; set; }

		public FileInfoEx_Android CurrentPathFCRight { get; set; }

		public static TabFileCommander Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabFileCommander()
		{
			main = MainForm.MainFormThis;
			DataGridSettings(main.dataGridViewFCLeft, true);
			DataGridSettings(main.dataGridViewFCRight, false);
			string text = Path.GetPathRoot(P.DIR.BS.SharedFolder);
			string text2 = BSTweakerReg.ReadLastDirectoryLeft();
			if (!string.IsNullOrEmpty(text2) && Directory.Exists(text2) && Path.GetPathRoot(text2) == text)
			{
				text = text2;
			}
			string text3 = BSTweakerReg.ReadLastDirectoryRight();
			string fullPath = ((string.IsNullOrEmpty(text3) | !text3.Contains("/")) ? "/" : text3);
			CurrentPathFCLeft = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.Folder, text);
			CurrentPathFCRight = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.Folder, fullPath)
			{
				Parent = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.Folder, fullPath),
				Length = -1L
			};
			main.labelFCLeft.TextChanged += LabelFCLeft_TextChanged;
			main.labelFCRight.TextChanged += LabelFCRight_TextChanged;
			FillFavouriteDirectoriesLeft();
			FillFavouriteDirectoriesRight();
			main.labelFCLeft.Text = CurrentPathFCLeft.FullName;
			main.labelFCRight.Text = CurrentPathFCRight.FullName;
			main.dataGridViewFCLeft.CellDoubleClick += DataGridViewFC_CellDoubleClick;
			main.dataGridViewFCRight.CellDoubleClick += DataGridViewFC_CellDoubleClick;
			main.dataGridViewFCLeft.Click += DataGridViewFC_Click;
			main.dataGridViewFCRight.Click += DataGridViewFC_Click;
			main.pictureBoxFavouriteLeft.Click += PictureBoxFavouriteLeft_Click;
			main.pictureBoxFavouriteRight.Click += PictureBoxFavouriteRight_Click;
		}

		internal async Task TabPageFileCommander_Enter(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
				{
					FillFCLeft(sender, e);
					if (Global.Instance.IsAdbConnected)
					{
						FillFCRight(sender, e);
					}
				});
			});
			main.LoadReady(GetType().Name, e);
		}

		internal void ButtonShell_Click(object sender, EventArgs e)
		{
			FileCommander.Instance.Shell();
		}

		private void PictureBoxFavouriteRight_Click(object sender, EventArgs e)
		{
			if (Global.Instance.listFavouriteFoldersRight.IndexOf(CurrentPathFCRight.FullName) == -1)
			{
				Global.Instance.listFavouriteFoldersRight.Add(CurrentPathFCRight.FullName);
			}
			else
			{
				Global.Instance.listFavouriteFoldersRight.Remove(CurrentPathFCRight.FullName);
			}
			Global.Instance.listFavouriteFoldersRight.Sort();
			BSTweakerReg.WriteFavouritesDirectoryRight(Global.Instance.listFavouriteFoldersRight);
			FillFavouriteDirectoriesRight();
			LabelFCRight_TextChanged(sender, e);
		}

		private void PictureBoxFavouriteLeft_Click(object sender, EventArgs e)
		{
			if (Global.Instance.listFavouriteFoldersLeft.IndexOf(CurrentPathFCLeft.FullName) == -1)
			{
				Global.Instance.listFavouriteFoldersLeft.Add(CurrentPathFCLeft.FullName);
			}
			else
			{
				Global.Instance.listFavouriteFoldersLeft.Remove(CurrentPathFCLeft.FullName);
			}
			Global.Instance.listFavouriteFoldersLeft.Sort();
			BSTweakerReg.WriteFavouritesDirectoryLeft(Global.Instance.listFavouriteFoldersLeft);
			FillFavouriteDirectoriesLeft();
			LabelFCLeft_TextChanged(sender, e);
		}

		private void FillFavouriteDirectoriesRight()
		{
			Global.Instance.listFavouriteFoldersRight = BSTweakerReg.ReadFavouriteDirectoriesRight();
			if (Global.Instance.listFavouriteFoldersRight.Count == 0)
			{
				Global.Instance.listFavouriteFoldersRight.Add("/");
				Global.Instance.listFavouriteFoldersRight.Add("/data/app");
				Global.Instance.listFavouriteFoldersRight.Add("/data/data");
				Global.Instance.listFavouriteFoldersRight.Add("/storage/sdcard/Android/data");
				Global.Instance.listFavouriteFoldersRight.Add("/storage/sdcard/Android/obb");
			}
			List<ToolStripMenuItem> list = new List<ToolStripMenuItem>();
			foreach (string item in Global.Instance.listFavouriteFoldersRight)
			{
				list.Add(ToolStripMenuFavouitesCreator(item, toolStripMenuItemGoToFolderRight_Click));
			}
			main.toolStripMenuItemFavouritesRight.DropDownItems.Clear();
			ToolStripItemCollection dropDownItems = main.toolStripMenuItemFavouritesRight.DropDownItems;
			ToolStripItem[] toolStripItems = list.ToArray();
			dropDownItems.AddRange(toolStripItems);
		}

		private void FillFavouriteDirectoriesLeft()
		{
			Global.Instance.listFavouriteFoldersLeft = BSTweakerReg.ReadFavouriteDirectoriesLeft();
			if (Global.Instance.listFavouriteFoldersLeft.Count == 0)
			{
				Global.Instance.listFavouriteFoldersLeft.Add(Path.GetPathRoot(P.DIR.BS.SharedFolder));
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
				if (Path.GetPathRoot(P.DIR.BS.SharedFolder) == Path.GetPathRoot(folderPath))
				{
					Global.Instance.listFavouriteFoldersLeft.Add(folderPath);
					Global.Instance.listFavouriteFoldersLeft.Add(Environment.GetFolderPath(Environment.SpecialFolder.Personal));
					Global.Instance.listFavouriteFoldersLeft.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
					Global.Instance.listFavouriteFoldersLeft.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));
					Global.Instance.listFavouriteFoldersLeft.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
					Global.Instance.listFavouriteFoldersLeft.Add(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
					Global.Instance.listFavouriteFoldersLeft.Add(NativeMethods.KnownFolders.GetPath(NativeMethods.KnownFolder.Downloads));
				}
			}
			List<ToolStripMenuItem> list = new List<ToolStripMenuItem>();
			foreach (string item in Global.Instance.listFavouriteFoldersLeft)
			{
				list.Add(ToolStripMenuFavouitesCreator(item, toolStripMenuItemGoToFolderLeft_Click));
			}
			main.toolStripMenuItemFavouritesLeft.DropDownItems.Clear();
			ToolStripItemCollection dropDownItems = main.toolStripMenuItemFavouritesLeft.DropDownItems;
			ToolStripItem[] toolStripItems = list.ToArray();
			dropDownItems.AddRange(toolStripItems);
		}

		private ToolStripMenuItem ToolStripMenuFavouitesCreator(string input, EventHandler eventHandler)
		{
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
			toolStripMenuItem.Name = "toolStripMenuItem" + Utils.RandomHEX(8);
			toolStripMenuItem.Tag = input;
			toolStripMenuItem.Text = input;
			toolStripMenuItem.Click += eventHandler;
			return toolStripMenuItem;
		}

		private void toolStripMenuItemGoToFolderLeft_Click(object sender, EventArgs e)
		{
			try
			{
				string text = (sender as ToolStripMenuItem).Tag.ToString();
				if (Directory.Exists(text))
				{
					CurrentPathFCLeft = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.Folder, text);
					FillFCLeft(sender, e);
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.GoToFolder, e2);
			}
		}

		private void toolStripMenuItemGoToFolderRight_Click(object sender, EventArgs e)
		{
			try
			{
				string text = (sender as ToolStripMenuItem).Tag.ToString();
				if ((text == "/storage/sdcard/Android/data") | (text == "/storage/sdcard/Android/obb"))
				{
					FileCommander.Instance.CreateFolderBS(text);
				}
				CurrentPathFCRight = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.Folder, text)
				{
					Parent = FcPanel.Instance.GetParentInfoAndroid(text),
					Length = -1L
				};
				FillFCRight(sender, e);
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.GoToFolder, e2);
			}
		}

		private void LabelFCLeft_TextChanged(object sender, EventArgs e)
		{
			main.pictureBoxFavouriteLeft.Image = ((Global.Instance.listFavouriteFoldersLeft.IndexOf(CurrentPathFCLeft.FullName) == -1) ? Resources.FavouriteOff : Resources.FavouriteOn);
		}

		private void LabelFCRight_TextChanged(object sender, EventArgs e)
		{
			main.pictureBoxFavouriteRight.Image = ((Global.Instance.listFavouriteFoldersRight.IndexOf(CurrentPathFCRight.FullName) == -1) ? Resources.FavouriteOff : Resources.FavouriteOn);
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
			dgv.BackgroundColor = main.BackColor;
			dgv.DefaultCellStyle.BackColor = main.BackColor;
			dgv.ColumnHeadersDefaultCellStyle.BackColor = main.BackColor;
			dgv.ColumnHeadersDefaultCellStyle.BackColor = main.BackColor;
			dgv.EnableHeadersVisualStyles = false;
			dgv.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;
		}

		private void DataGridViewFC_Click(object sender, EventArgs e)
		{
			int rowCount = (sender as DataGridView).RowCount;
			int num = 0;
		}

		private async void DataGridViewFC_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
				{
					DataGridView dataGridView = sender as DataGridView;
					if (dataGridView.CurrentRow != null)
					{
						FileInfoEx fileInfoEx = dataGridView.CurrentRow.DataBoundItem as FileInfoEx;
						if (fileInfoEx is FileInfoEx_Windows)
						{
							if (fileInfoEx.Type == FileInfoEx_FolderFile_Enums.Folder)
							{
								CurrentPathFCLeft = (FileInfoEx_Windows)fileInfoEx;
								FillFCLeft(sender, e);
							}
							else
							{
								new Cmd(fileInfoEx.FullName).Run();
							}
						}
						if (fileInfoEx is FileInfoEx_Android && fileInfoEx.Type == FileInfoEx_FolderFile_Enums.Folder)
						{
							CurrentPathFCRight = (FileInfoEx_Android)fileInfoEx;
							FillFCRight(sender, e);
						}
					}
				});
			});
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
			FileInfoEx_Android fileInfoEx_Android = main.dataGridViewFCRight.CurrentRow.DataBoundItem as FileInfoEx_Android;
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoEx_Android.Name;
			byte[] array = FileCommander.Instance.ConvertStringModeToCharArray(fileInfoEx_Android.Attr);
			string text = FileCommander.Instance.ConvertByteToOctal(array);
			FormSettings(main.gFormFolderFileDialog, FormMode.Chmod);
			CheckBox checkBoxDialogIncludeSubfolderPerm = main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderPerm;
			checkBoxDialogIncludeSubfolderPerm.Visible = main.gFormFolderFileDialog.checkBoxDontSetExecuteChild.Visible = fileInfoEx_Android.Type == FileInfoEx_FolderFile_Enums.Folder;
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
				fileInfoEx_Android.Chmod(text2, recursive, dontSetExecute);
				FillFCRight(new object(), new EventArgs());
				RestoreIndex(dataGridViewFCRight, rowIndex);
			}
		}

		internal void FCChown()
		{
			FileInfoEx_Android fileInfoEx_Android = main.dataGridViewFCRight.CurrentRow.DataBoundItem as FileInfoEx_Android;
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoEx_Android.Name;
			List<Owner> listOwners = FcPanel.Instance.GetListOwners();
			List<Owner> listOwners2 = FcPanel.Instance.GetListOwners();
			main.gFormFolderFileDialog.comboBoxOwners.DataSource = listOwners;
			main.gFormFolderFileDialog.comboBoxOwners.DisplayMember = "FullInfo";
			main.gFormFolderFileDialog.comboBoxOwners.ValueMember = "";
			main.gFormFolderFileDialog.comboBoxGroups.DataSource = listOwners2;
			main.gFormFolderFileDialog.comboBoxGroups.DisplayMember = "FullInfo";
			main.gFormFolderFileDialog.comboBoxGroups.ValueMember = "";
			FormSettings(main.gFormFolderFileDialog, FormMode.Chown);
			main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderOwner.Visible = fileInfoEx_Android.Type == FileInfoEx_FolderFile_Enums.Folder;
			int num = listOwners2.FindIndex(new Owner(fileInfoEx_Android.Group).IndexOf);
			int num2 = listOwners.FindIndex(new Owner(fileInfoEx_Android.Owner).IndexOf);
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
				fileInfoEx_Android.Chown(owner, text, recursive);
				FillFCRight(new object(), new EventArgs());
				RestoreIndex(dataGridViewFCRight, rowIndex);
			}
		}

		internal void FCRename()
		{
			FileInfoEx_Android fileInfoEx_Android = main.dataGridViewFCRight.CurrentRow.DataBoundItem as FileInfoEx_Android;
			FormSettings(main.gFormFolderFileDialog, FormMode.Rename);
			main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoEx_Android.Name;
			main.gFormFolderFileDialog.ShowDialog();
			if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(main.gFormFolderFileDialog.textBoxFolderFileName.Text))
			{
				DataGridView dataGridViewFCRight = main.dataGridViewFCRight;
				int rowIndex = dataGridViewFCRight.CurrentCell.RowIndex;
				string newFullName = ((CurrentPathFCRight.FullName == "/") ? string.Format("{0}{1}", CurrentPathFCRight.FullName, main.gFormFolderFileDialog.textBoxFolderFileName.Text) : string.Format("{0}/{1}", CurrentPathFCRight.FullName, main.gFormFolderFileDialog.textBoxFolderFileName.Text));
				fileInfoEx_Android.RenameTo(newFullName);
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
			Global.Instance.UpdateEventDataStatus(this);
		}

		private void FCCreateFolderLeft(string FolderName)
		{
			DataGridView dataGridViewFCLeft = main.dataGridViewFCLeft;
			string fullFolderName = Path.Combine(CurrentPathFCLeft.FullName, FolderName);
			FileCommander.Instance.CreateFolderWin(fullFolderName);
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
			string fullFolderName = string.Format((CurrentPathFCRight.FullName == "/") ? "{0}{1}" : "{0}/{1}", CurrentPathFCRight.FullName, FolderName);
			FileCommander.Instance.CreateFolderBS(fullFolderName);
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
				FileInfoEx fileInfoEx = selectedRow.DataBoundItem as FileInfoEx;
				if (flag)
				{
					fileInfoEx.Delete();
					continue;
				}
				main.gFormFolderFileDialog.textBoxFolderFileName.Text = fileInfoEx.Name;
				main.gFormFolderFileDialog.labelDialogAccept.Text = ((fileInfoEx.Type == FileInfoEx_FolderFile_Enums.Folder) ? Lng.ACCEPT_DELETE_FOLDER : Lng.ACCEPT_DELETE_FILE);
				main.gFormFolderFileDialog.ShowDialog();
				if (main.gFormFolderFileDialog.DialogResult == DialogResult.Yes || main.gFormFolderFileDialog.DialogResult == DialogResult.OK)
				{
					fileInfoEx.Delete();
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
			Global.Instance.UpdateEventDataStatus(this);
		}

		internal async void FCCopyRight(List<FileInfoEx_Android> listFileinfo)
		{
			main.gFormProgress = new FormProgress();
			main.gFormProgress.customProgressBarTotal.Visible = true;
			main.gFormProgress.customProgressBarTotal.DisplayStyle = ProgressBarDisplayText.CustomText;
			if (main.dataGridViewFCRight.CurrentRow == null)
			{
				return;
			}
			Global.Instance.TokenSource = new CancellationTokenSource();
			CancellationToken token = Global.Instance.TokenSource.Token;
			Task<ReturnCode> task = null;
			string selectionFileName = "";
			foreach (FileInfoEx_Android item in listFileinfo)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				FileInfoEx_Android fileInfoEx_Android = item;
				selectionFileName = fileInfoEx_Android.Name;
				FileInfoEx_FolderFile_Enums type = fileInfoEx_Android.Type;
				string fullName = Path.Combine(CurrentPathFCLeft.FullName, Usefull.CleanFileName(fileInfoEx_Android.Name));
				FileInfoEx_Windows SumFileInfoInWindows_To = new FileInfoEx_Windows(type, fullName);
				FcCopyEx_Android fcCopy = new FcCopyEx_Android(fileInfoEx_Android, token);
				fcCopy.CopyFile_A_ProgressChanged += CopyFile_ProgressChanged;
				fcCopy.CopyFile_A_ProgressTotalChanged += FcCopy_CopyFile_ProgressTotalChanged;
				try
				{
					task = ((fileInfoEx_Android.Type != FileInfoEx_FolderFile_Enums.Folder) ? Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyFileToWindowsTo(SumFileInfoInWindows_To)) : Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyDirectoryToWindowsTo(SumFileInfoInWindows_To)));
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
			if (task != null)
			{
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
			Global.Instance.UpdateEventDataStatus(this);
		}

		internal async void FCCopyLeft(List<FileInfoEx_Windows> listFileinfo)
		{
			main.gFormProgress = new FormProgress();
			main.gFormProgress.customProgressBarTotal.DisplayStyle = ProgressBarDisplayText.CustomText;
			main.gFormProgress.customProgressBarTotal.Visible = true;
			if (listFileinfo == null || listFileinfo.Count == 0)
			{
				return;
			}
			Global.Instance.TokenSource = new CancellationTokenSource();
			CancellationToken token = Global.Instance.TokenSource.Token;
			Task<ReturnCode> task = null;
			string selectionFileName = "";
			Global.Instance.Sw.Restart();
			foreach (FileInfoEx_Windows item in listFileinfo)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				FileInfoEx_Windows fileInfoEx_Windows = item;
				selectionFileName = fileInfoEx_Windows.Name;
				FileInfoEx_FolderFile_Enums type = fileInfoEx_Windows.Type;
				string fullPath = string.Format("{0}/{1}", (CurrentPathFCRight.FullName == "/") ? string.Empty : CurrentPathFCRight.FullName, fileInfoEx_Windows.Name);
				FileInfoEx_Android SumFileInfoInAndroid_To = new FileInfoEx_Android(type, fullPath, CurrentPathFCRight.Owner, CurrentPathFCRight.Group);
				FcCopyEx_Windows fcCopy = new FcCopyEx_Windows(fileInfoEx_Windows, token);
				fcCopy.CopyFile_W_ProgressChanged += CopyFile_ProgressChanged;
				fcCopy.CopyFile_W_ProgressTotalChanged += FcCopy_CopyFile_ProgressTotalChanged;
				try
				{
					task = ((fileInfoEx_Windows.Type != FileInfoEx_FolderFile_Enums.Folder) ? Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyFileToAndroidTo(SumFileInfoInAndroid_To)) : Task<ReturnCode>.Factory.StartNew(() => fcCopy.CopyDirectoryToAndroidTo(SumFileInfoInAndroid_To)));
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
			if (task != null)
			{
				await task.ContinueWith(r =>
				{
					main.InvokeEx(() =>
					{
						if (Global.Instance.Refactoring)
						{
							Console.WriteLine("Total time: " + Global.Instance.Sw.ElapsedMilliseconds.ToString());
						}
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
			Global.Instance.UpdateEventDataStatus(this);
		}

		private void FcCopy_CopyFile_ProgressTotalChanged(object sender, ProgressInfoTotalEventArgs progressInfo)
		{
			main.InvokeEx(() =>
			{
				main.gFormProgress.customProgressBarTotal.Value = progressInfo.Percent;
				main.gFormProgress.customProgressBarTotal.CustomText = string.Format("{0}/{1}", progressInfo.CurrentFileCounter, progressInfo.TotalFilesCount);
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

		internal async void FCUpRight(object sender, EventArgs e)
		{
			if (CurrentPathFCRight.FullName == "/")
			{
				return;
			}
			string currentDir = new DirectoryInfo(CurrentPathFCRight.FullName).Name;
			int lastIndex = CurrentPathFCRight.FullName.LastIndexOf("/");
			string upDir = "/";
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
				{
					if (lastIndex != 0)
					{
						upDir = CurrentPathFCRight.FullName.Substring(0, CurrentPathFCRight.FullName.LastIndexOf("/", lastIndex));
					}
					CurrentPathFCRight = FcPanel.Instance.GetParentInfoAndroid(upDir);
					FillFCRight(sender, e);
					int num = FCRowIndex(main.dataGridViewFCRight, currentDir);
					if (num != -1)
					{
						main.dataGridViewFCRight.CurrentCell = main.dataGridViewFCRight.Rows[num].Cells["Name"];
					}
				});
			});
		}

		internal async void FCUpLeft(object sender, EventArgs e)
		{
			string currentDir = new DirectoryInfo(CurrentPathFCLeft.FullName).Name;
			DirectoryInfo parent = Directory.GetParent(CurrentPathFCLeft.FullName);
			if (parent == null)
			{
				return;
			}
			CurrentPathFCLeft.FullName = parent.ToString();
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
				{
					FillFCLeft(sender, e);
					int num = FCRowIndex(main.dataGridViewFCLeft, currentDir);
					if (num != -1)
					{
						main.dataGridViewFCLeft.CurrentCell = main.dataGridViewFCLeft.Rows[num].Cells["Name"];
					}
				});
			});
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
			if (Info.IsRootUnlocked == RootState.Unlocked)
			{
				FileCommander.Instance.RemountSystem();
			}
			main.labelFCRight.Text = CurrentPathFCRight.FullName;
			main.labelFCFreeSpaceRight.Text = string.Format("{0}:{1:#,0}", Lng.FREE_SPACE, FileCommander.Instance.GetFreeSpace(FileInfoEx_WindowsAndroid_Enums.Android, CurrentPathFCRight.FullName));
			List<FileInfoEx_Android> listDirectoryAndFileAndroid = FcPanel.Instance.GetListDirectoryAndFileAndroid(CurrentPathFCRight.FullName);
			main.dataGridViewFCRight.DataSource = new BindingListEx<FileInfoEx_Android>(listDirectoryAndFileAndroid);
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
			main.labelFCLeft.Text = CurrentPathFCLeft.FullName;
			main.labelFCFreeSpaceLeft.Text = string.Format("{0}:{1:#,0}", Lng.FREE_SPACE, FileCommander.Instance.GetFreeSpace(FileInfoEx_WindowsAndroid_Enums.Windows, CurrentPathFCLeft.FullName));
			List<FileInfoEx_Windows> listDirectoryAndFileWin = FcPanel.Instance.GetListDirectoryAndFileWin(CurrentPathFCLeft.FullName);
			main.dataGridViewFCLeft.DataSource = new BindingListEx<FileInfoEx_Windows>(listDirectoryAndFileWin);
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
				if (string.Equals(item.Cells["Name"].Value.ToString(), searchValue))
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
