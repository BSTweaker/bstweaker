using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;
using BlueStacksTweaker3.Properties;
using bs;

namespace BlueStacksTweaker3
{
	public partial class MainForm : Form
	{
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

		private bool DEBUG { get; set; }

		private bool IsShown { get; set; }

		private bool isElevated
		{
			get
			{
				return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
			}
		}

		public MainForm()
		{
			string fileName = Path.GetFileName(Process.GetCurrentProcess().MainModule.FileName);
			DEBUG = (fileName.ToLower().Contains("debug") ? true : false);
			if (DEBUG)
			{
				try
				{
					Go();
					return;
				}
				catch (Exception e)
				{
					new LogCatch("GO", e).Write();
					return;
				}
			}
			Go();
		}

		private void Go()
		{
			if (DEBUG)
			{
				Global.LogLevelCurrent = LogLevel.L_0;
				LogBase.WRITE_LOGGING = true;
			}
			Utils.FirstTimeInitialize(false);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 01", LogLevel.L_0).Write();
			}
			InitializeComponent();
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 02", LogLevel.L_0).Write();
			}
			VisualStyle.Buttons(tabPageBackup);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 03", LogLevel.L_0).Write();
			}
			if (!DEBUG)
			{
				Text = string.Format("{0} ({1}.{2}.{3}) {4}", "BlueStacks Tweaker 3", Assembly.GetExecutingAssembly().GetName().Version.Major, Assembly.GetExecutingAssembly().GetName().Version.Minor, Assembly.GetExecutingAssembly().GetName().Version.Build, "beta. Support BlueStacks 2.5.xx - 3.50.xx");
			}
			else
			{
				Text = string.Format("{0} ({1} {2})", "BlueStacks Tweaker 2", Assembly.GetExecutingAssembly().GetName().Version.ToString(), "Debug");
			}
			if (!ANDREY)
			{
				buttonDataVdiPatchBuildProp.Visible = false;
				buttonPatchFrontend.Visible = false;
				numericUpDownStart.Visible = false;
			}
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 04", LogLevel.L_0).Write();
			}
			MinimumSize = new Size(defSize.Width, defSize.Height);
			Timer timer = new Timer();
			timer.Enabled = true;
			timer.Interval = 100;
			timer.Tick += TimerLog_Tick;
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 05", LogLevel.L_0).Write();
			}
			Timer timer2 = new Timer();
			timer2.Enabled = true;
			timer2.Interval = 1000;
			timer2.Tick += TimerInfo_Tick;
			timerAdb = new Timer
			{
				Enabled = true,
				Interval = 1000
			};
			timerAdb.Tick += TimerAdb_Tick;
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 06", LogLevel.L_0).Write();
			}
			Global.CurrentPathFCLeft = new FileInfoExtend
			{
				FullName = Path.GetPathRoot(P.DIR.BST_SHARED_FOLDER)
			};
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 07", LogLevel.L_0).Write();
			}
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
			Global.BlueStacks35 = version.Contains("2.50");
			Global.BlueStacks3 = version.Contains("2.10") | Global.BlueStacks35;
			Global.IsSystemGuidExist = Info.IsSystemGuidExist;
			Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08", LogLevel.L_0).Write();
			}
			OnLoadInitialize(this, new EventArgs());
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 09", LogLevel.L_0).Write();
			}
			Language.Load(BSTweaker.ReadLanguage());
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 10", LogLevel.L_0).Write();
			}
			toolStripDropDownButtonLng.Click += ToolStripDropDownButtonLng_Click;
			if (!(version.Contains("2.5.") | version.Contains("2.6.") | version.Contains("2.7.") | version.Contains("2.10.") | version.Contains("2.50.")))
			{
				labelNotSupport.Visible = true;
			}
			if (Global.BlueStacks3)
			{
				dataGridViewProfiles.Visible = false;
				Button button = buttonProfileLoad;
				Button button2 = buttonProfileSaveUpdate;
				Button button3 = buttonProfileCreate;
				button.Visible = button2.Visible = button3.Visible = buttonProfileDelete.Visible = false;
			}
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage END", LogLevel.L_0).Write();
			}
		}

		public void OnLoadInitialize(object sender, EventArgs e)
		{
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/01", LogLevel.L_0).Write();
			}
			gTabMain = new TabMain(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/02", LogLevel.L_0).Write();
			}
			gTabSettings = new TabSettings(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/03", LogLevel.L_0).Write();
			}
			gTabGonfig = new TabConfig(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/04", LogLevel.L_0).Write();
			}
			gTabHelpers = new TabHelpers(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/05", LogLevel.L_0).Write();
			}
			gTabFileCommander = new TabFileCommander(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/06", LogLevel.L_0).Write();
			}
			gTabUtils = new TabUtils(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/07", LogLevel.L_0).Write();
			}
			gTabOem = new TabOem(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/08", LogLevel.L_0).Write();
			}
			gTabAbout = new TabAbout(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/09", LogLevel.L_0).Write();
			}
			gTabBackup = new TabBackup(this);
			if (DEBUG)
			{
				new Log(S.ACTION.DEBUG, "Stage 08/10", LogLevel.L_0).Write();
			}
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
					stringBuilder.AppendLine("Environment: " + P.DIR.CURRENT);
					stringBuilder.AppendLine("Phones exist: " + Directory.Exists(P.DIR.PHONES).ToString());
					stringBuilder.AppendLine("Utils exist: " + Directory.Exists(P.DIR.UTILS).ToString());
					stringBuilder.AppendLine("suX86 exist: " + File.Exists(Path.Combine(P.DIR.UTILS, P.FILE.SU_X86)).ToString());
					stringBuilder.AppendLine("HdPlusDevicesState: " + BsGUID.HdPlusDevicesStateChecker);
					stringBuilder.AppendLine("HdCommonState: " + BsGUID.HdCommonStateChecker);
					stringBuilder.AppendLine("RootState: " + Info.IsRootUnlocked);
					string guid = Info.Guid;
					stringBuilder.AppendLine("GUID: " + guid);
					stringBuilder.AppendLine("IMEI: " + Info.GetIMEI(guid));
					stringBuilder.AppendLine("AndroidID: " + Info.GetAndroidID(guid));
					stringBuilder.AppendLine("WiFiMAC: " + Info.GetWiFiMAC(guid));
					foreach (Info.BsStaticInfo bsStaticInfo in Info.GetBsStaticInfoList())
					{
						stringBuilder.AppendLine(bsStaticInfo.Name + " " + bsStaticInfo.Path);
					}
					new Log(S.ACTION.INFO + "\r\n", stringBuilder.ToString(), LogLevel.L_0).Write();
					gTabSettings.TabPageSettings_Enter(sender, e);
					gTabGonfig.TabPageConfig_Enter(sender, e);
					gTabUtils.TabPageUtils_Enter(sender, e);
					gTabFileCommander.TabPageFileCommander_Enter(sender, e);
					new Log(S.ACTION.INFO, "Get Info", true, LogLevel.L_0).Write();
					return;
				}
				catch (Exception e2)
				{
					new LogCatch(S.ACTION.INFO, e2).Write();
					return;
				}
			}
			LogBase.WRITE_LOGGING = false;
			Global.LogLevelCurrent = LogLevel.L_4;
			Utils.FirstTimeInitialize(false);
		}

		private void TimerAdb_Tick(object sender, EventArgs e)
		{
			labelBlueStacksRunning.Text = S.INFO.BS_RUNNING;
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
			labelAdbStatus.Text = S.INFO.ADB_CONNECTED;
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
				toolStripStatusLabelLog.Text = Global.QueueLog.Dequeue();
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
			if (Global.Worker.IsBusy)
			{
				tabControlMain.Enabled = false;
			}
			else
			{
				tabControlMain.Enabled = true;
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
			Process.Start(S.LINK.CHANNEL);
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
			gTabFileCommander.FCCopyLeft();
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
			checkBoxWriteToFile.Checked = DEBUG;
			try
			{
				if (File.Exists(Path.Combine(P.DIR.CURRENT, P.FILE.OFFSET)))
				{
					long result = 0L;
					long.TryParse(File.ReadAllText(Path.Combine(P.DIR.CURRENT, P.FILE.OFFSET)).Trim(), out result);
					numericUpDownStart.Value = result;
				}
			}
			catch
			{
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
			BsGUID.DataVdiPatchBuildProp(Path.Combine(P.DIR.CURRENT, P.FILE.BSPROP), (long)numericUpDownStart.Value);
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
			Process.Start(S.LINK.PDA);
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
			gTabAbout.ButtonCheckUpd_Click(sender, e);
		}

		private void TimerInfo_Tick(object sender, EventArgs e)
		{
			if (tabControlMain.SelectedTab == tabPageMain)
			{
				Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
				buttonStopBS.Enabled = Global.IsBlueStacksRunning;
				buttonFullStopBS.Enabled = Global.IsBlueStacksRunning;
				if (!dataGridViewDiskSize.Focused)
				{
					Global.BsDataSizeList.DataSource = Info.GetBsDiskInfoList();
				}
			}
			if (tabControlMain.SelectedTab == tabPageSettings)
			{
				BsGUID.HdUUIDState hdUUIDState = (Global.IsSystemGuidExist ? BsGUID.HdCommonStateChecker : BsGUID.HdPlusDevicesStateChecker);
				buttonPatchGUID.Enabled = !Global.IsBlueStacksRunning && hdUUIDState == BsGUID.HdUUIDState.NotPatched;
				buttonUnpatchGUID.Enabled = !Global.IsBlueStacksRunning && hdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonGUIDRandom.Enabled = !Global.IsBlueStacksRunning && hdUUIDState == BsGUID.HdUUIDState.Patched;
				buttonGUIDApply.Enabled = !Global.IsBlueStacksRunning && hdUUIDState == BsGUID.HdUUIDState.Patched && maskedTextBoxGUID_Data.MaskFull;
				maskedTextBoxGUID_Data.Enabled = !Global.IsBlueStacksRunning && hdUUIDState == BsGUID.HdUUIDState.Patched;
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
					buttonProfileSaveUpdate.Text = ((dataGridViewProfiles.RowCount > 0) ? S.INFO.UPDATE_PROFILE : S.INFO.ENABLE_PROFILE);
				}
				labelStopBSForUseResolution.Visible = Global.IsBlueStacksRunning;
			}
			if (tabControlMain.SelectedTab == tabPageHelpers)
			{
				bool flag3;
				bool enabled;
				if (Global.BlueStacks35)
				{
					Button button3 = buttonRootUnlock;
					Button button4 = buttonRootOn;
					flag3 = buttonRootOff.Visible = Info.IsRootUnlocked == RootState.Unlocked;
					enabled = button4.Visible = flag3;
					button3.Visible = !enabled;
					labelStartBSForUseRoot.Visible = !Global.IsAdbConnected && buttonRootOn.Visible;
					labelStopBSForUseRoot.Visible = Global.IsBlueStacksRunning && buttonRootUnlock.Visible;
				}
				else
				{
					Button button5 = buttonRootOn;
					enabled = buttonRootOff.Visible = true;
					button5.Visible = enabled;
					labelStartBSForUseRoot.Visible = !Global.IsAdbConnected;
				}
				buttonRootUnlock.Enabled = !Global.IsBlueStacksRunning;
				Button button6 = buttonRootOn;
				enabled = buttonRootOff.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
				button6.Enabled = enabled;
				Button button7 = buttonPreinstalledShortcutsRemove;
				Button button8 = buttonPreinstalledShortcutsRestore;
				Button button9 = buttonGoogleSigninRemove;
				Button button10 = buttonGoogleSigninRestore;
				Button button11 = buttonDisablePurchaseOn;
				flag3 = button9.Enabled = button10.Enabled = button11.Enabled = buttonDisablePurchaseOff.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected;
				enabled = button8.Enabled = flag3;
				button7.Enabled = enabled;
				labelStartBSForUseHelpers.Visible = !Global.IsAdbConnected;
			}
			if (tabControlMain.SelectedTab == tabPageUtils)
			{
				buttonUtilsCompressFull.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected && checkedListBoxCompress.CheckedIndices.Count > 0;
				Button button12 = buttonWipeData;
				button12.Enabled = buttonWipeSDCard.Enabled = Global.IsBlueStacksRunning && Global.IsAdbConnected && !checkBoxLockFactoryReset.Checked;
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
				Button button13 = buttonFCUpRight;
				Button button14 = buttonFCUpdateRight;
				bool flag3 = (toolStripMenuItemFCMakeFolderRight.Enabled = Global.IsAdbConnected);
				bool enabled = (button14.Enabled = flag3);
				button13.Enabled = enabled;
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

		private void button2_Click(object sender, EventArgs e)
		{
		}

		private void button3_Click(object sender, EventArgs e)
		{
			string arguments = "&is_landscape=true&package=com.speedsoftware.rootexplorer";
			new Http("http://127.0.0.1:2871/changeorientaion", arguments).Post();
			new Http("http://127.0.0.1:2872/refreshwindow").Get();
			new Http("http://127.0.0.1:2871/isgmvisible").Get();
			new Http("http://127.0.0.1:2872/refreshwindow").Get();
			new Http("http://127.0.0.1:2872/refreshwindow").Post();
		}

		private void buttonGoogleSignin_Click(object sender, EventArgs e)
		{
			gTabHelpers.ButtonGoogleSignin_Click(sender, e);
		}

		private void toolStripStatusLabelXDA_Click(object sender, EventArgs e)
		{
			Process.Start(S.LINK.XDA);
		}

		private void buttonFindPatchMyAppsOnly_Click(object sender, EventArgs e)
		{
			Process.Start(S.LINK.TAB_MY_APPS);
		}

		private void comboBoxInstance_SelectedIndexChanged(object sender, EventArgs e)
		{
			Instance obj = comboBoxInstance.SelectedValue as Instance;
			Adb.SpecificDevice = obj.BstEmulatorNameTcp;
			BSTweaker.BlueStacksAndroid = obj.Name;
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
				Global.ChildsSDCard = VirtualBox.GetChildForVdi(Info.SDCardVdi);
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
		}
	}
}
