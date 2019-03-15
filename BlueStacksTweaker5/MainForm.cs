using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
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
		private class BsMulti
		{
			public string Name { get; set; }

			public string Oem { get; set; }

			public BsMulti(string name, string oem)
			{
				Name = name;
				Oem = oem;
			}

			public override bool Equals(object obj)
			{
				BsMulti bsMulti = obj as BsMulti;
				if (bsMulti != null)
				{
					return Oem == bsMulti.Oem;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return 1796821220 + EqualityComparer<string>.Default.GetHashCode(Oem);
			}
		}

		public Timer timerAdb;

		internal TabMain gTabMain;

		internal TabSettings gTabSettings;

		internal TabConfig gTabGonfig;

		internal TabHelpers gTabHelpers;

		internal TabFileCommander gTabFileCommander;

		internal TabUtils gTabUtils;

		internal TabOem gTabOem;

		internal TabBackup gTabBackup;

		internal TabAbout gTabAbout;

		internal TabRoot gTabRoot;

		public FormFolderFileDialog gFormFolderFileDialog;

		public FormProgress gFormProgress;

		private static List<BsMulti> bsMultis;

		private Dictionary<string, string> Oems;

		private Stopwatch sw = new Stopwatch();

		public bool IsBlueStacksRunning;

		public bool IsShown { get; set; }

		private bool isElevated
		{
			get
			{
				return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
			}
		}

		public MainForm()
		{
			Global.stopwatchTotal.Start();
			Global.Refactoring = false;
			string fileName = Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName);
			P.DIR.Log = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log");
			LogBase.LogEvent_Standart += LogBase_LogEvent_Standart;
			Global.Instance.EventDataChanged += Global_EventDataChanged;
			Global.Debug = (fileName.ToLower().Contains("debug") ? true : false);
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
				if (BsRegistry.IsBsExist(new BsRegistry.BsRegSummary("Software\\BlueStacks" + oem.Value, "Version", RegistryValueKind.String)))
				{
					bsMultis.Add(new BsMulti(oem.Key, oem.Value));
				}
			}
			string text = BSTweakerReg.ReadOem();
			int num = bsMultis.IndexOf(new BsMulti(text, text));
			if (num != -1)
			{
				BSTweakerReg.Oem = bsMultis[num].Oem;
			}
			else if (bsMultis.Count > 0)
			{
				BSTweakerReg.Oem = bsMultis[0].Oem;
			}
			BSTweakerReg.BlueStacksReg = "BlueStacks" + BSTweakerReg.Oem;
			BSTweakerReg.BlueStacksGPReg = "BlueStacksGP" + BSTweakerReg.Oem;
			if (Global.Refactoring)
			{
				Global.Debug = true;
			}
			if (!Global.Debug && string.IsNullOrEmpty(bRegistryManager.Instance.Version))
			{
				MessageBox.Show("BlueStacks not found (Registry)");
				Environment.Exit(1);
				Application.Exit();
			}
			if (Global.Debug)
			{
				Global.Instance.LogLevelCurrent = LogLevel.L_0;
				LogBase.Log_ToFile = true;
			}
			if (Global.Debug)
			{
				try
				{
					Go();
					return;
				}
				catch (Exception e)
				{
					Logs.E("GO", e);
					return;
				}
			}
			Go();
		}

		private void LogBase_LogEvent_Standart(object sender, LogEventArgs e)
		{
			this.InvokeEx(() =>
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
			});
		}

		private void Go()
		{
			Logs.D(S.Action.DEBUG, "Stage 01");
			InitializeComponent();
			Logs.D(S.Action.DEBUG, "Stage 02");
			VisualStyle.Buttons(tabPageBackup);
			Logs.D(S.Action.DEBUG, "Stage 03");
			if (!Global.Debug)
			{
				Text = string.Format("{0} ({1}.{2}.{3}) {4}", "BlueStacks Tweaker 5", Assembly.GetExecutingAssembly().GetName().Version.Major, Assembly.GetExecutingAssembly().GetName().Version.Minor, Assembly.GetExecutingAssembly().GetName().Version.Build, "beta. Support BlueStacks 2.5.xx - 4.60");
			}
			else
			{
				Text = string.Format("{0} ({1} {2})", "BlueStacks Tweaker 5", Assembly.GetExecutingAssembly().GetName().Version.ToString(), "Debug");
			}
			if (Global.Refactoring)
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
				Interval = 1000
			};
			timerAdb.Tick += TimerAdb_Tick;
			Logs.D(S.Action.DEBUG, "Stage 06");
			string version = Info.Version;
			Global.BlueStacks4Pre = version.StartsWith("4.20") | version.StartsWith("4.30") | version.StartsWith("4.31") | version.StartsWith("4.32") | version.StartsWith("4.40") | version.StartsWith("4.50") | version.StartsWith("4.60");
			Global.BlueStacks3N = version.StartsWith("4.");
			Global.BlueStacks35 = version.StartsWith("2.60") | version.StartsWith("2.56") | version.StartsWith("2.55") | version.StartsWith("2.54") | version.StartsWith("2.52") | version.StartsWith("2.50") | Global.BlueStacks3N;
			Global.BlueStacks3 = version.StartsWith("2.10") | Global.BlueStacks35 | Global.BlueStacks3N;
			Logs.D(S.Action.DEBUG, "Stage 07");
			bool flag = version.StartsWith("2.5.") | version.StartsWith("2.6.") | version.StartsWith("2.7.") | version.StartsWith("2.10.") | version.StartsWith("2.50.") | version.StartsWith("2.52") | version.StartsWith("2.54") | version.StartsWith("2.55") | version.StartsWith("2.56") | version.StartsWith("2.60") | version.StartsWith("4.2.") | version.StartsWith("4.3.") | version.StartsWith("4.5.") | version.StartsWith("4.20.") | version.StartsWith("4.30") | version.StartsWith("4.31") | version.StartsWith("4.32") | version.StartsWith("4.40") | version.StartsWith("4.50") | version.StartsWith("4.60");
			if (version.StartsWith("4.3"))
			{
				string[] array = version.Split('.');
				if (array.Length > 2)
				{
					int result;
					int.TryParse(array[2], out result);
					if (result > 56)
					{
						Global.BlueStacksAdbLocked = true;
					}
				}
			}
			if (BSTweakerReg.Oem == Oems["BlueStacks 64-bit"])
			{
				Global.BlueStacks64 = true;
			}
			if (BSTweakerReg.Oem == Oems["BlueStacks CN"])
			{
				tabControlMain.Controls.Remove(tabPageHelpers);
				tabControlMain.Controls.Remove(tabPageRoot);
				tabControlMain.Controls.Remove(tabPageOem);
			}
			if (version.StartsWith("4.4") | version.StartsWith("4.5"))
			{
				Global.BlueStacksAdbLocked = true;
				groupBoxFactoryResetWipe.Controls.Remove(labelStopBSForUseUtilsFactoryReset);
				labelNotSupported.Visible = true;
				comboBoxDataSizes.Visible = false;
				buttonWipeDataResize.Visible = false;
				labelHintFactoryReset.Visible = false;
				checkBoxLockFactoryResetWipe.Visible = false;
			}
			if (version.StartsWith("4.6"))
			{
				Global.BlueStacksAdbLocked = true;
			}
			if (version.StartsWith("2.60"))
			{
				Global.BlueStacksAdb35Locked = true;
			}
			if (!flag)
			{
				labelNotSupport.Visible = true;
				Global.BlueStacks4Pre = true;
				Global.BlueStacksAdbLocked = true;
			}
			Global.IsSystemGuidExist = Info.IsSystemGuidExist;
			Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
			Logs.D(S.Action.DEBUG, "Stage 08");
			OnLoadInitialize(this, new EventArgs());
			Logs.D(S.Action.DEBUG, "Stage 09");
			Language.Load(BSTweakerReg.ReadLanguage());
			Logs.D(S.Action.DEBUG, "Stage 10");
			toolStripDropDownButtonLng.Click += ToolStripDropDownButtonLng_Click;
			comboBoxOems.DataSource = bsMultis;
			comboBoxOems.DisplayMember = "Name";
			comboBoxOems.ValueMember = "";
			comboBoxOems.SelectedIndex = bsMultis.IndexOf(new BsMulti("", BSTweakerReg.Oem));
			P.DIR.Tweaker.Phones = (version.StartsWith("4.") ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones", "7.1") : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones", "4.4"));
			if (Global.BlueStacks4Pre)
			{
				groupBoxExperimental.Visible = true;
			}
			if (Global.BlueStacks3N)
			{
				checkedListBoxCompress.Items.RemoveAt(2);
				buttonWipeSDCard.Visible = false;
				comboBoxSDCardSizes.Visible = false;
				buttonWipeSDCardResize.Visible = false;
				tabControlMain.TabPages.Remove(tabPageBackup);
				panelDisableWindow.Visible = false;
				buttonRootReconnect.Visible = true;
				labelNotSupported2.Visible = true;
				buttonWipeData.Visible = false;
				checkBoxLockFactoryReset.Visible = false;
				groupBoxFactoryReset.Controls.Remove(labelStartBSForUseUtilsFactoryReset);
			}
			if (Global.BlueStacks35)
			{
				labelRemoveAppCenter.Visible = false;
				buttonFindPatchMyAppsOnly.Visible = false;
				panelOem1.Visible = false;
				panelOem2.Left = 0;
				panelOem3.Visible = true;
				checkBoxIsWallpaperChangeAllowed.Left = 164;
				checkBoxIsWallpaperTempHack.Left = 164;
				tabControlMain.TabPages.Remove(tabPageBackup);
				buttonRootReconnect.Visible = true;
			}
			if (Global.BlueStacks3)
			{
				dataGridViewProfiles.Visible = false;
				Button button = buttonProfileLoad;
				Button button2 = buttonProfileSaveUpdate;
				Button button3 = buttonProfileCreate;
				button.Visible = button2.Visible = button3.Visible = buttonProfileDelete.Visible = false;
			}
			if (version.StartsWith("4.3"))
			{
				Label label = labelXposedPatch;
				Button button4 = buttonXposedPatch;
				label.Visible = button4.Visible = buttonXposedUnPatch.Visible = true;
			}
			string radioIndex = BSTweakerReg.ReadCheckUpdateTimer();
			SetRadioIndex(radioIndex);
			Logs.D(S.Action.DEBUG, "Stage END");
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
			Logs.D(S.Action.DEBUG, "Stage 08/01");
			gTabMain = new TabMain(this);
			Logs.D(S.Action.DEBUG, "Stage 08/02");
			gTabSettings = new TabSettings(this);
			Logs.D(S.Action.DEBUG, "Stage 08/03");
			gTabGonfig = new TabConfig(this);
			Logs.D(S.Action.DEBUG, "Stage 08/04");
			gTabHelpers = new TabHelpers(this);
			Logs.D(S.Action.DEBUG, "Stage 08/05");
			gTabFileCommander = new TabFileCommander(this);
			Logs.D(S.Action.DEBUG, "Stage 08/06");
			gTabUtils = new TabUtils(this);
			Logs.D(S.Action.DEBUG, "Stage 08/07");
			gTabOem = new TabOem(this);
			Logs.D(S.Action.DEBUG, "Stage 08/08");
			gTabAbout = new TabAbout(this);
			Logs.D(S.Action.DEBUG, "Stage 08/09");
			gTabBackup = new TabBackup(this);
			Logs.D(S.Action.DEBUG, "Stage 08/10");
			gTabRoot = new TabRoot(this);
			Logs.D(S.Action.DEBUG, "Stage 08/09");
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
				Global.Instance.LogLevelCurrent = LogLevel.L_0;
				LogBase.Log_ToFile = true;
				Global.Instance.WorkerBusy = true;
				Task task = new Task(() =>
				{
					try
					{
						StringBuilder stringBuilder = new StringBuilder();
						object obj = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem").Get().Cast<ManagementObject>().Select((ManagementObject x) => x.GetPropertyValue("Caption"))
							.FirstOrDefault();
						obj = ((obj != null) ? obj.ToString() : "Unknown");
						obj = string.Concat(obj, Environment.Is64BitOperatingSystem ? " x64" : " x86");
						obj = string.Concat(obj, " ", Environment.OSVersion);
						stringBuilder.AppendLine("WindowsVersion: " + obj);
						stringBuilder.AppendLine("NET Version: " + Environment.Version.ToString());
						stringBuilder.AppendLine("Version: " + Assembly.GetExecutingAssembly().GetName().Version.ToString());
						stringBuilder.AppendLine("IsProcessElevated: " + isElevated.ToString());
						stringBuilder.AppendLine("Environment: " + AppDomain.CurrentDomain.BaseDirectory);
						stringBuilder.AppendLine("Phones db exist: " + File.Exists(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.MDB.Phones)).ToString());
						stringBuilder.AppendLine("Utils exist: " + Directory.Exists(P.DIR.Tweaker.Utils).ToString());
						stringBuilder.AppendLine("suX86 exist: " + File.Exists(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86)).ToString());
						stringBuilder.AppendLine("HdPlusDevicesState: " + BsGUID.HdPlusDevicesStateChecker);
						stringBuilder.AppendLine("HdCommonState: " + BsGUID.HdCommonStateChecker);
						stringBuilder.AppendLine("RootState: " + Info.IsRootUnlocked);
						stringBuilder.AppendLine("PremiumState: " + Helpers.GetPremiumState());
						stringBuilder.AppendLine("PromoState: " + Helpers.GetPromoState());
						stringBuilder.AppendLine("ThemeState: " + Helpers.GetThemeState());
						stringBuilder.AppendLine("UpdaterState: " + Helpers.GetUpdaterState());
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
						this.InvokeEx(() =>
						{
							gTabSettings.TabPageSettings_Enter(sender, e);
							gTabGonfig.TabPageConfig_Enter(sender, e);
							gTabUtils.TabPageUtils_Enter(sender, e);
							gTabFileCommander.TabPageFileCommander_Enter(sender, e);
						});
						Logs.L_3(S.Action.INFO, "Get Info", true);
					}
					catch (Exception e2)
					{
						Logs.E(S.Action.INFO, e2);
					}
				});
				task.Start();
				await task.ContinueWith(c =>
				{
					Global.Instance.WorkerBusy = false;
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
			dgv.BackgroundColor = SystemColors.Window;
			dgv.BorderStyle = BorderStyle.None;
			dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
			dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgv.ColumnHeadersVisible = false;
			dgv.Dock = DockStyle.Fill;
			dgv.GridColor = SystemColors.Window;
			dgv.MultiSelect = false;
			dgv.ReadOnly = true;
			dgv.RowHeadersVisible = false;
			dgv.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			dgv.ScrollBars = ScrollBars.Vertical;
			dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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

		private void buttonForceKillBS_Click(object sender, EventArgs e)
		{
			gTabMain.ButtonForceKillBS_Click(sender, e);
		}

		private void buttonFullStopBS_Click(object sender, EventArgs e)
		{
			gTabMain.ButtonFullStopBS_Click(sender, e);
		}

		private void buttonStartBS_Click(object sender, EventArgs e)
		{
			gTabMain.ButtonStartBS_Click(sender, e);
		}

		private void buttonStopBS_Click(object sender, EventArgs e)
		{
			gTabMain.ButtonStopBS_Click(sender, e);
		}

		private void buttonPatchGUID_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonPatchGUID_Click(sender, e);
		}

		private void buttonUnpatchGUID_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonPatchGUID_Click(sender, e);
		}

		private void buttonGUIDRandom_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonGUIDRandom_Click(sender, e);
		}

		private void buttonGUIDApply_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonGUIDApply_Click(sender, e);
		}

		private void buttonOpenPhones_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonOpenPhones_Click(sender, e);
		}

		private void buttonRefreshPhones_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonRefreshPhones_Click(sender, e);
		}

		private void buttonPhoneApply_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonPhoneApply_Click(sender, e);
		}

		private void buttonGoogleAdvIDRead_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonGoogleAdvIDRead_Click(sender, e);
		}

		private void buttonGoogleAdvIDChange_Click(object sender, EventArgs e)
		{
			gTabSettings.ButtonGoogleAdvIDChange_Click(sender, e);
		}

		private void buttonResolutionApply_Click(object sender, EventArgs e)
		{
			gTabGonfig.ButtonResolutionApply_Click(sender, e);
		}

		private void buttonDPIApply_Click(object sender, EventArgs e)
		{
			gTabGonfig.ButtonDPIApply_Click(sender, e);
		}

		private void buttonRAMApply_Click(object sender, EventArgs e)
		{
			gTabGonfig.ButtonRAMApply_Click(sender, e);
		}

		private void buttonDisablePurchaseOn_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonDisablePurchase_Click(sender, e);
		}

		private void buttonDisablePurchaseOff_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonDisablePurchase_Click(sender, e);
		}

		private void buttonShell_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonShell_Click(sender, e);
		}

		private void buttonPreinstalledShortcutsRemove_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonPreinstalledShortcuts_Click(sender, e);
		}

		private void buttonPreinstalledShortcutsRestore_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonPreinstalledShortcuts_Click(sender, e);
		}

		private void buttonRootOnOff_Click(object sender, EventArgs e)
		{
			gTabRoot.ButtonRoot_Click(sender, e);
		}

		private void buttonFCUpLeft_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FCUpLeft(sender, e);
		}

		private void buttonFCUpRight_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FCUpRight(sender, e);
		}

		private void buttonFCUpdateLeft_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FillFCLeft(sender, e);
		}

		private void buttonFCUpdateRight_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FillFCRight(sender, e);
		}

		private void buttonFCCopyRight_Click(object sender, EventArgs e)
		{
			List<FileInfoEx_Android> list = new List<FileInfoEx_Android>();
			foreach (DataGridViewRow selectedRow in dataGridViewFCRight.SelectedRows)
			{
				list.Add(selectedRow.DataBoundItem as FileInfoEx_Android);
			}
			gTabFileCommander.FCCopyRight(list);
		}

		private void buttonFCCopyLeft_Click(object sender, EventArgs e)
		{
			List<FileInfoEx_Windows> list = new List<FileInfoEx_Windows>();
			foreach (DataGridViewRow selectedRow in dataGridViewFCLeft.SelectedRows)
			{
				list.Add(selectedRow.DataBoundItem as FileInfoEx_Windows);
			}
			gTabFileCommander.FCCopyLeft(list);
		}

		private void toolStripMenuItemFCDelete_Click(object sender, EventArgs e)
		{
			bool leftRight = (sender as ToolStripMenuItem).GetCurrentParent().Tag.ToString() == "Left";
			gTabFileCommander.FCDelete(leftRight);
		}

		private void toolStripMenuItemFCMakeFolder_Click(object sender, EventArgs e)
		{
			bool leftRight = (sender as ToolStripMenuItem).GetCurrentParent().Tag.ToString() == "Left";
			gTabFileCommander.FCCreateFolder(leftRight);
		}

		private void toolStripMenuItemFCChown_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FCChown();
		}

		private void toolStripMenuItemFCRename_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FCRename();
		}

		private void toolStripMenuItemFCChmod_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FCChmod();
		}

		private void buttonUtilsCompressFull_Click(object sender, EventArgs e)
		{
			gTabUtils.buttonUtilsCompressFull(sender, e);
		}

		private void buttonOpenFolderBS_Click(object sender, EventArgs e)
		{
			gTabUtils.buttonOpenFolderBS(sender, e);
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
		}

		private void MainForm_Resize(object sender, EventArgs e)
		{
			Panel panel = panelFCLeft;
			panel.Width = panelFCRight.Width = (tabControlMain.Width - 26) / 2 - 3;
			panelFCRight.Left = panelFCLeft.Width + 6;
		}

		private void MainForm_Shown(object sender, EventArgs e)
		{
			IsShown = true;
			checkBoxWriteToFile.Checked = Global.Debug;
			Logs.L_4("Ready", Global.stopwatchTotal.ElapsedMilliseconds, true);
			if (!Global.Debug)
			{
				Global.stopwatchTotal.Stop();
			}
			try
			{
				if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, P.FILE.Offset)))
				{
					long result = 0L;
					long.TryParse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, P.FILE.Offset)).Trim(), out result);
				}
			}
			catch
			{
			}
			if (Global.AutoCheck > 0)
			{
				int num = 0;
				DateTime dateTime = BSTweakerReg.ReadLastCheckUpdate();
				switch (Global.AutoCheck)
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
					gTabAbout.ButtonCheckUpd_Click(5000);
				}
			}
		}

		private void buttonProfileCreate_Click(object sender, EventArgs e)
		{
			gTabGonfig.ButtonProfileCreate_Click(sender, e);
		}

		private void buttonProfileLoad_Click(object sender, EventArgs e)
		{
			gTabGonfig.ButtonProfileLoad_Click(sender, e);
		}

		private void buttonProfileSaveUpdate_Click(object sender, EventArgs e)
		{
			gTabGonfig.ButtonProfileSaveUpdate_Click(sender, e);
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
			BsServices.ServiceStartType(BsServices.NameOfService.BstHdLogRotatorSvc, startType);
			gTabUtils.ButtonDisableLogRotator(flag);
		}

		private void buttonBackupCreateNew_Click(object sender, EventArgs e)
		{
			gTabSettings.TabPageSettings_Enter(sender, e);
			gTabBackup.CreateNewDevice(sender, e);
		}

		private void buttonBackupNewSave_Click(object sender, EventArgs e)
		{
			gTabBackup.SaveNewDevice(sender, e);
		}

		private void buttonBackupLoad_Click(object sender, EventArgs e)
		{
			gTabBackup.LoadBackup(sender, e);
		}

		private void buttonStartRunApp_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonStartRunApp_Click(sender, e);
		}

		private void buttonBackupAccount_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonBackupAccount_Click(sender, e);
		}

		private void buttonBackupAccountLoad_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonBackupAccountLoad_Click(sender, e);
		}

		private void buttonSaveListApps_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonSaveListApps_Click(sender, e);
		}

		private void buttonOpenApp_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonOpenApp_Click(sender, e);
		}

		private void buttonCloseApp_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonCloseApp_Click(sender, e);
		}

		private void buttonSaveAppData_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonSaveAppData_Click(sender, e);
		}

		private void buttonLoadAppData_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonLoadAppData_Click(sender, e);
		}

		private void buttonTest_Click(object sender, EventArgs e)
		{
			(listBoxBackupApps.SelectedValue as App).GetUidGuid();
		}

		private void buttonCleanApp_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonCleanApp_Click(sender, e);
		}

		private void buttonInstallApp_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonInstallApp_Click(sender, e);
		}

		private void buttonUninstallApp_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonUninstallApp_Click(sender, e);
		}

		private void buttonSendText_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonSendText_Click(sender, e);
		}

		private void buttonBackupTest_Click(object sender, EventArgs e)
		{
		}

		private void buttonSendTap_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonSendTap_Click(sender, e);
		}

		private void checkBoxOnOff_CheckedChanged(object sender, EventArgs e)
		{
			gTabOem.CheckBoxOnOff_CheckedChanged(sender, e);
		}

		private void checkBoxOnOff_Click(object sender, EventArgs e)
		{
			gTabOem.CheckBoxOnOff_Click(sender, e);
		}

		private void toolStripStatusLabel4PDA_Click(object sender, EventArgs e)
		{
			Process.Start(S.Link.Pda);
		}

		private void buttonOffAnimation_Click(object sender, EventArgs e)
		{
			gTabBackup.ButtonOffAnimation_Click(sender, e);
		}

		private void buttonProfileDelete_Click(object sender, EventArgs e)
		{
			gTabGonfig.ButtonProfileDelete_Click(sender, e);
		}

		private void labelDisableLogRotatorSvc_Click(object sender, EventArgs e)
		{
		}

		private void checkBoxLogRotator_Click(object sender, EventArgs e)
		{
			gTabUtils.CheckBoxLogRotator_Click(sender, e);
		}

		private void buttonCheckUpd_Click(object sender, EventArgs e)
		{
			gTabAbout.ButtonCheckUpd_Click(0);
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
			gTabHelpers.ButtonGoogleSignin_Click(sender, e);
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
			Instance obj = comboBoxInstance.SelectedValue as Instance;
			Adb.SpecificDevice = obj.BstEmulatorNameTcp;
			BSTweakerReg.BlueStacksAndroid = obj.Name;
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
					Global.ChildsRoot = VirtualBox.GetChildForVdi(Info.RootVdi);
					Global.ChildsData = VirtualBox.GetChildForVdi(Info.DataVdi);
					if (!Global.BlueStacks3N)
					{
						Global.ChildsSDCard = VirtualBox.GetChildForVdi(Info.SDCardVdi);
					}
				}
				else
				{
					Global.ChildsRoot = new List<Child>();
					Global.ChildsData = new List<Child>();
					Global.ChildsSDCard = new List<Child>();
				}
			});
			task.Start();
			await task.ContinueWith(r =>
			{
				Global.Instance.WorkerBusy = false;
				this.InvokeEx(() =>
				{
					if (tabControlMain.SelectedTab == tabPageUtils)
					{
						gTabUtils.TabPageUtils_Enter(new object(), new EventArgs());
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
			gTabUtils.buttonWipeData_Click(sender, e);
		}

		private void buttonWipeSDCard_Click(object sender, EventArgs e)
		{
			gTabUtils.buttonWipeSDCard_Click(sender, e);
		}

		private void toolStripDropDownButton1_Click(object sender, EventArgs e)
		{
		}

		private void buttonWipeSDCardResize_Click(object sender, EventArgs e)
		{
			gTabUtils.buttonWipeSDCardResize_Click(sender, e);
		}

		private void buttonWipeDataResize_Click(object sender, EventArgs e)
		{
			gTabUtils.buttonWipeDataResize_Click(sender, e);
		}

		private void buttonDisableUpdater_Click(object sender, EventArgs e)
		{
			gTabHelpers.buttonDisableUpdater_Click(Convert.ToBoolean((sender as Button).Tag));
			gTabHelpers.TabPageHelpers_Enter(sender, e);
		}

		private void buttonPremiumPatch_Click(object sender, EventArgs e)
		{
			if (Convert.ToBoolean((sender as Button).Tag))
			{
				gTabHelpers.buttonPremiumPatchOn();
			}
			else
			{
				gTabHelpers.buttonPremiumPatchOff();
			}
			gTabHelpers.TabPageHelpers_Enter(sender, e);
		}

		private void radioButton_CheckedChanged(object sender, EventArgs e)
		{
			Global.AutoCheck = Convert.ToInt32((sender as RadioButton).Tag);
			if (IsShown)
			{
				BSTweakerReg.WriteCheckUpdateTimer(Global.AutoCheck.ToString());
			}
		}

		private void buttonPromo_Click(object sender, EventArgs e)
		{
			if (Convert.ToBoolean((sender as Button).Tag))
			{
				gTabHelpers.buttonPromoDisable();
			}
			else
			{
				gTabHelpers.buttonPromoEnable();
			}
			gTabHelpers.TabPageHelpers_Enter(sender, e);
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

		private void buttonThemePatch_Click(object sender, EventArgs e)
		{
			if (Convert.ToBoolean((sender as Button).Tag))
			{
				gTabHelpers.buttonThemePatchOn();
			}
			else
			{
				gTabHelpers.buttonThemePatchOff();
			}
			gTabHelpers.TabPageHelpers_Enter(sender, e);
		}

		private void buttonInstallSuperSu_Click(object sender, EventArgs e)
		{
			gTabRoot.buttonInstallSuperSu_Click(sender, e);
		}

		private void buttonOpenSuperSu_Click(object sender, EventArgs e)
		{
			gTabRoot.buttonOpenSuperSu_Click(sender, e);
		}

		private void dataGridViewFCRight_DragEnter(object sender, DragEventArgs e)
		{
			if (Global.IsAdbConnected && e.Data.GetDataPresent(DataFormats.FileDrop, false))
			{
				e.Effect = DragDropEffects.Copy;
			}
		}

		private void dataGridViewFCRight_DragDrop(object sender, DragEventArgs e)
		{
			if (!Global.IsAdbConnected)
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
						if (directoryInfo.Root.ToString() != Path.GetPathRoot(gTabFileCommander.CurrentPathFCLeft.FullName))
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
						if (Path.GetPathRoot(fileInfo.FullName) != Path.GetPathRoot(gTabFileCommander.CurrentPathFCLeft.FullName))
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
				gTabFileCommander.FCCopyLeft(list);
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
			for (int i = 0; i < 100; i++)
			{
			}
			using (FileStream fileStream = new FileStream("c:\\100\\1GB.txt", FileMode.Create))
			{
				byte[] buffer = new byte[1024];
				new Random().NextBytes(buffer);
				for (int j = 0; j < 1000000; j++)
				{
					fileStream.Write(buffer, 0, 1024);
				}
			}
		}

		private void comboBoxCountries_SelectedIndexChanged(object sender, EventArgs e)
		{
			gTabSettings.comboBoxCountries_SelectedIndexChanged(sender, e);
		}

		private void comboBoxOperators_SelectedIndexChanged(object sender, EventArgs e)
		{
			gTabSettings.comboBoxOperators_SelectedIndexChanged(sender, e);
		}

		private void labelPhoneDeviceModel_Click(object sender, EventArgs e)
		{
		}

		private void buttonFree2_Click(object sender, EventArgs e)
		{
			BsLinkChecker();
		}

		private void BsLinkChecker()
		{
			string pattern = "http://cdn3.bluestacks.com/public/beta-1/BlueStacks_HD_AppPlayerICS_setup_0.{0}.{1}.{2}_REL.msi";
			new List<Func<HttpWebResponse>>();
			int minMajor = 8;
			int minMinor = 12;
			int minBuild = 3700;
			new Task(() =>
			{
				for (int i = minMajor; i <= 70; i++)
				{
					for (int j = minMinor; j <= 13; j++)
					{
						for (int k = minBuild; k < 3710; k++)
						{
							string text = string.Format(pattern, i, j, k);
							Console.WriteLine("Check {0}", text);
							HttpWebResponse httpWebResponse = new Http(text).Check(10);
							if (httpWebResponse != null)
							{
								Logs.L_4(text, httpWebResponse.StatusCode, true);
								Logs.L_4(text, httpWebResponse.ContentLength, true);
								Console.WriteLine("Found {0}", text);
								Console.WriteLine("Found {0}", httpWebResponse.StatusCode);
								if (httpWebResponse.StatusCode == HttpStatusCode.OK)
								{
									minBuild = k + 1;
									minMinor = j + 1;
									Logs.L_4("Found", text);
								}
							}
						}
					}
				}
				Console.WriteLine("Processing complete. ");
				Logs.L_4("Processing complete. ", true);
			}).Start();
		}

		private void statusStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
		}

		private void toolStripStatusLabelBSTweaker_Click(object sender, EventArgs e)
		{
			Process.Start(S.Link.BSTweaker);
		}

		private void buttonRepairSuperSu_Click(object sender, EventArgs e)
		{
			gTabRoot.buttonRepairSuperSu_Click(sender, e);
		}

		private void buttonXposedPatch_Click(object sender, EventArgs e)
		{
			gTabHelpers.buttonXposedPatch_Click(sender, e);
		}

		private void buttonXposedUnPatch_Click(object sender, EventArgs e)
		{
			gTabHelpers.buttonXposedUnPatch_Click(sender, e);
		}

		private void buttonRootReconnect_Click(object sender, EventArgs e)
		{
			gTabRoot.buttonRootReconnect_Click(sender, e);
		}

		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			BSTweakerReg.WriteLastDirectoryLeft(gTabFileCommander.CurrentPathFCLeft.FullName);
			BSTweakerReg.WriteLastDirectoryRight(gTabFileCommander.CurrentPathFCRight.FullName);
		}

		private void Global_EventDataChanged(object sender, EventData e)
		{
			this.InvokeEx(() =>
			{
				tabControlMain.Enabled = !Global.Instance.WorkerBusy;
			});
		}

		private void TimerInfo_Tick(object sender, EventArgs e)
		{
			if (!Global.WorkerTimer.IsBusy)
			{
				Global.stopwatchTotal.Restart();
				Global.WorkerTimer = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.WorkerTimer.DoWork += WorkerTimer_DoWork;
				Global.WorkerTimer.RunWorkerCompleted += WorkerTimer_RunWorkerCompleted;
				Global.WorkerTimer.RunWorkerAsync();
			}
		}

		private void WorkerTimer_DoWork(object sender, DoWorkEventArgs e)
		{
			IsBlueStacksRunning = Global.Instance.IsBlueStacksRunning;
		}

		private void WorkerTimer_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			Global.BsServicesList.DataSource = Global.ListServices;
			labelBlueStacksRunning.Text = Lng.BS_RUNNING;
			pictureBoxBlueStacksRunning.Image = (IsBlueStacksRunning ? Resources.GreenSphere : Resources.RedSphere);
			labelAdbStatus.Text = Lng.ADB_CONNECTED;
			pictureBoxAdbStatus.Image = (Global.IsAdbConnected ? Resources.GreenSphere : Resources.RedSphere);
			if (tabControlMain.SelectedTab == tabPageMain)
			{
				buttonStopBS.Enabled = IsBlueStacksRunning;
				buttonFullStopBS.Enabled = IsBlueStacksRunning;
				if (!dataGridViewDiskSize.Focused)
				{
					Global.BsDataSizeList.DataSource = Info.GetBsDiskInfoList();
				}
			}
			if (tabControlMain.SelectedTab == tabPageSettings)
			{
				buttonPatchGUID.Enabled = !IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.NotPatched;
				buttonUnpatchGUID.Enabled = !IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonGUIDRandom.Enabled = !IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonGUIDApply.Enabled = !IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched && maskedTextBoxGUID_Data.MaskFull;
				maskedTextBoxGUID_Data.Enabled = !IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonPhoneApply.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
				Button button = buttonGoogleAdvIDRead;
				button.Enabled = buttonGoogleAdvIDChange.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
				labelStopBSForUseGUID.Visible = IsBlueStacksRunning;
				labelStartBSForUsePhone.Visible = !Global.IsAdbConnected;
			}
			if (tabControlMain.SelectedTab == tabPageConfig)
			{
				panelManualSettings.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
				Button button2 = buttonDPIApply;
				button2.Enabled = buttonResolutionApply.Enabled = !IsBlueStacksRunning;
				buttonRAMApply.Enabled = !IsBlueStacksRunning;
				if (!Global.BlueStacks3)
				{
					dataGridViewProfiles.Enabled = ((dataGridViewProfiles.RowCount > 0) ? true : false);
					buttonProfileLoad.Enabled = dataGridViewProfiles.RowCount > 0 && !IsBlueStacksRunning;
					buttonProfileCreate.Enabled = dataGridViewProfiles.RowCount > 0 && !IsBlueStacksRunning;
					buttonProfileSaveUpdate.Text = ((dataGridViewProfiles.RowCount > 0) ? Lng.UPDATE_PROFILE : Lng.ENABLE_PROFILE);
				}
				labelStopBSForUseResolution.Visible = IsBlueStacksRunning;
				labelStartBSForUseManualSettings.Visible = !Global.IsAdbConnected;
			}
			if (tabControlMain.SelectedTab == tabPageHelpers)
			{
				if (Global.BlueStacks3)
				{
					buttonPremiumPatchOn.Enabled = !IsBlueStacksRunning && Global.pPremiumState == PremiumState.NotPatched;
					buttonPremiumPatchOff.Enabled = !IsBlueStacksRunning && Global.pPremiumState == PremiumState.Patched;
					labelStopBSPremium.Visible = IsBlueStacksRunning;
				}
				bool enabled;
				if (Global.BlueStacks35 | Global.BlueStacks3N)
				{
					buttonPromoDisable.Enabled = !IsBlueStacksRunning && Global.pPromoState == PromoState.NotPatched;
					buttonPromoEnable.Enabled = !IsBlueStacksRunning && Global.pPromoState == PromoState.Patched;
					buttonDisableUpdaterPatch.Enabled = !IsBlueStacksRunning && Global.pUpdaterState == UpdaterState.NotPatched;
					buttonDisableUpdaterUnPatch.Enabled = !IsBlueStacksRunning && Global.pUpdaterState == UpdaterState.Patched;
					buttonThemePatchOn.Enabled = !IsBlueStacksRunning && Global.pThemeState == ThemeState.NotPatched;
					buttonThemePatchOff.Enabled = !IsBlueStacksRunning && Global.pThemeState == ThemeState.Patched;
				}
				else
				{
					Button button3 = buttonDisableUpdaterUnPatch;
					enabled = buttonDisableUpdaterPatch.Enabled = !Helpers.IsUpdaterDisabled_2;
					button3.Enabled = !enabled;
				}
				Button button4 = buttonXposedPatch;
				enabled = buttonXposedUnPatch.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
				button4.Enabled = enabled;
				Button button5 = buttonPreinstalledShortcutsRemove;
				Button button6 = buttonPreinstalledShortcutsRestore;
				Button button7 = buttonGoogleSigninRemove;
				Button button8 = buttonGoogleSigninRestore;
				Button button9 = buttonDisablePurchaseOn;
				enabled = button6.Enabled = button7.Enabled = button8.Enabled = button9.Enabled = buttonDisablePurchaseOff.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
				button5.Enabled = enabled;
				labelStartBSForUseHelpers.Visible = !Global.IsAdbConnected;
			}
			if (tabControlMain.SelectedTab == tabPageRoot)
			{
				bool enabled;
				if (Global.BlueStacks35 | Global.BlueStacks3N)
				{
					object selectedValue = comboBoxInstance.SelectedValue;
					bool flag14 = Info.IsRootUnlocked == RootState.Unlocked;
					buttonRootUnlock.Visible = !flag14;
					buttonRootUnlock.Enabled = !IsBlueStacksRunning && !flag14;
					buttonRootLock.Enabled = !IsBlueStacksRunning && flag14;
					Button button10 = buttonRootOn;
					enabled = buttonRootOff.Enabled = flag14 && IsBlueStacksRunning && Global.IsAdbConnected;
					button10.Enabled = enabled;
					labelStopBSForUseRoot.Visible = IsBlueStacksRunning && buttonRootUnlock.Visible;
					buttonRootReconnect.Enabled = !IsBlueStacksRunning && flag14;
				}
				else
				{
					buttonRootUnlock.Enabled = !IsBlueStacksRunning;
					Button button11 = buttonRootOn;
					enabled = buttonRootOff.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
					button11.Enabled = enabled;
				}
				Button button12 = buttonRepairSuperSu;
				Button button13 = buttonInstallSuperSu;
				enabled = button13.Enabled = buttonOpenSuperSu.Enabled = buttonRootOn.Enabled;
				button12.Enabled = enabled;
				labelStartBSForUseRoot.Visible = !Global.IsAdbConnected;
			}
			if (tabControlMain.SelectedTab == tabPageUtils)
			{
				buttonUtilsCompressFull.Enabled = IsBlueStacksRunning && Global.IsAdbConnected && checkedListBoxCompress.CheckedIndices.Count > 0;
				Button button14 = buttonWipeData;
				button14.Enabled = buttonWipeSDCard.Enabled = IsBlueStacksRunning && Global.IsAdbConnected && !checkBoxLockFactoryReset.Checked;
				labelStartBSForUseUtilsCompress.Visible = !Global.IsAdbConnected;
				if (labelStartBSForUseUtilsFactoryReset != null)
				{
					labelStartBSForUseUtilsFactoryReset.Visible = !Global.IsAdbConnected;
				}
				if (labelStopBSForUseUtilsFactoryReset != null)
				{
					labelStopBSForUseUtilsFactoryReset.Visible = IsBlueStacksRunning;
				}
				buttonWipeDataResize.Enabled = !IsBlueStacksRunning && !checkBoxLockFactoryResetWipe.Checked && comboBoxDataSizes.Items.Count > 0;
				buttonWipeSDCardResize.Enabled = !IsBlueStacksRunning && !checkBoxLockFactoryResetWipe.Checked && comboBoxSDCardSizes.Items.Count > 0;
			}
			if (tabControlMain.SelectedTab == tabPageOem)
			{
				if (Global.BlueStacks3 && checkBoxIsWallpaperChangeAllowed.Checked)
				{
					checkBoxIsWallpaperTempHack.Enabled = true;
					checkBoxIsWallpaperTempHack.Checked = Convert.ToBoolean(Info.IsPremium);
				}
				else
				{
					checkBoxIsWallpaperTempHack.Enabled = false;
				}
			}
			if (tabControlMain.SelectedTab == tabPageFileCommander)
			{
				buttonShell.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
				buttonFCCopyLeft.Enabled = IsBlueStacksRunning && Global.IsAdbConnected && dataGridViewFCLeft.RowCount > 0;
				buttonFCCopyRight.Enabled = IsBlueStacksRunning && Global.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
				Button button15 = buttonFCUpRight;
				Button button16 = buttonFCUpdateRight;
				bool flag11 = (toolStripMenuItemFCMakeFolderRight.Enabled = Global.IsAdbConnected);
				bool enabled = (button16.Enabled = flag11);
				button15.Enabled = enabled;
				toolStripMenuItemFavouritesRight.Enabled = Global.IsAdbConnected;
				toolStripMenuItemFCDeleteLeft.Enabled = dataGridViewFCLeft.RowCount > 0;
				toolStripMenuItemFCDeleteRight.Enabled = Global.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
				ToolStripMenuItem toolStripMenuItem = toolStripMenuItemFCRenameRight;
				ToolStripMenuItem toolStripMenuItem2 = toolStripMenuItemFCChown;
				flag11 = toolStripMenuItemFCChmod.Enabled = Global.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
				enabled = toolStripMenuItem2.Enabled = flag11;
				toolStripMenuItem.Enabled = enabled;
			}
			if (tabControlMain.SelectedTab == tabPageBackup)
			{
				buttonBackupCreateNew.Enabled = IsBlueStacksRunning;
				buttonBackupLoad.Enabled = IsBlueStacksRunning && Global.IsAdbConnected;
			}
		}

		private void TimerAdb_Tick(object sender, EventArgs e)
		{
			if (IsBlueStacksRunning)
			{
				if (!Global.WorkerAdb.IsBusy)
				{
					Global.WorkerAdb = new BackgroundWorker
					{
						WorkerSupportsCancellation = true,
						WorkerReportsProgress = true
					};
					Global.WorkerAdb.DoWork += WorkerAdb_DoWork;
					Global.WorkerAdb.RunWorkerCompleted += WorkerAdb_RunWorkerCompleted;
					Global.WorkerAdb.RunWorkerAsync();
				}
			}
			else
			{
				Global.IsAdbConnected = false;
			}
		}

		private void WorkerAdb_DoWork(object sender, DoWorkEventArgs e)
		{
			if (Global.IsAdbConnected = Adb.AdbStatus() == Adb.State.Connected)
			{
				return;
			}
			if (Adb.SpecificDevice == "emulator-5554")
			{
				Adb.KillAdb();
				return;
			}
			Adb.ConnectTcp();
			if (!(Global.IsAdbConnected = Adb.AdbStatus() == Adb.State.Connected))
			{
				Adb.KillAdb();
			}
		}

		private void WorkerAdb_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
		}

		private void buttonApplyManualSettings_Click(object sender, EventArgs e)
		{
			gTabGonfig.buttonManualSettingsApply_Click(sender, e);
		}

		private void buttonManualSettingsRead_Click(object sender, EventArgs e)
		{
			gTabGonfig.buttonManualSettingsRead_Click(sender, e);
		}

		private void buttonManualSettingsRandom_Click(object sender, EventArgs e)
		{
			gTabGonfig.buttonManualSettingsRandom_Click(sender, e);
		}

		private void buttonManualSettingsPatch_Click(object sender, EventArgs e)
		{
			gTabGonfig.buttonManualSettingsPatch_Click(sender, e);
		}

		private void buttonManualSettingsUnPatch_Click(object sender, EventArgs e)
		{
			gTabGonfig.buttonManualSettingsUnPatch_Click(sender, e);
		}

		private void comboBoxOems_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		private void comboBoxOems_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (IsShown && BSTweakerReg.Oem != (comboBoxOems.SelectedValue as BsMulti).Oem)
			{
				BSTweakerReg.WriteOem((comboBoxOems.SelectedValue as BsMulti).Oem);
				Application.Restart();
			}
		}
	}
}
