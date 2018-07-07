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
using System.Windows.Forms;
using BlueStacksTweaker5.Properties;
using bs;
using BS2;
using Microsoft.Win32;

namespace BlueStacksTweaker5
{
	public partial class MainForm : Form
	{
		private Timer timerLog;

		private bool ANDREY;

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

		public FormFolderFileDialog gFormFolderFileDialog;

		public FormProgress gFormProgress;

		private static Size fcSize;

		private static Size defSize;

		private Size fSize = new Size
		{
			Width = defSize.Width,
			Height = defSize.Height
		};

		private FormWindowState fWindowState;

		private Stopwatch sw = new Stopwatch();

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
			Global.Refactoring = false;
			string fileName = Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName);
			P.DIR.Log = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log");
			Global.Debug = (fileName.ToLower().Contains("debug") ? true : false);
			if (BsRegistry.IsExist(new BsRegistry.BsRegSummary("Software\\BlueStacks", "Version", RegistryValueKind.String)))
			{
				BSTweakerReg.Oem = "";
			}
			else if (BsRegistry.IsExist(new BsRegistry.BsRegSummary("Software\\BlueStacks_bgp_kk", "Version", RegistryValueKind.String)))
			{
				BSTweakerReg.Oem = "_bgp_kk";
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
				Global.stopwatchTotal.Start();
				Global.LogLevelCurrent = LogLevel.L_0;
				LogBase.WRITE_LOGGING = true;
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

		private void Go()
		{
			Utils.FirstTimeInitialize(false);
			Logs.d(S.Action.DEBUG, "Stage 01");
			InitializeComponent();
			Logs.d(S.Action.DEBUG, "Stage 02");
			VisualStyle.Buttons(tabPageBackup);
			Logs.d(S.Action.DEBUG, "Stage 03");
			if (!Global.Debug)
			{
				Text = string.Format("{0} ({1}.{2}.{3}) {4}", "BlueStacks Tweaker 5", Assembly.GetExecutingAssembly().GetName().Version.Major, Assembly.GetExecutingAssembly().GetName().Version.Minor, Assembly.GetExecutingAssembly().GetName().Version.Build, "beta. Support BlueStacks 2.5.xx - 4.30.xx");
			}
			else
			{
				Text = string.Format("{0} ({1} {2})", "BlueStacks Tweaker 5", Assembly.GetExecutingAssembly().GetName().Version.ToString(), "Debug");
			}
			if (!ANDREY)
			{
				buttonDataVdiPatchBuildProp.Visible = false;
				buttonPatchFrontend.Visible = false;
				numericUpDownStart.Visible = false;
			}
			if (Global.Refactoring)
			{
				this.button3.Visible = true;
			}
			Logs.d(S.Action.DEBUG, "Stage 04");
			MinimumSize = new Size(defSize.Width, defSize.Height);
			timerLog = new Timer
			{
				Enabled = true,
				Interval = 100
			};
			timerLog.Tick += TimerLog_Tick;
			Logs.d(S.Action.DEBUG, "Stage 05");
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
			Logs.d(S.Action.DEBUG, "Stage 06");
			Global.CurrentPathFCLeft = new FileInfoExtend
			{
				FullName = Path.GetPathRoot(P.DIR.BS.SharedFolder)
			};
			Logs.d(S.Action.DEBUG, "Stage 07");
			Global.CurrentPathFCRight = new FileInfoExtend
			{
				Name = "/",
				FullName = "/",
				Parent = new FileInfoExtend
				{
					FullName = "/"
				},
				Length = -1L,
				SLength = "Folder",
				Group = "0",
				Owner = "0",
				Attr = "0775"
			};
			string version = Info.Version;
			Global.BlueStacks4Pre = version.StartsWith("4.20") | version.StartsWith("4.30");
			Global.BlueStacks3N = version.StartsWith("4.");
			Global.BlueStacks35 = version.StartsWith("2.60") | version.StartsWith("2.56") | version.StartsWith("2.55") | version.StartsWith("2.54") | version.StartsWith("2.52") | version.StartsWith("2.50") | Global.BlueStacks3N;
			Global.BlueStacks3 = version.StartsWith("2.10") | Global.BlueStacks35 | Global.BlueStacks3N;
			Global.IsSystemGuidExist = Info.IsSystemGuidExist;
			Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
			Logs.d(S.Action.DEBUG, "Stage 08");
			OnLoadInitialize(this, new EventArgs());
			Logs.d(S.Action.DEBUG, "Stage 09");
			Language.Load(BSTweakerReg.ReadLanguage());
			Logs.d(S.Action.DEBUG, "Stage 10");
			toolStripDropDownButtonLng.Click += ToolStripDropDownButtonLng_Click;
			if (!(version.StartsWith("2.5.") | version.StartsWith("2.6.") | version.StartsWith("2.7.") | version.StartsWith("2.10.") | version.StartsWith("2.50.") | version.StartsWith("2.52") | version.StartsWith("2.54") | version.StartsWith("2.55") | version.StartsWith("2.56") | version.StartsWith("2.60") | version.StartsWith("4.2.") | version.StartsWith("4.3.") | version.StartsWith("4.20.") | version.StartsWith("4.30")))
			{
				labelNotSupport.Visible = true;
			}
			P.DIR.Tweaker.Phones = (version.StartsWith("4.") ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones", "7.1") : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Phones", "4.4"));
			if (Global.BlueStacks4Pre)
			{
				comboBoxDataSizes.Visible = false;
				buttonWipeDataResize.Visible = false;
				labelNotSupported.Visible = true;
				checkBoxLockFactoryResetWipe.Visible = false;
				labelHintFactoryReset.Visible = false;
			}
			if (Global.BlueStacks3N)
			{
				checkedListBoxCompress.Items.RemoveAt(2);
				buttonWipeSDCard.Visible = false;
				comboBoxSDCardSizes.Visible = false;
				buttonWipeSDCardResize.Visible = false;
				tabControlMain.TabPages.Remove(tabPageBackup);
				panelDisableWindow.Visible = false;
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
			}
			if (Global.BlueStacks3)
			{
				dataGridViewProfiles.Visible = false;
				Button button = buttonProfileLoad;
				Button button2 = buttonProfileSaveUpdate;
				Button button3 = buttonProfileCreate;
				button.Visible = button2.Visible = button3.Visible = buttonProfileDelete.Visible = false;
			}
			string radioIndex = BSTweakerReg.ReadCheckUpdateTimer();
			SetRadioIndex(radioIndex);
			Logs.d(S.Action.DEBUG, "Stage END");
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
			Logs.d(S.Action.DEBUG, "Stage 08/01");
			gTabMain = new TabMain(this);
			Logs.d(S.Action.DEBUG, "Stage 08/02");
			gTabSettings = new TabSettings(this);
			Logs.d(S.Action.DEBUG, "Stage 08/03");
			gTabGonfig = new TabConfig(this);
			Logs.d(S.Action.DEBUG, "Stage 08/04");
			gTabHelpers = new TabHelpers(this);
			Logs.d(S.Action.DEBUG, "Stage 08/05");
			gTabFileCommander = new TabFileCommander(this);
			Logs.d(S.Action.DEBUG, "Stage 08/06");
			gTabUtils = new TabUtils(this);
			Logs.d(S.Action.DEBUG, "Stage 08/07");
			gTabOem = new TabOem(this);
			Logs.d(S.Action.DEBUG, "Stage 08/08");
			gTabAbout = new TabAbout(this);
			Logs.d(S.Action.DEBUG, "Stage 08/09");
			gTabBackup = new TabBackup(this);
			Logs.d(S.Action.DEBUG, "Stage 08/10");
			gFormFolderFileDialog = new FormFolderFileDialog();
			gFormProgress = new FormProgress();
			new Language(this);
		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			Language.Save("English.xml");
		}

		private void checkBoxWriteToFile_CheckedChanged(object sender, EventArgs e)
		{
			if (checkBoxWriteToFile.Checked)
			{
				Global.LogLevelCurrent = LogLevel.L_0;
				LogBase.WRITE_LOGGING = true;
				Utils.FirstTimeInitialize(false);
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
					stringBuilder.AppendLine("Phones exist: " + Directory.Exists(P.DIR.Tweaker.Phones).ToString());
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
					gTabSettings.TabPageSettings_Enter(sender, e);
					gTabGonfig.TabPageConfig_Enter(sender, e);
					gTabUtils.TabPageUtils_Enter(sender, e);
					gTabFileCommander.TabPageFileCommander_Enter(sender, e);
					Logs.L_3(S.Action.INFO, "Get Info", true);
					return;
				}
				catch (Exception e2)
				{
					Logs.E(S.Action.INFO, e2);
					return;
				}
			}
			LogBase.WRITE_LOGGING = false;
			Global.LogLevelCurrent = LogLevel.L_4;
			Utils.FirstTimeInitialize(false);
		}

		private void TimerAdb_Tick(object sender, EventArgs e)
		{
			labelBlueStacksRunning.Text = Lng.BS_RUNNING;
			pictureBoxBlueStacksRunning.Image = (Global.IsBlueStacksRunning ? Resources.GreenSphere : Resources.RedSphere);
			if (Global.IsBlueStacksRunning)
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
				Global.IsRWMount = false;
			}
			labelAdbStatus.Text = Lng.ADB_CONNECTED;
			pictureBoxAdbStatus.Image = (Global.IsAdbConnected ? Resources.GreenSphere : Resources.RedSphere);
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

		private void ToolStripDropDownButtonLng_Click(object sender, EventArgs e)
		{
			toolStripDropDownButtonLng.DropDownItems.Clear();
			new Language(this);
		}

		private void TimerLog_Tick(object sender, EventArgs e)
		{
			if (Global.QueueLog.Count > 0)
			{
				timerLog.Interval = 1;
				toolStripStatusLabelLog.Text = Global.QueueLog.Dequeue();
			}
			else if (timerLog.Interval != 100)
			{
				timerLog.Interval = 100;
			}
			if (toolStripStatusLabelLog.Text.Contains("True"))
			{
				toolStripStatusLabelLog.ForeColor = Color.Green;
			}
			else if (toolStripStatusLabelLog.Text.Contains("False"))
			{
				toolStripStatusLabelLog.ForeColor = Color.Black;
			}
			else
			{
				toolStripStatusLabelLog.ForeColor = Color.Red;
			}
			if (Global.Refactoring)
			{
				tabControlMain.Enabled = !Global.Worker.IsBusy && !Global.WorkerBusy;
			}
			else
			{
				tabControlMain.Enabled = !Global.Worker.IsBusy;
			}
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

		private void buttonRootOn_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonRoot_Click(sender, e);
		}

		private void buttonRootOff_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonRoot_Click(sender, e);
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
			gTabFileCommander.FCCopyRight();
		}

		private void buttonFCCopyLeft_Click(object sender, EventArgs e)
		{
			List<FileInfoExtend> list = new List<FileInfoExtend>();
			foreach (DataGridViewRow selectedRow in dataGridViewFCLeft.SelectedRows)
			{
				list.Add(selectedRow.DataBoundItem as FileInfoExtend);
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

		private void toolStripMenuItemGoToFolder_Click(object sender, EventArgs e)
		{
			gTabFileCommander.FCGoToFolder((sender as ToolStripMenuItem).Tag.ToString());
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
			defSize = base.Size;
			if (defSize.Width < 700)
			{
				defSize.Width = 700;
			}
			if (defSize.Height < 410)
			{
				defSize.Height = 410;
			}
			MaximumSize = defSize;
			MinimumSize = defSize;
			MainForm_Resize(sender, e);
		}

		private void MainForm_Resize(object sender, EventArgs e)
		{
			if (tabControlMain.SelectedTab == tabPageFileCommander)
			{
				fcSize = base.Size;
				fWindowState = base.WindowState;
			}
			tabControlMain.Size = new Size(base.Size.Width - 20, base.Size.Height - 65);
			panelBotttomInstance.Size = new Size(base.Size.Width - 24, 26);
			tabPageFileCommander.Size = new Size(tabControlMain.Size.Width - 8, tabControlMain.Size.Height - 26);
			panelFCRight.Location = new Point(tabPageFileCommander.Size.Width / 2, 0);
			Panel panel = panelFCLeft;
			Size size = (panelFCRight.Size = new Size
			{
				Width = tabPageFileCommander.Size.Width / 2,
				Height = tabPageFileCommander.Size.Height
			});
			panel.Size = size;
			DataGridView dataGridView = dataGridViewFCLeft;
			size = dataGridViewFCRight.Size = new Size
			{
				Width = tabPageFileCommander.Size.Width / 2 - 3,
				Height = tabPageFileCommander.Size.Height - 119
			};
			dataGridView.Size = size;
			Label label = labelFCFreeSpaceLeft;
			label.Location = labelFCFreeSpaceRight.Location = new Point(3, base.Size.Height - 134);
			labelDragAndDrop.Location = new Point(120, base.Size.Height - 134);
			if (defSize.Width == 700)
			{
				panelStatus.Location = new Point(base.Size.Width - 168, 3);
			}
			else
			{
				panelStatus.Location = new Point(base.Size.Width - 168 * base.Size.Width / 700, 3);
			}
			panelBotttomInstance.Location = new Point(3, base.Size.Height - 90);
		}

		private void tabControlMain_Selecting(object sender, TabControlCancelEventArgs e)
		{
			bool flag = tabControlMain.SelectedTab == tabPageFileCommander;
			base.FormBorderStyle = (flag ? FormBorderStyle.Sizable : FormBorderStyle.Sizable);
			base.MaximizeBox = flag;
			if (flag)
			{
				MaximumSize = new Size(0, 0);
				base.SizeGripStyle = SizeGripStyle.Auto;
			}
			else
			{
				MaximumSize = defSize;
				base.SizeGripStyle = SizeGripStyle.Hide;
			}
			base.WindowState = (flag ? fWindowState : FormWindowState.Normal);
			base.Size = (flag ? fcSize : new Size(defSize.Width, defSize.Height));
		}

		private void MainForm_Shown(object sender, EventArgs e)
		{
			IsShown = true;
			checkBoxWriteToFile.Checked = Global.Debug;
			Logs.d("Form loaded. Time:", Global.stopwatchTotal.ElapsedMilliseconds, true);
			try
			{
				if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, P.FILE.Offset)))
				{
					long result = 0L;
					long.TryParse(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, P.FILE.Offset)).Trim(), out result);
					numericUpDownStart.Value = result;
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
			BsGUID.DataVdiPatchBuildProp(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, P.FILE.Build_prop), (long)numericUpDownStart.Value);
		}

		private void buttonDisableLogRotator_Click(object sender, EventArgs e)
		{
			bool flag = Convert.ToBoolean((sender as Button).Tag);
			string startType = (flag ? "disabled" : "auto");
			Bs.ForceKillAll();
			Global.QueueLog.Clear();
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

		private void TimerInfo_Tick(object sender, EventArgs e)
		{
			Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
			if (tabControlMain.SelectedTab == tabPageMain)
			{
				buttonStopBS.Enabled = Global.IsBlueStacksRunning;
				buttonFullStopBS.Enabled = Global.IsBlueStacksRunning;
				if (!dataGridViewDiskSize.Focused)
				{
					Global.BsDataSizeList.DataSource = Info.GetBsDiskInfoList();
				}
			}
			if (tabControlMain.SelectedTab == tabPageSettings)
			{
				buttonPatchGUID.Enabled = !Global.IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.NotPatched;
				buttonUnpatchGUID.Enabled = !Global.IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonGUIDRandom.Enabled = !Global.IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonGUIDApply.Enabled = !Global.IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched && maskedTextBoxGUID_Data.MaskFull;
				maskedTextBoxGUID_Data.Enabled = !Global.IsBlueStacksRunning && Global.hHdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonPhoneApply.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
				Button button = buttonGoogleAdvIDRead;
				button.Enabled = buttonGoogleAdvIDChange.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
				labelStopBSForUseGUID.Visible = Global.IsBlueStacksRunning;
				labelStartBSForUsePhone.Visible = !Global.IsAdbConnected;
			}
			if (tabControlMain.SelectedTab == tabPageConfig)
			{
				Button button2 = buttonDPIApply;
				button2.Enabled = buttonResolutionApply.Enabled = !Global.IsBlueStacksRunning;
				buttonRAMApply.Enabled = !Global.IsBlueStacksRunning;
				if (!Global.BlueStacks3)
				{
					dataGridViewProfiles.Enabled = ((dataGridViewProfiles.RowCount > 0) ? true : false);
					buttonProfileLoad.Enabled = dataGridViewProfiles.RowCount > 0 && !Global.IsBlueStacksRunning;
					buttonProfileCreate.Enabled = dataGridViewProfiles.RowCount > 0 && !Global.IsBlueStacksRunning;
					buttonProfileSaveUpdate.Text = ((dataGridViewProfiles.RowCount > 0) ? Lng.UPDATE_PROFILE : Lng.ENABLE_PROFILE);
				}
				labelStopBSForUseResolution.Visible = Global.IsBlueStacksRunning;
			}
			if (tabControlMain.SelectedTab == tabPageHelpers)
			{
				if (Global.BlueStacks3)
				{
					buttonPremiumPatchOn.Enabled = !Global.IsBlueStacksRunning && Global.pPremiumState == PremiumState.NotPatched;
					buttonPremiumPatchOff.Enabled = !Global.IsBlueStacksRunning && Global.pPremiumState == PremiumState.Patched;
					labelStopBSPremium.Visible = Global.IsBlueStacksRunning;
				}
				bool flag3;
				bool enabled;
				if (Global.BlueStacks35 | Global.BlueStacks3N)
				{
					object selectedValue = comboBoxInstance.SelectedValue;
					Button button3 = buttonRootOn;
					flag3 = buttonRootOff.Visible = Info.IsRootUnlocked == RootState.Unlocked;
					enabled = button3.Visible = flag3;
					bool flag6 = enabled;
					buttonRootUnlock.Visible = !flag6;
					labelStartBSForUseRoot.Visible = !Global.IsAdbConnected && buttonRootOn.Visible;
					labelStopBSForUseRoot.Visible = Global.IsBlueStacksRunning && buttonRootUnlock.Visible;
					buttonPromoDisable.Enabled = !Global.IsBlueStacksRunning && Global.pPromoState == PromoState.NotPatched;
					buttonPromoEnable.Enabled = !Global.IsBlueStacksRunning && Global.pPromoState == PromoState.Patched;
					buttonDisableUpdaterPatch.Enabled = !Global.IsBlueStacksRunning && Global.pUpdaterState == UpdaterState.NotPatched;
					buttonDisableUpdaterUnPatch.Enabled = !Global.IsBlueStacksRunning && Global.pUpdaterState == UpdaterState.Patched;
					buttonThemePatchOn.Enabled = !Global.IsBlueStacksRunning && Global.pThemeState == ThemeState.NotPatched;
					buttonThemePatchOff.Enabled = !Global.IsBlueStacksRunning && Global.pThemeState == ThemeState.Patched;
				}
				else
				{
					Button button4 = buttonRootOn;
					enabled = buttonRootOff.Visible = true;
					button4.Visible = enabled;
					labelStartBSForUseRoot.Visible = !Global.IsAdbConnected;
					Button button5 = buttonDisableUpdaterUnPatch;
					enabled = buttonDisableUpdaterPatch.Enabled = !Helpers.IsUpdaterDisabled_2;
					button5.Enabled = !enabled;
				}
				buttonRootUnlock.Enabled = !Global.IsBlueStacksRunning;
				Button button6 = buttonRootOn;
				enabled = buttonRootOff.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
				button6.Enabled = enabled;
				Button button7 = buttonInstallSuperSu;
				enabled = buttonOpenSuperSu.Enabled = buttonRootOn.Enabled;
				button7.Enabled = enabled;
				Button button8 = buttonInstallSuperSu;
				enabled = buttonOpenSuperSu.Visible = buttonRootOn.Visible;
				button8.Visible = enabled;
				Button button9 = buttonPreinstalledShortcutsRemove;
				Button button10 = buttonPreinstalledShortcutsRestore;
				Button button11 = buttonGoogleSigninRemove;
				Button button12 = buttonGoogleSigninRestore;
				Button button13 = buttonDisablePurchaseOn;
				flag3 = button11.Enabled = button12.Enabled = button13.Enabled = buttonDisablePurchaseOff.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
				enabled = button10.Enabled = flag3;
				button9.Enabled = enabled;
				labelStartBSForUseHelpers.Visible = !Global.IsAdbConnected;
			}
			if (tabControlMain.SelectedTab == tabPageUtils)
			{
				buttonUtilsCompressFull.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected && checkedListBoxCompress.CheckedIndices.Count > 0;
				Button button14 = buttonWipeData;
				button14.Enabled = buttonWipeSDCard.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected && !checkBoxLockFactoryReset.Checked;
				labelStartBSForUseUtilsCompress.Visible = !Global.IsAdbConnected;
				labelStartBSForUseUtilsFactoryReset.Visible = !Global.IsAdbConnected;
				labelStopBSForUseUtilsFactoryReset.Visible = Global.IsBlueStacksRunning;
				buttonWipeDataResize.Enabled = !Global.IsBlueStacksRunning && !checkBoxLockFactoryResetWipe.Checked && comboBoxDataSizes.Items.Count > 0;
				buttonWipeSDCardResize.Enabled = !Global.IsBlueStacksRunning && !checkBoxLockFactoryResetWipe.Checked && comboBoxSDCardSizes.Items.Count > 0;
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
				buttonShell.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
				buttonFCCopyLeft.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected && dataGridViewFCLeft.RowCount > 0;
				buttonFCCopyRight.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
				Button button15 = buttonFCUpRight;
				Button button16 = buttonFCUpdateRight;
				bool flag3 = (toolStripMenuItemFCMakeFolderRight.Enabled = Global.IsAdbConnected);
				bool enabled = (button16.Enabled = flag3);
				button15.Enabled = enabled;
				toolStripMenuItemGoToFolder.Enabled = Global.IsAdbConnected;
				toolStripMenuItemFCDeleteLeft.Enabled = dataGridViewFCLeft.RowCount > 0;
				toolStripMenuItemFCDeleteRight.Enabled = Global.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
				ToolStripMenuItem toolStripMenuItem = toolStripMenuItemFCRenameRight;
				ToolStripMenuItem toolStripMenuItem2 = toolStripMenuItemFCChown;
				flag3 = toolStripMenuItemFCChmod.Enabled = Global.IsAdbConnected && dataGridViewFCRight.RowCount > 0;
				enabled = toolStripMenuItem2.Enabled = flag3;
				toolStripMenuItem.Enabled = enabled;
			}
			if (tabControlMain.SelectedTab == tabPageBackup)
			{
				buttonBackupCreateNew.Enabled = Global.IsBlueStacksRunning;
				buttonBackupLoad.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
			}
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

		private void button3_Click(object sender, EventArgs e)
		{
			new FcPanel().GetListDirectoryAndFileAndroid("/data/tmp");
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
				UniversalMethods.WorkerUniversal(WorkerForChildList_DoWork, WorkerForChildList_RunWorkerCompleted, checkBoxWithChild.Checked);
			}
		}

		private void WorkerForChildList_DoWork(object sender, DoWorkEventArgs e)
		{
			if ((bool)e.Argument)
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
		}

		private void WorkerForChildList_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			if (tabControlMain.SelectedTab == tabPageUtils)
			{
				if (gFormProgress != null)
				{
					gFormProgress.Close();
				}
				gTabUtils.TabPageUtils_Enter(sender, new EventArgs());
			}
		}

		private void dataGridViewDiskSize_Scroll(object sender, ScrollEventArgs e)
		{
			dataGridViewDiskSize.Focus();
		}

		private void checkBoxWithChild_CheckedChanged(object sender, EventArgs e)
		{
			comboBoxInstance_SelectedIndexChanged(sender, e);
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
			gTabHelpers.buttonInstallSuperSu_Click(sender, e);
		}

		private void buttonOpenSuperSu_Click(object sender, EventArgs e)
		{
			gTabHelpers.buttonOpenSuperSu_Click(sender, e);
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
				List<FileInfoExtend> list = new List<FileInfoExtend>();
				string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
				foreach (string text in array)
				{
					FileAttributes attributes = File.GetAttributes(text);
					if (attributes.HasFlag(FileAttributes.Directory))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						if (directoryInfo.Root.ToString() != Path.GetPathRoot(Global.CurrentPathFCLeft.FullName))
						{
							Logs.L_5(S.Action.Error, string.Format("Copying from {0} is not supported!", directoryInfo.Root));
							break;
						}
						FileInfoExtend item = new FileInfoExtend
						{
							Name = directoryInfo.Name,
							FullName = directoryInfo.FullName,
							Length = -1L,
							SLength = "Folder",
							LeftRigth = FileInfoExtend.LeftRightEnums.Windows,
							Type = FileInfoExtend.TypeEnums.Folder
						};
						list.Add(item);
					}
					else
					{
						FileInfo fileInfo = new FileInfo(text);
						if (Path.GetPathRoot(fileInfo.FullName) != Path.GetPathRoot(Global.CurrentPathFCLeft.FullName))
						{
							Logs.L_5(S.Action.Error, string.Format("Copying from {0} is not supported!", Path.GetPathRoot(fileInfo.FullName)));
							break;
						}
						FileInfoExtend item2 = new FileInfoExtend
						{
							Name = fileInfo.Name,
							FullName = fileInfo.FullName,
							Length = fileInfo.Length,
							SLength = fileInfo.Length.ToString("#,0"),
							LeftRigth = FileInfoExtend.LeftRightEnums.Windows,
							Type = FileInfoExtend.TypeEnums.File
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
	}
}
