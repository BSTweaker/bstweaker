using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using bs;
using bs2;
using Microsoft.VisualBasic.FileIO;

namespace BlueStacksTweaker5
{
	internal class TabConfig
	{
		private enum FormMode
		{
			CreateProfile
		}

		private static MainForm main;

		private static readonly Lazy<TabConfig> _lazy = new Lazy<TabConfig>(() => new TabConfig());

		public static TabConfig Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabConfig()
		{
			main = MainForm.MainFormThis;
			main.comboBoxGuestResolution.DataSource = Resolution.ResolutionList(true);
			main.comboBoxGuestResolution.DisplayMember = "XYDisplay";
			main.comboBoxDPI.DataSource = DPI.GetList();
			main.comboBoxGuestResolution.SelectedValueChanged += ComboBoxResolution_SelectedValueChanged;
			main.comboBoxDPI.SelectedValueChanged += ComboBoxDPI_SelectedValueChanged;
			DataGridSettings(main.dataGridViewProfiles);
			Global.Instance.DtProfiles = Profile.GetDataTableProfiles(P.DIR.Tweaker.Profiles);
			main.dataGridViewProfiles.DataSource = Global.Instance.DtProfiles;
			main.dataGridViewProfiles.Click += DataGridViewProfiles_Click;
			main.dataGridViewProfiles.CellValueChanged += DataGridViewProfiles_CellValueChanged;
			main.dataGridViewProfiles.SelectionChanged += DataGridViewProfiles_SelectionChanged;
		}

		internal async Task TabPageConfig_Enter(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
				{
					Resolution resolution = new Resolution().Read();
					main.numericUpDownGuestWidth.Value = resolution.GuestWidth;
					main.numericUpDownGuestHeight.Value = resolution.GuestHeight;
					SetIndexDPI();
					SetRAMValues();
					Global.Instance.DtProfiles = Profile.GetDataTableProfiles(P.DIR.Tweaker.Profiles);
					main.dataGridViewProfiles.DataSource = Global.Instance.DtProfiles;
					if (Global.Instance.IsAdbConnected)
					{
						buttonManualSettingsRead_Click(sender, e);
					}
				});
			});
			main.LoadReady(GetType().Name, e);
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

		internal async void ButtonProfileCreate_Click(object sender, EventArgs e)
		{
			bool result = false;
			try
			{
				if (!Bs.ForceKillAll())
				{
					return;
				}
				string text = "Clone-" + DateTime.UtcNow.ToString("yyyyMMdd-hhmmss");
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
							Logs.L_4(S.Action.CREATE_PROFILE, S.RESULT.ALREADY_EXIST, false);
							return;
						}
					}
					string fileName = Path.Combine(P.DIR.Tweaker.Profiles, profile.Name + ".xml");
					if (Directory.Exists(text2))
					{
						Logs.L_4(S.Action.CREATE_PROFILE, S.RESULT.ALREADY_EXIST, false);
						return;
					}
					if (!CopyDataDir_Click(text2))
					{
						return;
					}
					Directory.CreateDirectory(P.DIR.Tweaker.Profiles);
					profile.DataDir = Path.Combine(Info.UserDefinedDir, text2);
					Serialize.SaveClass<Profile>(profile, fileName);
					await TabPageConfig_Enter(sender, e);
					result = true;
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.CREATE_PROFILE, e2);
			}
			Logs.L_4(S.Action.CREATE_PROFILE, result);
			DataGridViewProfiles_SelectionChanged(sender, e);
		}

		private bool CopyDataDir_Click(string NewDirectory)
		{
			bool flag = false;
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(RegistryManager.Instance.DataDir);
				Directory.CreateDirectory(NewDirectory);
				FileSystem.CopyDirectory(directoryInfo.FullName, NewDirectory, UIOption.AllDialogs);
				flag = true;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.COPY, e);
				if (Directory.Exists(NewDirectory))
				{
					Directory.Delete(NewDirectory, true);
				}
			}
			Logs.L_4(S.Action.COPY, flag);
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
						Directory.CreateDirectory(P.DIR.Tweaker.Profiles);
						Serialize.SaveClass<Profile>(obj, fileName);
						Global.Instance.DtProfiles = Profile.GetDataTableProfiles(P.DIR.Tweaker.Profiles);
						dataGridViewProfiles.DataSource = Global.Instance.DtProfiles;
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
					string fileName2 = Path.Combine(P.DIR.Tweaker.Profiles, profile.Name + ".xml");
					Directory.CreateDirectory(P.DIR.Tweaker.Profiles);
					Serialize.SaveClass<Profile>(profile, fileName2);
					Global.Instance.DtProfiles = Profile.GetDataTableProfiles(P.DIR.Tweaker.Profiles);
					dataGridViewProfiles.DataSource = Global.Instance.DtProfiles;
					if (num2 < dataGridViewProfiles.RowCount)
					{
						dataGridViewProfiles.CurrentCell = dataGridViewProfiles[1, num2];
						flag = true;
					}
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.SAVE_PROFILE, e2);
			}
			Logs.L_5(S.Action.SAVE_PROFILE, flag);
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
					Global.Instance.DtProfiles = Profile.GetDataTableProfiles(P.DIR.Tweaker.Profiles);
					dataGridViewProfiles.DataSource = Global.Instance.DtProfiles;
					if (index < dataGridViewProfiles.RowCount)
					{
						dataGridViewProfiles.CurrentCell = dataGridViewProfiles[Profile.HeaderEnums.Active.ToString(), index];
					}
					result = true;
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.SWITCH_PROFILE, e);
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
				Logs.E(S.Action.LOAD_PROFILE, e2);
			}
			Logs.L_5(S.Action.LOAD_PROFILE, flag);
			DataGridViewProfiles_SelectionChanged(sender, e);
		}

		private bool CreateAndroidOrig()
		{
			bool result = false;
			string path = Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.XML.Android_bstk_in);
			string empty = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					empty = File.ReadAllText(path);
					empty = empty.Replace("@@HD_PLUS_DEVICES_DLL_PATH@@", Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.DLL.Hd_Plus_Devices));
					empty = empty.Replace("@@BST_VM_MEMORY_SIZE@@", Info.RAM.ToString());
					empty = empty.Replace("@@USER_PICTURES_FOLDER@@", string.Format("<SharedFolder name=\"Pictures\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder1));
					empty = empty.Replace("@@USER_DOCUMENTS_FOLDER@@", string.Format("<SharedFolder name=\"Documents\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder3));
					empty = empty.Replace("@@INPUT_MAPPER_FOLDER@@", Info.SharedFolder5);
					empty = empty.Replace("@@BST_SHARED_FOLDER@@", Info.SharedFolder0);
					File.WriteAllText(Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk_orig), empty);
					File.WriteAllText(Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk), empty);
					result = true;
				}
				catch (Exception e)
				{
					Logs.E(S.Action.CREATE_ANDROID_BSTK, e);
				}
			}
			return result;
		}

		private bool UnregisterVM()
		{
			bool flag = false;
			string text = string.Empty;
			string text2 = Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.BstkVMMgr);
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
			Logs.L_3(S.Action.UNREGISTERVM, text, flag);
			return flag;
		}

		private bool RegisterVM()
		{
			bool flag = false;
			string text = string.Empty;
			string text2 = Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.BstkVMMgr);
			if (File.Exists(text2))
			{
				string arguments = "list vms";
				text = Utils.ProcessStartWithRedirectStandardOutput(text2, arguments);
				if (!text.Contains("Android"))
				{
					arguments = "registervm \"" + Path.Combine(P.DIR.BS.Android, "Android.bstk") + "\"";
					text = Utils.ProcessStartWithRedirectStandardError(text2, arguments);
				}
				flag = string.IsNullOrEmpty(text);
			}
			else
			{
				MessageBox.Show(text2 + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
			}
			Bs.ForceKillAll();
			Logs.L_3(S.Action.REGISTERVM, text, flag);
			return flag;
		}

		private bool UpdateAllPaths()
		{
			main.dataGridViewStaticInfo.DataSource = bBsStaticInfo.GetBsStaticInfoList();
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
				main.numericUpDownRAM.Minimum = 768m;
				main.numericUpDownRAM.Maximum = ((rAM.iTotalRam / 2 > 4096) ? 4096 : (rAM.iTotalRam / 2));
				main.labelTotalRAM.Text = string.Format("{0}: {1}", Lng.TOTAL_RAM, rAM.sTotalRam);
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

		internal void ButtonResolutionApply_Click(object sender, EventArgs e)
		{
			bool flag = new Resolution((int)main.numericUpDownGuestWidth.Value, (int)main.numericUpDownGuestHeight.Value).Write();
			Logs.L_4(S.Action.RESOLUTION, string.Format("{0}x{1}", (int)main.numericUpDownGuestWidth.Value, (int)main.numericUpDownGuestHeight.Value), flag);
		}

		internal async void ButtonProfileDelete_Click(object sender, EventArgs e)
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
				Logs.E(S.Action.DELETE_PROFILE, e2);
			}
			Logs.L_5(S.Action.DELETE_PROFILE, flag);
			if (flag)
			{
				await TabPageConfig_Enter(sender, e);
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
				Logs.E(S.Action.LOAD_PROFILE, e2);
			}
			main.buttonProfileDelete.Enabled = enabled;
		}

		internal void buttonManualSettingsApply_Click(object sender, EventArgs e)
		{
			string text = main.maskedTextBoxIMEI.Text;
			string text2 = main.maskedTextBoxAndroidId.Text;
			if (!string.IsNullOrEmpty(text))
			{
				ManualSettings.Instance.IMEI = text;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				ManualSettings.Instance.AndroidId = text2;
			}
		}

		internal void buttonManualSettingsRead_Click(object sender, EventArgs e)
		{
			string iMEI = ManualSettings.Instance.IMEI;
			string androidId = ManualSettings.Instance.AndroidId;
			if (string.IsNullOrEmpty(iMEI))
			{
				iMEI = Info.GetIMEI(Info.Guid);
			}
			main.maskedTextBoxIMEI.Text = iMEI;
			main.maskedTextBoxAndroidId.Text = androidId;
			Logs.L_4(S.Action.READ, !string.IsNullOrEmpty(iMEI));
		}

		internal void buttonManualSettingsRandom_Click(object sender, EventArgs e)
		{
			main.maskedTextBoxIMEI.Text = Utils.RandomImei();
			main.maskedTextBoxAndroidId.Text = Utils.RandomHEX(16);
		}

		internal async void buttonManualSettingsPatch_Click(object sender, EventArgs e)
		{
			string sourceFileName = "framework." + RegistryManager.Instance.Version + ".jar";
			if (!File.Exists(Path.Combine(P.DIR.Tweaker.Utils, sourceFileName)))
			{
				MessageBox.Show(Path.Combine(P.DIR.Tweaker.Utils, sourceFileName) + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				return;
			}
			if (Info.IsRootUnlocked != RootState.Unlocked)
			{
				MessageBox.Show("You do not have Root.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				return;
			}
			await UniversalMethods.WorkerAsync(() =>
			{
				ManualSettings.Instance.FrameworkPatch(sourceFileName);
			});
		}

		internal async void buttonManualSettingsUnPatch_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				ManualSettings.FrameworkUnPatch();
			});
		}
	}
}
