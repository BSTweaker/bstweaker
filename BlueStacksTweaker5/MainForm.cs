using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BlueStacksTweaker5.Properties;
using bs;
using bs2;
using Microsoft.Win32;

namespace BlueStacksTweaker5
{
	public partial class MainForm : Form
	{
		public static MainForm MainFormThis;

		public Timer timerAdb;

		public FormFolderFileDialog gFormFolderFileDialog;

		public FormProgress gFormProgress;

		private static List<BsMulti> bsMultis;

		private Dictionary<string, string> Oems;

		private readonly string titleText;

		private Stopwatch sw = new Stopwatch();

		private int i;

		private static readonly object lockEvent = new object();

		public bool IsShown { get; set; }

		private bool IsElevated
		{
			get
			{
				return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
			}
		}

		public MainForm()
		{
			MainFormThis = this;
			Global.Instance.Sw.Start();
			Global.Instance.Refactoring = false;
			string fileName = Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName);
			P.DIR.Log = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log");
			LogBase.LogEvent_Standart += LogBase_LogEvent_Standart;
			Global.Instance.EventDataChanged += Global_EventDataChanged;
			Global.Instance.Debug = (fileName.ToLower().Contains("debug") ? true : false);
			Oems = new Dictionary<string, string>
			{
				{ "BlueStacks", "" },
				{ "BlueStacks 3 KitKat", "_bgp_kk" },
				{ "BlueStacks 64-bit", "_bgp64" },
				{ "BlueStacks MSI", "_msi2" },
				{ "BlueStacks DMM", "_dmm" },
				{ "BlueStacks CN", "_china_gmgr" }
			};
			bsMultis = new List<BsMulti>();
			foreach (KeyValuePair<string, string> oem in Oems)
			{
				if (BsRegistry.IsBsExist(new BsRegistry.BsRegSummary("Software\\BlueStacks" + oem.Value, "Version", RegistryValueKind.String), false))
				{
					bsMultis.Add(new BsMulti(oem.Key, oem.Value));
				}
			}
			string text = BSTweakerReg.ReadOem();
			int num = bsMultis.IndexOf(new BsMulti(text, text));
			if (num != -1)
			{
				RegistryManager.Oem = bsMultis[num].Oem;
			}
			else if (bsMultis.Count > 0)
			{
				RegistryManager.Oem = bsMultis[0].Oem;
			}
			BSTweakerReg.BlueStacksReg = "BlueStacks" + RegistryManager.Oem;
			BSTweakerReg.BlueStacksGPReg = "BlueStacksGP" + RegistryManager.Oem;
			string bluestack = P.FILE.EXE.Bluestacks;
			if (Global.Instance.Refactoring)
			{
				Global.Instance.Debug = true;
			}
			if (!Global.Instance.Debug && string.IsNullOrEmpty(RegistryManager.Instance.Version))
			{
				MessageBox.Show("BlueStacks not found (Registry)");
				Application.Exit();
			}
			if (Global.Instance.Debug)
			{
				Global.Instance.LogLevelCurrent = LogLevel.L_0;
				LogBase.Log_ToFile = true;
			}
			if (!Global.Instance.Debug)
			{
				titleText = string.Format("{0} ({1}) {2}", "BlueStacks Tweaker 5", Assembly.GetExecutingAssembly().GetName().Version.ToString(3), "beta. Support BlueStacks 2.5.xx - 4.170");
			}
			else
			{
				titleText = string.Format("{0} ({1} {2})", "BlueStacks Tweaker 5", Assembly.GetExecutingAssembly().GetName().Version.ToString(), "Debug");
			}
			if (Global.Instance.Debug)
			{
				try
				{
					Go("Go.Debug", null);
					return;
				}
				catch (Exception e)
				{
					Logs.E("GO", e);
					return;
				}
			}
			Go("Go", null);
		}

		private void Go(object sender, EventArgs e)
		{
			Logs.D(S.Action.DEBUG, "Stage 01");
			InitializeComponent();
			try
			{
				Point location = BSTweakerReg.ReadStartPosition();
				if (location.X >= -MinimumSize.Width / 2 && location.Y >= -MinimumSize.Height / 2 && location.X + MinimumSize.Width / 2 < Screen.PrimaryScreen.Bounds.Width && location.Y + MinimumSize.Height / 2 < Screen.PrimaryScreen.Bounds.Height)
				{
					base.Location = location;
				}
			}
			catch
			{
			}
			BackColor = SystemColors.Window;
			foreach (TabPage tabPage in tabControlMain.TabPages)
			{
				tabPage.BackColor = BackColor;
			}
			Text = titleText ?? "";
			if (Global.Instance.Refactoring)
			{
				buttonFree2.Visible = true;
				this.button3.Visible = true;
				buttonFree.Visible = true;
				button1.Visible = true;
			}
			Logs.D(S.Action.DEBUG, "Stage 05");
			Timer timer = new Timer();
			timer.Enabled = true;
			timer.Interval = 1000;
			timer.Tick += TimerInfo_Tick;
			timerAdb = new Timer
			{
				Enabled = true,
				Interval = 500
			};
			timerAdb.Tick += TimerAdb_Tick;
			Logs.D(S.Action.DEBUG, "Stage 06");
			string version = RegistryManager.Instance.Version;
			Global.Instance.BlueStacks4Pre = version.StartsWith("4.20") | version.StartsWith("4.30") | version.StartsWith("4.31") | version.StartsWith("4.32") | version.StartsWith("4.40") | version.StartsWith("4.50") | version.StartsWith("4.60") | version.StartsWith("4.70") | version.StartsWith("4.80") | version.StartsWith("4.90") | version.StartsWith("4.100") | version.StartsWith("4.110") | version.StartsWith("4.120") | version.StartsWith("4.130") | version.StartsWith("4.140") | version.StartsWith("4.150") | version.StartsWith("4.160") | version.StartsWith("4.170");
			Global.Instance.BlueStacks3N = version.StartsWith("4.");
			Global.Instance.BlueStacks35 = version.StartsWith("2.60") | version.StartsWith("2.56") | version.StartsWith("2.55") | version.StartsWith("2.54") | version.StartsWith("2.52") | version.StartsWith("2.50") | Global.Instance.BlueStacks3N;
			Global.Instance.BlueStacks3 = version.StartsWith("2.10") | Global.Instance.BlueStacks35 | Global.Instance.BlueStacks3N;
			Logs.D(S.Action.DEBUG, "Stage 07");
			bool flag = version.StartsWith("2.5.") | version.StartsWith("2.6.") | version.StartsWith("2.7.") | version.StartsWith("2.10.") | version.StartsWith("2.50.") | version.StartsWith("2.52") | version.StartsWith("2.54") | version.StartsWith("2.55") | version.StartsWith("2.56") | version.StartsWith("2.60") | version.StartsWith("4.2.") | version.StartsWith("4.3.") | version.StartsWith("4.5.") | Global.Instance.BlueStacks4Pre;
			if (version.StartsWith("4.3"))
			{
				string[] array = version.Split('.');
				if (array.Length > 2)
				{
					int result;
					int.TryParse(array[2], out result);
					if (result > 56)
					{
						Global.Instance.BlueStacksAdbLocked = true;
					}
				}
			}
			if (RegistryManager.Oem == Oems["BlueStacks 64-bit"])
			{
				Global.Instance.BlueStacks64 = true;
			}
			if (RegistryManager.Oem == Oems["BlueStacks CN"])
			{
				tabControlMain.Controls.Remove(tabPageHelpers);
				tabControlMain.Controls.Remove(tabPageRoot);
				tabControlMain.Controls.Remove(tabPageOem);
			}
			if (version.StartsWith("4.4") | version.StartsWith("4.5"))
			{
				Global.Instance.BlueStacksAdbLocked = true;
				groupBoxFactoryResetWipe.Controls.Remove(labelStopBSForUseUtilsFactoryReset);
				labelNotSupported.Visible = true;
				comboBoxDataSizes.Visible = false;
				buttonWipeDataResize.Visible = false;
				labelHintFactoryReset.Visible = false;
				checkBoxLockFactoryResetWipe.Visible = false;
			}
			bool num = version.StartsWith("4.6") | version.StartsWith("4.7") | version.StartsWith("4.8") | version.StartsWith("4.9") | version.StartsWith("4.100") | version.StartsWith("4.110") | version.StartsWith("4.120") | version.StartsWith("4.130") | version.StartsWith("4.140") | version.StartsWith("4.150");
			if (num)
			{
				Label label = labelGamingEdition;
				Button button = buttonGamingEditionOn;
				label.Visible = button.Visible = buttonGamingEditionOff.Visible = true;
			}
			if (num | version.StartsWith("4.160") | version.StartsWith("4.170"))
			{
				Global.Instance.BlueStacksAdbLocked = true;
			}
			if (version.StartsWith("2.60"))
			{
				Global.Instance.BlueStacksAdb35Locked = true;
			}
			if (!flag)
			{
				labelNotSupport.Visible = true;
				Global.Instance.BlueStacks4Pre = true;
				Global.Instance.BlueStacksAdbLocked = true;
			}
			Global.Instance.IsSystemGuidExist = Info.IsSystemGuidExist;
			Logs.D(S.Action.DEBUG, "Stage 08");
			OnLoadInitialize(this, new EventArgs());
			Logs.D(S.Action.DEBUG, "Stage 09");
			Language.Load(BSTweakerReg.ReadLanguage());
			Logs.D(S.Action.DEBUG, "Stage 10");
			toolStripDropDownButtonLng.Click += ToolStripDropDownButtonLng_Click;
			comboBoxOems.DataSource = bsMultis;
			comboBoxOems.DisplayMember = "Name";
			comboBoxOems.ValueMember = "";
			comboBoxOems.SelectedIndex = bsMultis.IndexOf(new BsMulti("", RegistryManager.Oem));
			P.DIR.Tweaker.Phones = (version.StartsWith("4.") ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones", "7.1") : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones", "4.4"));
			if (Global.Instance.BlueStacks4Pre)
			{
				groupBoxExperimental.Visible = true;
				groupBoxGUIDCalculated.Visible = false;
			}
			if (Global.Instance.BlueStacks3N)
			{
				checkedListBoxCompress.Items.RemoveAt(2);
				comboBoxSDCardSizes.Visible = false;
				buttonWipeSDCardResize.Visible = false;
			}
			if (Global.Instance.BlueStacks35)
			{
				labelRemoveAppCenter.Visible = false;
				buttonFindPatchMyAppsOnly.Visible = false;
				panelOem1.Visible = false;
				panelOem2.Left = 1;
				panelOem3.Visible = true;
				checkBoxIsWallpaperChangeAllowed.Left = 163;
				checkBoxIsWallpaperTempHack.Left = 163;
			}
			if (Global.Instance.BlueStacks3)
			{
				dataGridViewProfiles.Visible = false;
				Button button2 = buttonProfileLoad;
				Button button3 = buttonProfileSaveUpdate;
				Button button4 = buttonProfileCreate;
				button2.Visible = button3.Visible = button4.Visible = buttonProfileDelete.Visible = false;
			}
			if (version.StartsWith("4.3"))
			{
				Label label2 = labelXposedPatch;
				Button button5 = buttonXposedPatch;
				label2.Visible = button5.Visible = buttonXposedUnPatch.Visible = true;
			}
			string radioIndex = BSTweakerReg.ReadCheckUpdateTimer();
			SetRadioIndex(radioIndex);
			Logs.D(S.Action.DEBUG, "Stage END");
			LoadEnd(sender, e);
		}

		private void SetRadioIndex(string index)
		{
			foreach (Control control in groupBoxRadioAutoCheck.Controls)
			{
				if (control is RadioButton)
				{
					((RadioButton)control).Checked = ((RadioButton)control).Tag.ToString() == index;
				}
			}
		}

		public void OnLoadInitialize(object sender, EventArgs e)
		{
			tabControlMain_SelectedIndexChanged(sender, e);
			gFormFolderFileDialog = new FormFolderFileDialog();
			gFormProgress = new FormProgress();
			new Language(this);
		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			Language.Save("English.xml");
		}

		private async void checkBoxWriteToFile_CheckedChanged(object sender, EventArgs e)
		{
			if (checkBoxWriteToFile.Checked)
			{
				Global.Instance.Debug = true;
				Global.Instance.LogLevelCurrent = LogLevel.L_0;
				LogBase.Log_ToFile = true;
				Global.Instance.WorkerSummaryInfoBusy = true;
				await Task.Factory.StartNew(() =>
				{
					try
					{
						StringBuilder stringBuilder = new StringBuilder();
						object obj = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem").Get().Cast<ManagementObject>().Select((ManagementObject x) => x.GetPropertyValue("Caption"))
							.FirstOrDefault();
						obj = ((obj != null) ? obj.ToString() : "Unknown");
						obj = ((obj != null) ? obj.ToString() : null) + (Environment.Is64BitOperatingSystem ? " x64" : " x86");
						string obj2 = ((obj != null) ? obj.ToString() : null);
						OperatingSystem oSVersion = Environment.OSVersion;
						obj = obj2 + " " + ((oSVersion != null) ? oSVersion.ToString() : null);
						stringBuilder.AppendLine("WindowsVersion: " + ((obj != null) ? obj.ToString() : null));
						stringBuilder.AppendLine("NET Version: " + Environment.Version.ToString());
						stringBuilder.AppendLine("Version: " + Assembly.GetExecutingAssembly().GetName().Version.ToString());
						stringBuilder.AppendLine("IsProcessElevated: " + IsElevated.ToString());
						stringBuilder.AppendLine("Environment: " + AppDomain.CurrentDomain.BaseDirectory);
						stringBuilder.AppendLine("Phones db exist: " + File.Exists(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.MDB.Phones)).ToString());
						stringBuilder.AppendLine("Utils exist: " + Directory.Exists(P.DIR.Tweaker.Utils).ToString());
						stringBuilder.AppendLine("suX86 exist: " + File.Exists(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86)).ToString());
						stringBuilder.AppendLine("HdPlusDevicesState: " + BsGUID.HdPlusDevicesStateChecker.ToString());
						stringBuilder.AppendLine("HdCommonState: " + BsGUID.HdCommonStateChecker.ToString());
						stringBuilder.AppendLine("RootState: " + Info.IsRootUnlocked.ToString());
						stringBuilder.AppendLine("PremiumState: " + Helpers.GetPremiumState().ToString());
						stringBuilder.AppendLine("PromoState: " + Helpers.GetPromoState().ToString());
						stringBuilder.AppendLine("ThemeState: " + Helpers.GetThemeState().ToString());
						string guid = Info.Guid;
						stringBuilder.AppendLine("GUID: " + guid);
						stringBuilder.AppendLine("IMEI: " + Info.GetIMEI(guid));
						stringBuilder.AppendLine("AndroidID: " + Info.GetAndroidID(guid));
						stringBuilder.AppendLine("WiFiMAC: " + Info.GetWiFiMAC(guid));
						foreach (bBsStaticInfo bsStaticInfo in bBsStaticInfo.GetBsStaticInfoList())
						{
							stringBuilder.AppendLine(bsStaticInfo.ToString());
						}
						Logs.L_3(S.Action.INFO + "\r\n", stringBuilder.ToString());
						this.InvokeEx(async () =>
						{
							await TabSettings.Instance.TabPageSettings_Enter(sender, e);
							await TabConfig.Instance.TabPageConfig_Enter(sender, e);
							await TabUtils.Instance.TabPageUtils_Enter(sender, e);
							await TabFileCommander.Instance.TabPageFileCommander_Enter(sender, e);
							Global.Instance.WorkerSummaryInfoBusy = false;
							Logs.L_3(S.Action.INFO, "Get Info", true);
						});
					}
					catch (Exception e2)
					{
						Logs.E(S.Action.INFO, e2);
						Global.Instance.WorkerSummaryInfoBusy = false;
					}
				});
			}
			else
			{
				Global.Instance.LogLevelCurrent = LogLevel.L_4;
				LogBase.Log_ToFile = false;
			}
		}

		private void ToolStripDropDownButtonLng_Click(object sender, EventArgs e)
		{
			toolStripDropDownButtonLng.DropDownItems.Clear();
			new Language(this);
		}

		public void DataGridViewSettings(DataGridView dgv)
		{
			dgv.AllowUserToAddRows = false;
			dgv.AllowUserToDeleteRows = false;
			dgv.AllowUserToResizeColumns = false;
			dgv.AllowUserToResizeRows = false;
			dgv.AutoGenerateColumns = false;
			dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgv.BorderStyle = BorderStyle.None;
			dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
			dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgv.ColumnHeadersVisible = false;
			dgv.Dock = DockStyle.Fill;
			dgv.GridColor = BackColor;
			dgv.MultiSelect = false;
			dgv.ReadOnly = true;
			dgv.RowHeadersVisible = false;
			dgv.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			dgv.ScrollBars = ScrollBars.Vertical;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgv.BackgroundColor = BackColor;
			dgv.DefaultCellStyle.BackColor = BackColor;
		}

		public void DataGridView_SelectionChanged(object sender, EventArgs e)
		{
			(sender as DataGridView).ClearSelection();
		}

		private void buttonHowTo_Click(object sender, EventArgs e)
		{
			Process.Start(S.Link.ChannelYoutube);
		}

		private void toolStripMenuItemFCMakeFolderLeft_TextChanged(object sender, EventArgs e)
		{
			toolStripMenuItemFCMakeFolderRight.Text = (sender as ToolStripMenuItem).Text;
		}

		private void toolStripMenuItemFCDeleteLeft_TextChanged(object sender, EventArgs e)
		{
			toolStripMenuItemFCDeleteRight.Text = (sender as ToolStripMenuItem).Text;
		}

		private void MainForm_Shown(object sender, EventArgs e)
		{
			IsShown = true;
			checkBoxWriteToFile.Checked = Global.Instance.Debug;
			if (Global.Instance.AutoCheck > 0)
			{
				int num = 0;
				DateTime dateTime = BSTweakerReg.ReadLastCheckUpdate();
				switch (Global.Instance.AutoCheck)
				{
				case 0:
					num = 0;
					break;
				case 1:
					num = 1;
					break;
				default:
					num = 7;
					break;
				case 3:
					num = 30;
					break;
				}
				if (num > 0 && (DateTime.UtcNow - dateTime).Days >= num)
				{
					TabAbout.Instance.ButtonCheckUpd_Click(5000);
				}
			}
			Global.Instance.UpdateEventDataStatus(sender);
			if (!Global.Instance.Debug)
			{
				Global.Instance.Sw.Stop();
			}
		}

		private void buttonPatchFrontend_Click(object sender, EventArgs e)
		{
			BsGUID.HdFrontendUserControlPatch();
		}

		private void buttonDataVdiPatchBuildProp_Click(object sender, EventArgs e)
		{
			BsGUID.DataVdiPatchBuildProp(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, P.FILE.Build_prop), 0L);
		}

		private void buttonDisableLogRotator_Click(object sender, EventArgs e)
		{
			bool flag = Convert.ToBoolean((sender as Button).Tag);
			string startType = (flag ? "disabled" : "auto");
			Bs.ForceKillAll();
			BsServices.ServiceStartType(NameOfService.BstHdLogRotatorSvc, startType);
			TabUtils.Instance.ButtonDisableLogRotator(flag);
		}

		private void checkBoxOnOff_CheckedChanged(object sender, EventArgs e)
		{
			TabOem.Instance.CheckBoxOnOff_CheckedChanged(sender, e);
		}

		private void checkBoxOnOff_Click(object sender, EventArgs e)
		{
			TabOem.Instance.CheckBoxOnOff_Click(sender, e);
		}

		private void toolStripStatusLabel4PDA_Click(object sender, EventArgs e)
		{
			Process.Start(S.Link.Pda);
		}

		private void buttonProfileDelete_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.ButtonProfileDelete_Click(sender, e);
		}

		private void labelDisableLogRotatorSvc_Click(object sender, EventArgs e)
		{
		}

		private void checkBoxLogRotator_Click(object sender, EventArgs e)
		{
			TabUtils.Instance.CheckBoxLogRotator_Click(sender, e);
		}

		private void buttonCheckUpd_Click(object sender, EventArgs e)
		{
			TabAbout.Instance.ButtonCheckUpd_Click(0);
		}

		internal static string GetUrlWithParams(string url)
		{
			string text = "bgp";
			string clientVersion = Info.ClientVersion;
			string text2 = "2.50.53.8324";
			string userGUID = Info.UserGUID;
			string text3 = "en-US";
			string text4 = "";
			url += "?oem=";
			url += text;
			url += "&prod_ver=";
			url += clientVersion;
			url += "&eng_ver=";
			url += text2;
			url += "&guid=";
			url += userGUID;
			url += "&locale=";
			url += text3;
			if (!string.IsNullOrEmpty(text4))
			{
				url += "&partner=";
			}
			url += text4;
			return url;
		}

		public static string DecryptString(string decryptString)
		{
			string userGUID = Info.UserGUID;
			decryptString = decryptString.Replace(" ", "+");
			byte[] array = Convert.FromBase64String(decryptString);
			using (Aes aes = Aes.Create())
			{
				Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(userGUID, new byte[13]
				{
					73, 118, 97, 110, 32, 77, 101, 100, 118, 101,
					100, 101, 118
				});
				aes.Key = rfc2898DeriveBytes.GetBytes(32);
				aes.IV = rfc2898DeriveBytes.GetBytes(16);
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
					{
						cryptoStream.Write(array, 0, array.Length);
						cryptoStream.Close();
					}
					decryptString = Encoding.Unicode.GetString(memoryStream.ToArray());
					return decryptString;
				}
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
		}

		private void Vbox_Run_ProgressChanged(object sender, ProgressInfoVboxEventArgs progressInfo)
		{
			this.InvokeEx(() =>
			{
				gFormProgress.customProgressBarTransfer.Value = progressInfo.Percent;
			});
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				new Http(string.Format("http://127.0.0.1:{0}/checkADBStatus", Global.Instance.CurrentInstance.BstAndroidPort)).Get();
			});
		}

		private void Gz_WorkCompleted(bool obj)
		{
			Logs.L_5("Unzipping. Ready", obj);
		}

		private void Gz_ProgressInfo(long Progress)
		{
			Logs.L_5("Unzipping. Progress", Progress, true);
		}

		private void buttonGoogleSignin_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonGoogleSignin_Click(sender, e);
		}

		private void toolStripStatusLabelXDA_Click(object sender, EventArgs e)
		{
			Process.Start(S.Link.Xda);
		}

		private void buttonFindPatchMyAppsOnly_Click(object sender, EventArgs e)
		{
			Process.Start(S.Link.OnlyMyAppsTab);
		}

		private void comboBoxInstance_SelectedIndexChanged(object sender, EventArgs e)
		{
			Instance instance = comboBoxInstance.SelectedValue as Instance;
			Global.Instance.CurrentInstance = instance;
			AdbTcp.Instance.Device = instance.BstEmulatorNameTcp;
			BSTweakerReg.BlueStacksAndroid = instance.Name;
			if (instance.Name == "Android")
			{
				Text = titleText;
			}
			else
			{
				Text = titleText + " // " + instance.Name;
			}
			if (IsShown)
			{
				FillChildForVdi(checkBoxWithChild.Checked);
			}
		}

		private async void FillChildForVdi(bool IsNeedChild)
		{
			Global.Instance.WorkerBusy = true;
			Task task = new Task(() =>
			{
				if (IsNeedChild)
				{
					Global.Instance.ChildsRoot = VirtualBox.GetChildForVdi(Info.RootVdi);
					Global.Instance.ChildsData = VirtualBox.GetChildForVdi(Info.DataVdi);
					if (!Global.Instance.BlueStacks3N)
					{
						Global.Instance.ChildsSDCard = VirtualBox.GetChildForVdi(Info.SDCardVdi);
					}
				}
				else
				{
					Global.Instance.ChildsRoot = new List<Child>();
					Global.Instance.ChildsData = new List<Child>();
					Global.Instance.ChildsSDCard = new List<Child>();
				}
			});
			task.Start();
			await task.ContinueWith(r =>
			{
				Global.Instance.WorkerBusy = false;
				this.InvokeEx(async () =>
				{
					if (tabControlMain.SelectedTab == tabPageUtils)
					{
						await TabUtils.Instance.TabPageUtils_Enter(new object(), new EventArgs());
					}
				});
			});
		}

		private void dataGridViewDiskSize_Scroll(object sender, ScrollEventArgs e)
		{
			dataGridViewDiskSize.Focus();
		}

		private void buttonWipeData_Click(object sender, EventArgs e)
		{
			TabUtils.Instance.buttonWipeData_Click(sender, e);
		}

		private void buttonWipeSDCard_Click(object sender, EventArgs e)
		{
			TabUtils.Instance.buttonWipeSDCard_Click(sender, e);
		}

		private void toolStripDropDownButton1_Click(object sender, EventArgs e)
		{
		}

		private void buttonWipeSDCardResize_Click(object sender, EventArgs e)
		{
			TabUtils.Instance.buttonWipeSDCardResize_Click(sender, e);
		}

		private void buttonWipeDataResize_Click(object sender, EventArgs e)
		{
			TabUtils.Instance.buttonWipeDataResize_Click(sender, e);
		}

		private void radioButton_CheckedChanged(object sender, EventArgs e)
		{
			Global.Instance.AutoCheck = Convert.ToInt32((sender as RadioButton).Tag);
			if (IsShown)
			{
				BSTweakerReg.WriteCheckUpdateTimer(Global.Instance.AutoCheck.ToString());
			}
		}

		private void buttonPremiumPatch_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonPremiumPatch_Click(sender, e);
		}

		private void buttonPromo_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonPromo_Click(sender, e);
		}

		private void buttonThemePatch_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonThemePatch_Click(sender, e);
		}

		private void buttonUpdateInstance_Click(object sender, EventArgs e)
		{
			int selectedIndex = comboBoxInstance.SelectedIndex;
			comboBoxInstance.DataSource = Instance.GetList();
			if (comboBoxInstance.Items.Count > selectedIndex)
			{
				comboBoxInstance.SelectedIndex = selectedIndex;
			}
		}

		private void dataGridViewFCRight_DragEnter(object sender, DragEventArgs e)
		{
			if (Global.Instance.IsAdbConnected && e.Data.GetDataPresent(DataFormats.FileDrop, false))
			{
				e.Effect = DragDropEffects.Copy;
			}
		}

		private void dataGridViewFCRight_DragDrop(object sender, DragEventArgs e)
		{
			if (!Global.Instance.IsAdbConnected)
			{
				return;
			}
			try
			{
				List<FileInfoEx_Windows> list = new List<FileInfoEx_Windows>();
				string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
				foreach (string text in array)
				{
					FileAttributes attributes = File.GetAttributes(text);
					if (attributes.HasFlag(FileAttributes.Directory))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						if (directoryInfo.Root.ToString() != Path.GetPathRoot(TabFileCommander.Instance.CurrentPathFCLeft.FullName))
						{
							Logs.L_5(S.Action.Error, string.Format("Copying from {0} is not supported!", directoryInfo.Root));
							break;
						}
						FileInfoEx_Windows item = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.Folder, directoryInfo.FullName)
						{
							Length = -1L
						};
						list.Add(item);
					}
					else
					{
						FileInfo fileInfo = new FileInfo(text);
						if (Path.GetPathRoot(fileInfo.FullName) != Path.GetPathRoot(TabFileCommander.Instance.CurrentPathFCLeft.FullName))
						{
							Logs.L_5(S.Action.Error, "Copying from " + Path.GetPathRoot(fileInfo.FullName) + " is not supported!");
							break;
						}
						FileInfoEx_Windows item2 = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.File, fileInfo.FullName)
						{
							Length = fileInfo.Length
						};
						list.Add(item2);
					}
				}
				TabFileCommander.Instance.FCCopyLeft(list);
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.Copy, e2);
			}
		}

		private void comboBoxDataSizes_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void checkBoxWithChild_Click(object sender, EventArgs e)
		{
			comboBoxInstance_SelectedIndexChanged(sender, e);
		}

		private void buttonFree_Click(object sender, EventArgs e)
		{
		}

		private void labelPhoneDeviceModel_Click(object sender, EventArgs e)
		{
		}

		private void buttonFree2_Click(object sender, EventArgs e)
		{
		}

		private void statusStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
		}

		private void toolStripStatusLabelBSTweaker_Click(object sender, EventArgs e)
		{
			Process.Start(S.Link.BSTweaker);
		}

		private void buttonXposedPatch_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonXposedPatch_Click(sender, e);
		}

		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				Point location = base.Location;
				if (location.X >= -MinimumSize.Width / 2 && location.Y >= -MinimumSize.Height / 2 && location.X + MinimumSize.Width / 2 < Screen.PrimaryScreen.Bounds.Width && location.Y + MinimumSize.Height / 2 < Screen.PrimaryScreen.Bounds.Height)
				{
					BSTweakerReg.WriteStartPosition(location);
				}
			}
			catch
			{
			}
			BSTweakerReg.WriteLastDirectoryLeft(TabFileCommander.Instance.CurrentPathFCLeft.FullName);
			BSTweakerReg.WriteLastDirectoryRight(TabFileCommander.Instance.CurrentPathFCRight.FullName);
		}

		private void comboBoxOems_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (IsShown && RegistryManager.Oem != (comboBoxOems.SelectedValue as BsMulti).Oem)
			{
				BSTweakerReg.WriteOem((comboBoxOems.SelectedValue as BsMulti).Oem);
				RestartMeSmartly();
			}
		}

		private void RestartMeSmartly()
		{
			Application.ApplicationExit += BeforeExiting;
			Application.Exit();
		}

		private void BeforeExiting(object sender, EventArgs args)
		{
			Application.Restart();
		}

		private void buttonForceKillBS_Click(object sender, EventArgs e)
		{
			TabMain.Instance.ButtonForceKillBS_Click(sender, e);
		}

		private void buttonFullStopBS_Click(object sender, EventArgs e)
		{
			TabMain.Instance.ButtonFullStopBS_Click(sender, e);
		}

		private void buttonStartBS_Click(object sender, EventArgs e)
		{
			TabMain.Instance.ButtonStartBS_Click(sender, e);
		}

		private void buttonStopBS_Click(object sender, EventArgs e)
		{
			TabMain.Instance.ButtonStopBS_Click(sender, e);
		}

		private void buttonPatchGUID_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonPatchGUID_Click(sender, e);
		}

		private void buttonUnpatchGUID_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonPatchGUID_Click(sender, e);
		}

		private void buttonGUIDRandom_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonGUIDRandom_Click(sender, e);
		}

		private void buttonGUIDApply_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonGUIDApply_Click(sender, e);
		}

		private void buttonOpenPhones_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonOpenPhones_Click(sender, e);
		}

		private void buttonPhoneApply_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonPhoneApply_Click(sender, e);
		}

		private void buttonGoogleAdvIDRead_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonGoogleAdvIDRead_Click(sender, e);
		}

		private void buttonGoogleAdvIDChange_Click(object sender, EventArgs e)
		{
			TabSettings.Instance.ButtonGoogleAdvIDChange_Click(sender, e);
		}

		private void buttonResolutionApply_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.ButtonResolutionApply_Click(sender, e);
		}

		private void buttonDPIApply_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.ButtonDPIApply_Click(sender, e);
		}

		private void buttonRAMApply_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.ButtonRAMApply_Click(sender, e);
		}

		private void buttonApplyManualSettings_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.buttonManualSettingsApply_Click(sender, e);
		}

		private void buttonManualSettingsRead_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.buttonManualSettingsRead_Click(sender, e);
		}

		private void buttonManualSettingsRandom_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.buttonManualSettingsRandom_Click(sender, e);
		}

		private void buttonManualSettingsPatch_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.buttonManualSettingsPatch_Click(sender, e);
		}

		private void buttonManualSettingsUnPatch_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.buttonManualSettingsUnPatch_Click(sender, e);
		}

		private void buttonProfileCreate_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.ButtonProfileCreate_Click(sender, e);
		}

		private void buttonProfileLoad_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.ButtonProfileLoad_Click(sender, e);
		}

		private void buttonProfileSaveUpdate_Click(object sender, EventArgs e)
		{
			TabConfig.Instance.ButtonProfileSaveUpdate_Click(sender, e);
		}

		private void buttonGamingEdition_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonGamingEdition_Click(sender, e);
		}

		private void buttonShell_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.ButtonShell_Click(sender, e);
		}

		private void buttonPreinstalledShortcutsRemove_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonPreinstalledShortcuts_Click(sender, e);
		}

		private void buttonPreinstalledShortcutsRestore_Click(object sender, EventArgs e)
		{
			TabHelpers.Instance.ButtonPreinstalledShortcuts_Click(sender, e);
		}

		private void buttonRootOnOff_Click(object sender, EventArgs e)
		{
			TabRoot.Instance.ButtonRoot_Click(sender, e);
		}

		private void buttonRootLockOnOff_Click(object sender, EventArgs e)
		{
			TabRoot.Instance.ButtonRootLock_Click(sender, e);
		}

		private void buttonInstallSuperSu_Click(object sender, EventArgs e)
		{
			TabRoot.Instance.buttonInstallSuperSu_Click(sender, e);
		}

		private void buttonOpenSuperSu_Click(object sender, EventArgs e)
		{
			TabRoot.Instance.buttonOpenSuperSu_Click(sender, e);
		}

		private void buttonSuperSuUpdateBinary_Click(object sender, EventArgs e)
		{
			TabRoot.Instance.ButtonSuperSuUpdateBinary_Click(sender, e);
		}

		private void buttonRootReconnect_Click(object sender, EventArgs e)
		{
			TabRoot.Instance.buttonRootReconnect_Click(sender, e);
		}

		private void buttonFCUpLeft_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.FCUpLeft(sender, e);
		}

		private void buttonFCUpRight_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.FCUpRight(sender, e);
		}

		private void buttonFCUpdateLeft_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.FillFCLeft(sender, e);
		}

		private void buttonFCUpdateRight_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.FillFCRight(sender, e);
		}

		private void buttonFCCopyRight_Click(object sender, EventArgs e)
		{
			List<FileInfoEx_Android> list = new List<FileInfoEx_Android>();
			foreach (DataGridViewRow selectedRow in dataGridViewFCRight.SelectedRows)
			{
				list.Add(selectedRow.DataBoundItem as FileInfoEx_Android);
			}
			TabFileCommander.Instance.FCCopyRight(list);
		}

		private void buttonFCCopyLeft_Click(object sender, EventArgs e)
		{
			List<FileInfoEx_Windows> list = new List<FileInfoEx_Windows>();
			foreach (DataGridViewRow selectedRow in dataGridViewFCLeft.SelectedRows)
			{
				list.Add(selectedRow.DataBoundItem as FileInfoEx_Windows);
			}
			TabFileCommander.Instance.FCCopyLeft(list);
		}

		private void toolStripMenuItemFCDelete_Click(object sender, EventArgs e)
		{
			bool leftRight = (sender as ToolStripMenuItem).GetCurrentParent().Tag.ToString() == "Left";
			TabFileCommander.Instance.FCDelete(leftRight);
		}

		private void toolStripMenuItemFCMakeFolder_Click(object sender, EventArgs e)
		{
			bool leftRight = (sender as ToolStripMenuItem).GetCurrentParent().Tag.ToString() == "Left";
			TabFileCommander.Instance.FCCreateFolder(leftRight);
		}

		private void toolStripMenuItemFCChown_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.FCChown();
		}

		private void toolStripMenuItemFCRename_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.FCRename();
		}

		private void toolStripMenuItemFCChmod_Click(object sender, EventArgs e)
		{
			TabFileCommander.Instance.FCChmod();
		}

		private void buttonUtilsCompressFull_Click(object sender, EventArgs e)
		{
			TabUtils.Instance.buttonUtilsCompressFull(sender, e);
		}

		private void buttonOpenFolderBS_Click(object sender, EventArgs e)
		{
			TabUtils.Instance.buttonOpenFolderBS(sender, e);
		}

		private void TimerInfo_Tick(object sender, EventArgs e)
		{
			if (!Global.Instance.WorkerTimer.IsBusy)
			{
				Global.Instance.WorkerTimer = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Instance.WorkerTimer.DoWork += WorkerTimer_DoWork;
				Global.Instance.WorkerTimer.RunWorkerCompleted += WorkerTimer_RunWorkerCompleted;
				Global.Instance.WorkerTimer.RunWorkerAsync();
			}
		}

		private void WorkerTimer_DoWork(object sender, DoWorkEventArgs e)
		{
			Global.Instance.IsBlueStacksRunningUpdateStatus();
		}

		private void WorkerTimer_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			Global.Instance.BsServicesBindingList.Reload(Global.Instance.BsServicesList);
			if (tabControlMain.SelectedTab == tabPageMain)
			{
				Global.Instance.BsDataSizeList.DataSource = Info.GetBsDiskInfoList();
			}
			if (!Global.Instance.Refactoring)
			{
				Global.Instance.UpdateEventDataStatus(sender);
			}
		}

		private void TimerAdb_Tick(object sender, EventArgs e)
		{
			if (Global.Instance.IsBlueStacksRunning && Global.Instance.DoAdbCheck)
			{
				if (!Global.Instance.WorkerAdb.IsBusy)
				{
					Global.Instance.WorkerAdb = new BackgroundWorker
					{
						WorkerSupportsCancellation = true,
						WorkerReportsProgress = true
					};
					Global.Instance.WorkerAdb.DoWork += WorkerAdb_DoWork;
					Global.Instance.WorkerAdb.RunWorkerCompleted += WorkerAdb_RunWorkerCompleted;
					Global.Instance.WorkerAdb.RunWorkerAsync();
				}
			}
			else
			{
				Global.Instance.IsAdbConnected = false;
			}
		}

		private void WorkerAdb_DoWork(object sender, DoWorkEventArgs e)
		{
			AdbTcp.AdbState adbState = AdbTcp.Instance.GetState();
			Global.Instance.IsAdbConnected = adbState == AdbTcp.AdbState.device;
			if (!Global.Instance.IsAdbConnected)
			{
				AdbTcp.Instance.Kill_Server();
				AdbTcp.Instance.Start_ADB_Server(Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.Hd_Adb));
				AdbTcp.Instance.Devices();
				AdbTcp.Instance.Connect(AdbTcp.Instance.Device);
			}
			if (!Global.Instance.DoAdbCheck)
			{
				AdbTcp.Instance.Kill_Server();
			}
		}

		private void WorkerAdb_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
		}

		private void Global_EventDataChanged(object sender, EventData e)
		{
			if (Global.Instance.Refactoring)
			{
				string[] obj = new string[6] { "Event ", null, null, null, null, null };
				int num = ++i;
				obj[1] = num.ToString();
				obj[2] = " Sender:";
				object obj2 = sender;
				obj[3] = ((obj2 != null) ? obj2.ToString() : null);
				obj[4] = " ";
				obj[5] = DateTime.UtcNow.ToString();
				Console.WriteLine(string.Concat(obj));
			}
			this.InvokeEx(() =>
			{
				tabControlMain.Enabled = !Global.Instance.WorkerBusy && !Global.Instance.WorkerSummaryInfoBusy;
				labelBlueStacksRunning.Text = Lng.BS_RUNNING;
				pictureBoxBlueStacksRunning.Image = (Global.Instance.IsBlueStacksRunning ? Resources.GreenSphere : Resources.RedSphere);
				labelAdbStatus.Text = Lng.ADB_CONNECTED;
				pictureBoxAdbStatus.Image = (Global.Instance.IsAdbConnected ? Resources.GreenSphere : Resources.RedSphere);
				if (tabControlMain.SelectedTab == tabPageMain)
				{
					buttonStopBS.Enabled = Global.Instance.IsBlueStacksRunning;
					buttonFullStopBS.Enabled = Global.Instance.IsBlueStacksRunning;
				}
				if (tabControlMain.SelectedTab == tabPageSettings)
				{
					buttonPatchGUID.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.hHdUUIDState == BsGUID.HdUUIDState.NotPatched;
					buttonUnpatchGUID.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.hHdUUIDState == BsGUID.HdUUIDState.Patched;
					buttonGUIDRandom.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.hHdUUIDState == BsGUID.HdUUIDState.Patched;
					buttonGUIDApply.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.hHdUUIDState == BsGUID.HdUUIDState.Patched && maskedTextBoxGUID_Data.MaskFull;
					maskedTextBoxGUID_Data.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.hHdUUIDState == BsGUID.HdUUIDState.Patched;
					buttonPhoneApply.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
					Button button = buttonGoogleAdvIDRead;
					button.Enabled = buttonGoogleAdvIDChange.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
					labelStopBSForUseGUID.Visible = Global.Instance.IsBlueStacksRunning;
					labelStartBSForUsePhone.Visible = !Global.Instance.IsAdbConnected;
				}
				if (tabControlMain.SelectedTab == tabPageConfig)
				{
					panelManualSettings.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
					Button button2 = buttonDPIApply;
					button2.Enabled = buttonResolutionApply.Enabled = !Global.Instance.IsBlueStacksRunning;
					buttonRAMApply.Enabled = !Global.Instance.IsBlueStacksRunning;
					if (!Global.Instance.BlueStacks3)
					{
						dataGridViewProfiles.Enabled = ((dataGridViewProfiles.RowCount > 0) ? true : false);
						buttonProfileLoad.Enabled = dataGridViewProfiles.RowCount > 0 && !Global.Instance.IsBlueStacksRunning;
						buttonProfileCreate.Enabled = dataGridViewProfiles.RowCount > 0 && !Global.Instance.IsBlueStacksRunning;
						buttonProfileSaveUpdate.Text = ((dataGridViewProfiles.RowCount > 0) ? Lng.UPDATE_PROFILE : Lng.ENABLE_PROFILE);
					}
					labelStopBSForUseResolution.Visible = Global.Instance.IsBlueStacksRunning;
					labelStartBSForUseManualSettings.Visible = !Global.Instance.IsAdbConnected;
				}
				if (tabControlMain.SelectedTab == tabPageRoot)
				{
					if (Global.Instance.BlueStacks35 | Global.Instance.BlueStacks3N)
					{
						bool flag3 = Info.IsRootUnlocked == RootState.Unlocked;
						buttonRootUnlock.Visible = !flag3;
						buttonRootUnlock.Enabled = !Global.Instance.IsBlueStacksRunning && !flag3;
						buttonRootLock.Enabled = !Global.Instance.IsBlueStacksRunning && flag3;
						Button button3 = buttonRootOn;
						button3.Enabled = buttonRootOff.Enabled = flag3 && Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
						buttonSuperSuUpdateBinary.Visible = !Global.Instance.BlueStacks64;
						buttonSuperSuUpdateBinary.Enabled = flag3 && Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
						labelStopBSForUseRoot.Visible = Global.Instance.IsBlueStacksRunning && buttonRootUnlock.Visible;
					}
					else
					{
						buttonRootUnlock.Enabled = !Global.Instance.IsBlueStacksRunning;
						Button button4 = buttonRootOn;
						button4.Enabled = buttonRootOff.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
					}
					buttonInstallSuperSu.Enabled = buttonRootOn.Enabled;
					labelStartBSForUseRoot.Visible = !Global.Instance.IsAdbConnected;
				}
				if (tabControlMain.SelectedTab == tabPageUtils)
				{
					buttonUtilsCompressFull.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected && checkedListBoxCompress.CheckedIndices.Count > 0;
					labelStartBSForUseUtilsCompress.Visible = !Global.Instance.IsAdbConnected;
					if (labelStopBSForUseUtilsFactoryReset != null)
					{
						labelStopBSForUseUtilsFactoryReset.Visible = Global.Instance.IsBlueStacksRunning;
					}
					buttonWipeDataResize.Enabled = !Global.Instance.IsBlueStacksRunning && !checkBoxLockFactoryResetWipe.Checked && comboBoxDataSizes.Items.Count > 0;
					buttonWipeSDCardResize.Enabled = !Global.Instance.IsBlueStacksRunning && !checkBoxLockFactoryResetWipe.Checked && comboBoxSDCardSizes.Items.Count > 0;
				}
				if (tabControlMain.SelectedTab == tabPageHelpers)
				{
					if (Global.Instance.BlueStacks3)
					{
						buttonPremiumPatchOn.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.PremiumState == PatternStateEnum.NotPatched;
						buttonPremiumPatchOff.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.PremiumState == PatternStateEnum.Patched;
						labelStopBSForUseHelpers.Visible = Global.Instance.IsBlueStacksRunning;
					}
					if (Global.Instance.BlueStacks35 | Global.Instance.BlueStacks3N)
					{
						buttonPromoDisable.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.PromoState == PatternStateEnum.NotPatched;
						buttonPromoEnable.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.PromoState == PatternStateEnum.Patched;
						buttonThemePatchOn.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.ThemeState == PatternStateEnum.NotPatched;
						buttonThemePatchOff.Enabled = !Global.Instance.IsBlueStacksRunning && Global.Instance.ThemeState == PatternStateEnum.Patched;
					}
					Button button5 = buttonXposedPatch;
					bool enabled = (buttonXposedUnPatch.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected);
					button5.Enabled = enabled;
					Button button6 = buttonGoogleSigninRemove;
					enabled = buttonGoogleSigninRestore.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
					button6.Enabled = enabled;
					labelStartBSForUseHelpers.Visible = !Global.Instance.IsAdbConnected;
				}
				if (tabControlMain.SelectedTab == tabPageFileCommander)
				{
					buttonShell.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected;
					buttonFCCopyLeft.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected && dataGridViewFCLeft.RowCount > 0;
					buttonFCCopyRight.Enabled = Global.Instance.IsBlueStacksRunning && Global.Instance.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
					Button button7 = buttonFCUpRight;
					Button button8 = buttonFCUpdateRight;
					bool flag8 = (toolStripMenuItemFCMakeFolderRight.Enabled = Global.Instance.IsAdbConnected);
					bool enabled = (button8.Enabled = flag8);
					button7.Enabled = enabled;
					toolStripMenuItemFavouritesRight.Enabled = Global.Instance.IsAdbConnected;
					toolStripMenuItemFCDeleteLeft.Enabled = dataGridViewFCLeft.RowCount > 0;
					toolStripMenuItemFCDeleteRight.Enabled = Global.Instance.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
					ToolStripMenuItem toolStripMenuItem = toolStripMenuItemFCRenameRight;
					ToolStripMenuItem toolStripMenuItem2 = toolStripMenuItemFCChown;
					flag8 = toolStripMenuItemFCChmod.Enabled = Global.Instance.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
					enabled = toolStripMenuItem2.Enabled = flag8;
					toolStripMenuItem.Enabled = enabled;
				}
				if (tabControlMain.SelectedTab == tabPageOem)
				{
					if (Global.Instance.BlueStacks3 && checkBoxIsWallpaperChangeAllowed.Checked)
					{
						checkBoxIsWallpaperTempHack.Enabled = true;
						checkBoxIsWallpaperTempHack.Checked = Convert.ToBoolean(Info.IsPremium);
					}
					else
					{
						checkBoxIsWallpaperTempHack.Enabled = false;
					}
				}
				if (Global.Instance.Refactoring)
				{
					string[] obj3 = new string[6]
					{
						"Event End",
						i.ToString(),
						" Sender:",
						null,
						null,
						null
					};
					object obj4 = sender;
					obj3[3] = ((obj4 != null) ? obj4.ToString() : null);
					obj3[4] = " ";
					obj3[5] = DateTime.UtcNow.ToString();
					Console.WriteLine(string.Concat(obj3));
				}
			});
		}

		private async void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (tabControlMain.SelectedTab == tabPageMain)
			{
				TabMain.Instance.TabPageMain_Enter(tabPageMain, e);
			}
			else if (tabControlMain.SelectedTab == tabPageSettings)
			{
				await TabSettings.Instance.TabPageSettings_Enter(tabPageSettings, e);
			}
			else if (tabControlMain.SelectedTab == tabPageHelpers)
			{
				TabHelpers.Instance.TabPageHelpers_Enter(tabPageHelpers, e);
			}
			else if (tabControlMain.SelectedTab == tabPageFileCommander)
			{
				await TabFileCommander.Instance.TabPageFileCommander_Enter(tabPageFileCommander, e);
			}
			else if (tabControlMain.SelectedTab == tabPageRoot)
			{
				TabRoot.Instance.TabPageRoot_Enter(tabPageRoot, e);
			}
			else if (tabControlMain.SelectedTab == tabPageConfig)
			{
				await TabConfig.Instance.TabPageConfig_Enter(tabPageConfig, e);
			}
			else if (tabControlMain.SelectedTab == tabPageAbout)
			{
				TabAbout.Instance.TabPageAbout_Enter(tabPageAbout, e);
			}
			else if (tabControlMain.SelectedTab == tabPageUtils)
			{
				await TabUtils.Instance.TabPageUtils_Enter(tabPageUtils, e);
			}
			else if (tabControlMain.SelectedTab == tabPageOem)
			{
				TabOem.Instance.TabPageOem_Enter(tabPageOem, e);
			}
		}

		public void LoadEnd(object sender, EventArgs e)
		{
			Logs.L_3("Ready", Global.Instance.Sw.ElapsedMilliseconds, true);
		}

		public void LoadReady(object sender, EventArgs e)
		{
			Logs.L_1("Ready", sender, true);
		}

		private void LogBase_LogEvent_Standart(object sender, LogEventArgs e)
		{
			if (statusStrip == null)
			{
				return;
			}
			Action action = () =>
			{
				if (toolStripStatusLabelLog != null)
				{
					toolStripStatusLabelLog.Text = e.Message;
					if (e.Message.Contains("True"))
					{
						toolStripStatusLabelLog.ForeColor = Color.Green;
					}
					else if (e.Message.Contains("False"))
					{
						toolStripStatusLabelLog.ForeColor = Color.Black;
					}
					else
					{
						toolStripStatusLabelLog.ForeColor = Color.Red;
					}
				}
			};
			if (base.InvokeRequired)
			{
				Invoke(action);
			}
			else
			{
				action();
			}
		}
	}
}
