using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using bs;
using Microsoft.VisualBasic.FileIO;

namespace BlueStacksTweaker2
{
	internal class TabConfig
	{
		private enum FormMode
		{
			CreateProfile
		}

		private static MainForm main;

		public TabConfig(MainForm Main)
		{
			main = Main;
			main.tabPageConfig.Enter += TabPageConfig_Enter;
			main.comboBoxGuestResolution.DataSource = Resolution.ResolutionList(true);
			main.comboBoxGuestResolution.DisplayMember = "XYDisplay";
			main.comboBoxDPI.DataSource = DPI.GetList();
			SetIndexDPI();
			SetRAMValues();
			main.comboBoxGuestResolution.SelectedValueChanged += ComboBoxResolution_SelectedValueChanged;
			main.comboBoxDPI.SelectedValueChanged += ComboBoxDPI_SelectedValueChanged;
			DataGridSettings(main.dataGridViewProfiles);
			Global.DtProfiles = Profile.GetDataTableProfiles(P.DIR.PROFILES);
			main.dataGridViewProfiles.DataSource = Global.DtProfiles;
			main.dataGridViewProfiles.Click += DataGridViewProfiles_Click;
			main.dataGridViewProfiles.CellValueChanged += DataGridViewProfiles_CellValueChanged;
			main.dataGridViewProfiles.SelectionChanged += DataGridViewProfiles_SelectionChanged;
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
			if (formMode == FormMode.CreateProfile)
			{
				form.Text = "Create Profile";
				form.Size = new Size(400, 130);
				form.textBoxFolderFileName.Enabled = true;
			}
			Button buttonDialogOk = form.buttonDialogOk;
			buttonDialogOk.Top = form.buttonDialogCancel.Top = form.Size.Height - 70;
		}

		internal void ButtonProfileCreate_Click(object sender, EventArgs e)
		{
			bool flag = false;
			try
			{
				if (!Bs.ForceKillAll())
				{
					return;
				}
				Global.QueueLog.Clear();
				string text = "Clone-" + DateTime.Now.ToString("yyyyMMdd-hhmmss");
				main.gFormFolderFileDialog.textBoxFolderFileName.Text = text;
				FormSettings(main.gFormFolderFileDialog, FormMode.CreateProfile);
				main.gFormFolderFileDialog.ShowDialog();
				if (main.gFormFolderFileDialog.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(main.gFormFolderFileDialog.textBoxFolderFileName.Text))
				{
					text = main.gFormFolderFileDialog.textBoxFolderFileName.Text;
					Profile profile = new Profile
					{
						Name = text
					};
					profile.GetFromRegistry();
					string text2 = Path.Combine(Info.UserDefinedDir, text);
					DataGridView dataGridViewProfiles = main.dataGridViewProfiles;
					for (int i = 0; i < dataGridViewProfiles.RowCount; i++)
					{
						Profile profile2 = dataGridViewProfiles[0, i].Value as Profile;
						if ((profile2.Name.ToLower() == text.ToLower()) | (new DirectoryInfo(profile2.DataDir).Name.ToLower() == new DirectoryInfo(text2).Name.ToLower()))
						{
							new Log(S.ACTION.CREATE_PROFILE, S.RESULT.ALREADY_EXIST, false, LogLevel.L_4).Write();
							return;
						}
					}
					string fileName = Path.Combine(P.DIR.PROFILES, profile.Name + ".xml");
					if (Directory.Exists(text2))
					{
						new Log(S.ACTION.CREATE_PROFILE, S.RESULT.ALREADY_EXIST, false, LogLevel.L_4).Write();
						return;
					}
					if (!CopyDataDir_Click(text2))
					{
						return;
					}
					Directory.CreateDirectory(P.DIR.PROFILES);
					profile.DataDir = Path.Combine(Info.UserDefinedDir, text2);
					Serialize.SaveClass<Profile>(profile, fileName);
					TabPageConfig_Enter(sender, e);
					flag = true;
				}
			}
			catch (Exception e2)
			{
				new LogCatch(S.ACTION.CREATE_PROFILE, e2).Write();
			}
			new Log(S.ACTION.CREATE_PROFILE, flag, LogLevel.L_4).Write();
			DataGridViewProfiles_SelectionChanged(sender, e);
		}

		private bool CopyDataDir_Click(string NewDirectory)
		{
			bool flag = false;
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Info.DataDir);
				Directory.CreateDirectory(NewDirectory);
				FileSystem.CopyDirectory(directoryInfo.FullName, NewDirectory, UIOption.AllDialogs);
				flag = true;
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.COPY, e).Write();
				if (Directory.Exists(NewDirectory))
				{
					Directory.Delete(NewDirectory, true);
				}
			}
			new Log(S.ACTION.COPY, flag, LogLevel.L_4).Write();
			return flag;
		}

		internal void ButtonProfileSaveUpdate_Click(object sender, EventArgs e)
		{
			bool flag = false;
			try
			{
				DataGridView dataGridViewProfiles = main.dataGridViewProfiles;
				if (dataGridViewProfiles.RowCount > 0)
				{
					int num = -1;
					for (int i = 0; i < dataGridViewProfiles.Rows.Count; i++)
					{
						if ((dataGridViewProfiles[0, i].Value as Profile).Active)
						{
							num = i;
						}
					}
					if (num != -1)
					{
						Profile obj = dataGridViewProfiles[0, num].Value as Profile;
						obj.GetFromRegistry();
						string fileName = dataGridViewProfiles[Profile.HeaderEnums.FullPathToProfile.ToString(), num].Value.ToString();
						Directory.CreateDirectory(P.DIR.PROFILES);
						Serialize.SaveClass<Profile>(obj, fileName);
						Global.DtProfiles = Profile.GetDataTableProfiles(P.DIR.PROFILES);
						dataGridViewProfiles.DataSource = Global.DtProfiles;
						if (num < dataGridViewProfiles.RowCount)
						{
							dataGridViewProfiles.CurrentCell = dataGridViewProfiles[1, num];
							flag = true;
						}
					}
				}
				else
				{
					int num2 = 0;
					Profile profile = new Profile
					{
						Active = true,
						Name = "Default"
					};
					profile.GetFromRegistry();
					string fileName2 = Path.Combine(P.DIR.PROFILES, profile.Name + ".xml");
					Directory.CreateDirectory(P.DIR.PROFILES);
					Serialize.SaveClass<Profile>(profile, fileName2);
					Global.DtProfiles = Profile.GetDataTableProfiles(P.DIR.PROFILES);
					dataGridViewProfiles.DataSource = Global.DtProfiles;
					if (num2 < dataGridViewProfiles.RowCount)
					{
						dataGridViewProfiles.CurrentCell = dataGridViewProfiles[1, num2];
						flag = true;
					}
				}
			}
			catch (Exception e2)
			{
				new LogCatch(S.ACTION.SAVE_PROFILE, e2).Write();
			}
			new Log(S.ACTION.SAVE_PROFILE, flag, LogLevel.L_5).Write();
			DataGridViewProfiles_SelectionChanged(sender, e);
		}

		private bool ProfileSwitch()
		{
			bool result = false;
			try
			{
				DataGridView dataGridViewProfiles = main.dataGridViewProfiles;
				if (dataGridViewProfiles.RowCount > 0 && dataGridViewProfiles.CurrentRow.Index >= 0)
				{
					int index = dataGridViewProfiles.CurrentRow.Index;
					for (int i = 0; i < dataGridViewProfiles.RowCount; i++)
					{
						string fileName = dataGridViewProfiles[Profile.HeaderEnums.FullPathToProfile.ToString(), i].Value.ToString();
						Profile obj = dataGridViewProfiles[0, i].Value as Profile;
						obj.Active = i == dataGridViewProfiles.CurrentRow.Index;
						Serialize.SaveClass<Profile>(obj, fileName);
					}
					Global.DtProfiles = Profile.GetDataTableProfiles(P.DIR.PROFILES);
					dataGridViewProfiles.DataSource = Global.DtProfiles;
					if (index < dataGridViewProfiles.RowCount)
					{
						dataGridViewProfiles.CurrentCell = dataGridViewProfiles[Profile.HeaderEnums.Active.ToString(), index];
					}
					result = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.SWITCH_PROFILE, e).Write();
			}
			return result;
		}

		internal void ButtonProfileLoad_Click(object sender, EventArgs e)
		{
			bool flag = false;
			try
			{
				DataGridView dataGridViewProfiles = main.dataGridViewProfiles;
				if (dataGridViewProfiles.RowCount > 0 && dataGridViewProfiles.CurrentRow.Index >= 0)
				{
					flag = (dataGridViewProfiles[0, dataGridViewProfiles.CurrentRow.Index].Value as Profile).SetToRegistry() && ProfileSwitch() && UpdateAllPaths() && CreateAndroidOrig() && UnregisterVM() && RegisterVM();
				}
			}
			catch (Exception e2)
			{
				new LogCatch(S.ACTION.LOAD_PROFILE, e2).Write();
			}
			new Log(S.ACTION.LOAD_PROFILE, flag, LogLevel.L_5).Write();
			DataGridViewProfiles_SelectionChanged(sender, e);
		}

		private bool CreateAndroidOrig()
		{
			bool result = false;
			string path = Path.Combine(P.DIR.INSTALL_DIR, P.FILE.XML.Android_bstk_in);
			string empty = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					empty = File.ReadAllText(path);
					empty = empty.Replace("@@HD_PLUS_DEVICES_DLL_PATH@@", Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES));
					empty = empty.Replace("@@BST_VM_MEMORY_SIZE@@", Info.RAM.ToString());
					empty = empty.Replace("@@USER_PICTURES_FOLDER@@", string.Format("<SharedFolder name=\"Pictures\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder1));
					empty = empty.Replace("@@USER_DOCUMENTS_FOLDER@@", string.Format("<SharedFolder name=\"Documents\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder3));
					empty = empty.Replace("@@INPUT_MAPPER_FOLDER@@", Info.SharedFolder5);
					empty = empty.Replace("@@BST_SHARED_FOLDER@@", Info.SharedFolder0);
					File.WriteAllText(Path.Combine(P.DIR.ANDROID, P.FILE.XML.Android_bstk_orig), empty);
					File.WriteAllText(Path.Combine(P.DIR.ANDROID, P.FILE.XML.Android_bstk), empty);
					result = true;
				}
				catch (Exception e)
				{
					new LogCatch(S.ACTION.CREATE_ANDROID_BSTK, e).Write();
				}
			}
			return result;
		}

		private bool UnregisterVM()
		{
			bool flag = false;
			string text = string.Empty;
			string text2 = Path.Combine(P.DIR.INSTALL_DIR, P.FILE.EXE.BSTK_VM_MGR);
			if (File.Exists(text2))
			{
				string arguments = "list vms";
				text = Utils.ProcessStartWithRedirectStandardOutput(text2, arguments);
				if (text.Contains("Android"))
				{
					arguments = "unregistervm Android";
					text = Utils.ProcessStartWithRedirectStandardError(text2, arguments);
				}
				flag = string.IsNullOrEmpty(text);
			}
			else
			{
				MessageBox.Show(text2 + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
			}
			Bs.ForceKillAll();
			Global.QueueLog.Clear();
			new Log(S.ACTION.UNREGISTERVM, text, flag, LogLevel.L_0).Write();
			return flag;
		}

		private bool RegisterVM()
		{
			bool flag = false;
			string text = string.Empty;
			string text2 = Path.Combine(P.DIR.INSTALL_DIR, P.FILE.EXE.BSTK_VM_MGR);
			if (File.Exists(text2))
			{
				string arguments = "list vms";
				text = Utils.ProcessStartWithRedirectStandardOutput(text2, arguments);
				if (!text.Contains("Android"))
				{
					arguments = "registervm \"" + Path.Combine(P.DIR.ANDROID, "Android.bstk") + "\"";
					text = Utils.ProcessStartWithRedirectStandardError(text2, arguments);
				}
				flag = string.IsNullOrEmpty(text);
			}
			else
			{
				MessageBox.Show(text2 + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
			}
			Bs.ForceKillAll();
			Global.QueueLog.Clear();
			new Log(S.ACTION.REGISTERVM, text, flag, LogLevel.L_0).Write();
			return flag;
		}

		private bool UpdateAllPaths()
		{
			P.DIR.INSTALL_DIR = Info.InstallDir;
			P.DIR.ANDROID = Path.Combine(Info.DataDir, "Android");
			P.DIR.BST_SHARED_FOLDER = Path.Combine(Info.DataDir, "UserData", "SharedFolder");
			main.dataGridViewStaticInfo.DataSource = Info.GetBsStaticInfoList();
			return true;
		}

		private void DataGridViewProfiles_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			int rowCount = main.dataGridViewProfiles.RowCount;
			int num = 0;
		}

		private void DataGridViewProfiles_Click(object sender, EventArgs e)
		{
		}

		private void DataGridSettings(DataGridView dgv)
		{
			dgv.AutoGenerateColumns = false;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv.ReadOnly = true;
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Profile",
				DataPropertyName = "CurrentProfile",
				FillWeight = 25f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = false
			});
			dgv.Columns.Add(new DataGridViewCheckBoxColumn
			{
				Name = Profile.HeaderEnums.Active.ToString(),
				DataPropertyName = Profile.HeaderEnums.Active.ToString(),
				FillWeight = 20f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = true,
				ReadOnly = true
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = Profile.HeaderEnums.Name.ToString(),
				DataPropertyName = Profile.HeaderEnums.Name.ToString(),
				FillWeight = 40f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = true,
				ReadOnly = true
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = Profile.HeaderEnums.DataDir.ToString(),
				DataPropertyName = Profile.HeaderEnums.DataDir.ToString(),
				FillWeight = 40f,
				DefaultCellStyle = new DataGridViewCellStyle
				{
					Alignment = DataGridViewContentAlignment.MiddleLeft
				},
				Visible = true,
				ReadOnly = true
			});
			dgv.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = Profile.HeaderEnums.FullPathToProfile.ToString(),
				DataPropertyName = Profile.HeaderEnums.FullPathToProfile.ToString(),
				FillWeight = 25f,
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

		private void ComboBoxDPI_SelectedValueChanged(object sender, EventArgs e)
		{
			if ((sender as ComboBox).SelectedIndex != -1)
			{
				main.numericUpDownDPI.Value = (int)(sender as ComboBox).SelectedValue;
			}
		}

		internal void ButtonDPIApply_Click(object sender, EventArgs e)
		{
			Info.DPI = (int)main.numericUpDownDPI.Value;
		}

		private void SetIndexDPI()
		{
			int dPI = Info.DPI;
			main.numericUpDownDPI.Value = dPI;
			main.comboBoxDPI.SelectedIndex = main.comboBoxDPI.Items.IndexOf(dPI);
		}

		private void SetRAMValues()
		{
			try
			{
				main.numericUpDownRAM.Value = Info.RAM;
				ComputerInfo rAM = ComputerInfo.GetRAM();
				main.numericUpDownRAM.Minimum = 1024m;
				main.numericUpDownRAM.Maximum = ((rAM.iTotalRam / 2 > 4096) ? 4096 : (rAM.iTotalRam / 2));
				main.labelTotalRAM.Text = string.Format("{0}: {1}", S.INFO.TOTAL_RAM, rAM.sTotalRam);
			}
			catch
			{
			}
		}

		internal void ButtonRAMApply_Click(object sender, EventArgs e)
		{
			Info.RAM = (int)main.numericUpDownRAM.Value;
		}

		private void ComboBoxResolution_SelectedValueChanged(object sender, EventArgs e)
		{
			Resolution.XY xY = (sender as ComboBox).SelectedValue as Resolution.XY;
			if ((string)(sender as ComboBox).Tag == "Guest")
			{
				main.numericUpDownGuestWidth.Value = xY.X;
				main.numericUpDownGuestHeight.Value = xY.Y;
			}
			if ((string)(sender as ComboBox).Tag == "Window")
			{
				main.numericUpDownWindowWidth.Value = xY.X;
				main.numericUpDownWindowHeight.Value = xY.Y;
			}
		}

		internal void TabPageConfig_Enter(object sender, EventArgs e)
		{
			Resolution resolution = new Resolution().Read();
			main.numericUpDownGuestWidth.Value = resolution.GuestWidth;
			main.numericUpDownGuestHeight.Value = resolution.GuestHeight;
			SetIndexDPI();
			SetRAMValues();
			Global.DtProfiles = Profile.GetDataTableProfiles(P.DIR.PROFILES);
			main.dataGridViewProfiles.DataSource = Global.DtProfiles;
		}

		internal void ButtonResolutionApply_Click(object sender, EventArgs e)
		{
			bool flag = new Resolution((int)main.numericUpDownGuestWidth.Value, (int)main.numericUpDownGuestHeight.Value).Write();
			new Log(S.ACTION.RESOLUTION, string.Format("{0}x{1}", (int)main.numericUpDownGuestWidth.Value, (int)main.numericUpDownGuestHeight.Value), flag, LogLevel.L_4).Write();
		}

		internal void ButtonProfileDelete_Click(object sender, EventArgs e)
		{
			bool flag = false;
			try
			{
				DataGridView dataGridViewProfiles = main.dataGridViewProfiles;
				if (dataGridViewProfiles.RowCount > 0 && dataGridViewProfiles.CurrentRow.Index >= 0)
				{
					Profile profile = dataGridViewProfiles[0, dataGridViewProfiles.CurrentRow.Index].Value as Profile;
					if (profile.Name != "Default" && !profile.Active)
					{
						string path = dataGridViewProfiles[Profile.HeaderEnums.FullPathToProfile.ToString(), dataGridViewProfiles.CurrentRow.Index].Value.ToString();
						if (File.Exists(path) && Directory.Exists(profile.DataDir))
						{
							Directory.Delete(profile.DataDir, true);
							File.Delete(path);
							flag = true;
						}
					}
				}
			}
			catch (Exception e2)
			{
				new LogCatch(S.ACTION.DELETE_PROFILE, e2).Write();
			}
			new Log(S.ACTION.DELETE_PROFILE, flag, LogLevel.L_5).Write();
			if (flag)
			{
				TabPageConfig_Enter(sender, e);
			}
		}

		private void DataGridViewProfiles_SelectionChanged(object sender, EventArgs e)
		{
			bool enabled = false;
			try
			{
				DataGridView dataGridViewProfiles = main.dataGridViewProfiles;
				if (dataGridViewProfiles.RowCount > 0 && dataGridViewProfiles.CurrentRow.Index >= 0)
				{
					Profile profile = dataGridViewProfiles[0, dataGridViewProfiles.CurrentRow.Index].Value as Profile;
					if (profile.Name != "Default" && !profile.Active)
					{
						enabled = true;
					}
				}
			}
			catch (Exception e2)
			{
				new LogCatch(S.ACTION.LOAD_PROFILE, e2).Write();
			}
			main.buttonProfileDelete.Enabled = enabled;
		}
	}
}
