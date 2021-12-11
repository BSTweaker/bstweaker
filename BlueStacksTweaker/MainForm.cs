using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading.Tasks;
using System.Windows.Forms;
using BlueStacksTweaker.Properties;
using CustomControls;
using CustomControls.Controls;
using CustomControls.Helpers;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraWaitForm;
using Engine;
using NLog;
using VirtualMachines;

namespace BlueStacksTweaker
{
	public partial class MainForm : XtraForm, ILanguage
	{
		private Logger log = LogManager.GetCurrentClassLogger();

		public FileManagerForm FileManagerForm;

		private BSRootControl bsRootControl1;

		private BSHelpersControl bsHelpersControl1;

		private BSXposedControl bsXposedControl1;

		private BSHiddenFeatureControl bsHiddenFeatureControl1;

		private AnyVMCompressControl compressorControl1;

		private ProgressPanel progressPanel1;

		private BSFactoryResetControl bSFactoryResetControl1;

		public MainForm()
		{
			try
			{
				_ = MainEngine.Instance;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				Application.Exit();
				Environment.Exit(1);
			}
			string key = ((!string.IsNullOrEmpty(Engine.Settings.Instance.Theme) && ThemeSource.Instance.Source.ContainsKey(Engine.Settings.Instance.Theme)) ? Engine.Settings.Instance.Theme : (Engine.Settings.Instance.Theme = ThemeSource.Instance.Source.FirstOrDefault().Key));
			UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Bezier, ThemeSource.Instance.Source[key]);
			InitializeComponent();
			LanguageHelper.Instance.AddSubscriber(this);
			tabbedView1.QueryControl += (o, e) =>
			{
			};
			base.Load += OnLoad;
			base.FormClosing += OnClosing;
		}

		private void OnClosing(object sender, FormClosingEventArgs e)
		{
			SavePosition();
		}

		private void OnLoad(object sender, EventArgs e)
		{
			DynamicControls();
			BackColorInit();
			sbFileManager.ImageOptions.Image = Resources.column_24x24.ChangeColor(ThemeSource.Instance.MyHighlightColor);
			Subscribe();
			AttachHelpers();
			string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
			TitleInit(version);
			checkUpdateControl1.VersionChecker += CheckUpdateControl1_VersionChecker;
			checkUpdateControl1.CurrentVersion = version;
			Task.Factory.StartNew(() =>
			{
				new DebugInfo().Collect(version);
			});
			if (MainEngine.Instance.AnyVMCollection != null)
			{
				MainEngine.Instance.AnyVMCollection.LoadDataAsync();
			}
			if (MainEngine.Instance.AdbServerMonitor != null)
			{
				MainEngine.Instance.AdbServerMonitor.StartMonitoring(1000);
			}
			if (MainEngine.Instance.AnyVMMonitor != null)
			{
				MainEngine.Instance.AnyVMMonitor.StartMonitoring(1000);
			}
			ceAdbAutoRestart.CheckedChanged += CeAutoConnect_CheckedChanged;
			MainEngine.Instance.AdbServerMonitor.AutoRestart = Engine.Settings.Instance.AdbAutoRestart;
			ceAdbAutoRestart.DataBindings.Add("Checked", MainEngine.Instance.AdbServerMonitor, "AutoRestart");
			LanguageHelper.Instance.Refresh(this);
			if (!MainEngine.Instance.CheckVersionSupport(out var version2))
			{
				ShowAttention(version2);
			}
			log.Info("Ready:{0:0}", (DateTime.UtcNow - Program.TimeInit).TotalMilliseconds);
			SetPosition();
		}

		private void CheckUpdateControl1_VersionChecker(object sender, EventArgs e)
		{
			dockManager.ActivePanel = dpSettings;
		}

		private void CeAutoConnect_CheckedChanged(object sender, EventArgs e)
		{
			Engine.Settings instance = Engine.Settings.Instance;
			instance.AdbAutoRestart = MainEngine.Instance.AdbServerMonitor.AutoRestart = (sender as CheckEdit).Checked;
			Engine.Settings.Instance.Save();
		}

		private void barItemSite_ItemClick(object sender, ItemClickEventArgs e)
		{
			new CheckUpdate().OpenSite();
		}

		private void SetPosition()
		{
			int num = Engine.Settings.Instance.StartPosX;
			int num2 = Engine.Settings.Instance.StartPosY;
			try
			{
				if (num < 0)
				{
					num = 10;
				}
				if (num2 < 0)
				{
					num2 = 10;
				}
				if (num > Screen.PrimaryScreen.Bounds.Width - 100 || num2 > Screen.PrimaryScreen.Bounds.Height - 100)
				{
					num = 10;
					num2 = 10;
				}
				base.Left = num;
				base.Top = num2;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		private void SavePosition()
		{
			Engine.Settings.Instance.StartPosX = base.Left;
			Engine.Settings.Instance.StartPosY = base.Top;
			Engine.Settings.Instance.Save();
		}

		private void ShowAttention(string vmVersion)
		{
			string text = LanguageHelper.GetStaticText("Static.NotSupport");
			if (!text.Contains("{0}"))
			{
				text += "{0}";
			}
			LabelControl value = new LabelControl
			{
				Text = string.Format(text, vmVersion),
				Font = new Font(Font, FontStyle.Bold),
				ForeColor = Color.Red,
				Location = new Point(3, 3)
			};
			foreach (object control2 in anyVMInfoControl1.Controls)
			{
				if (control2 is Control control)
				{
					control.Top += 20;
				}
			}
			anyVMInfoControl1.Controls.Add(value);
		}

		private void sbWebServerStart_Click(object sender, EventArgs e)
		{
			MainEngine.Instance.AnyVMWebServer.RunAll(Engine.Settings.Instance.ApiKey, Engine.Settings.Instance.ApiAddress, Engine.Settings.Instance.ApiPort);
		}

		private void barItemFM_ItemClick(object sender, ItemClickEventArgs e)
		{
			if (FileManagerForm == null)
			{
				FileManagerForm = new FileManagerForm();
				LanguageHelper.Instance.AddSubscriber(FileManagerForm);
				FileManagerForm.FormClosed += Fm_FormClosed;
				CloseBox = false;
				FileManagerForm.Show();
			}
		}

		private void Fm_FormClosed(object sender, FormClosedEventArgs e)
		{
			LanguageHelper.Instance.RemoveSubscriber(FileManagerForm);
			FileManagerForm.Dispose();
			FileManagerForm = null;
			CloseBox = true;
		}

		private void sbFileManager_Click(object sender, EventArgs e)
		{
			if (FileManagerForm == null)
			{
				FileManagerForm = new FileManagerForm();
				LanguageHelper.Instance.AddSubscriber(FileManagerForm);
				FileManagerForm.FormClosed += Fm_FormClosed;
				CloseBox = false;
				FileManagerForm.Show();
			}
		}

		private void anyVMInfoControl1_Load(object sender, EventArgs e)
		{
		}

		private void TitleInit(string version)
		{
			Text = "BlueStacks Tweaker 6 (" + version + ") beta. Support BlueStacks 4.150 - 5.4";
			BaseDocument baseDocument = tabbedView1.Documents.FirstOrDefault((BaseDocument d) => d.ControlName == "dpInfo");
			if (baseDocument != null)
			{
				tabbedView1.ActivateDocument(baseDocument.Control);
			}
			dockManager.ActivePanel = dpMain;
		}

		private void BackColorInit()
		{
			Color myBackColor = ThemeSource.Instance.MyBackColor;
			foreach (DockPanel panel in dockManager.Panels)
			{
				panel.BackColor = myBackColor;
			}
			if (anyVMControl1 != null)
			{
				anyVMControl1.gridView1.Appearance.Empty.BackColor = myBackColor;
				anyVMControl1.gridView1.Appearance.Row.BackColor = myBackColor;
			}
			if (logExendControl1.lbLog != null)
			{
				logExendControl1.lbLog.BackColor = myBackColor;
			}
			for (int i = 1; i <= 5; i++)
			{
				if (base.Controls.Find("panelControl" + i.ToString(), true).FirstOrDefault() is PanelControl panelControl)
				{
					panelControl.BorderStyle = BorderStyles.NoBorder;
					panelControl.BackColor = myBackColor;
				}
			}
			Refresh();
		}

		private void DynamicControls()
		{
			if (Engine.Settings.Instance.Emulator >= Emulator.Nox6)
			{
				dpPhone.Visibility = DockVisibility.Hidden;
			}
			if (Engine.Settings.Instance.Emulator == Emulator.BlueStacks5_arabica || Engine.Settings.Instance.Emulator == Emulator.BlueStacks5_nxt || Engine.Settings.Instance.Emulator == Emulator.BlueStacks5_nxt_hyperv)
			{
				dpPhone.Visibility = DockVisibility.Hidden;
				dpDevice.Visibility = DockVisibility.Hidden;
				AddBSHiddenFeatureControl();
				AddBSFactoryResetControl();
			}
			if (Engine.Settings.Instance.Emulator < Emulator.Memu7)
			{
				AddBSRootControl();
				if (Engine.Settings.Instance.Emulator != Emulator.BlueStacks5_arabica && Engine.Settings.Instance.Emulator != Emulator.BlueStacks5_nxt && Engine.Settings.Instance.Emulator != Emulator.BlueStacks5_nxt_hyperv)
				{
					AddBSHelperControl();
				}
				if (Engine.Settings.Instance.Emulator != Emulator.BlueStacks4_64_hyperv && Engine.Settings.Instance.Emulator != Emulator.BlueStacks5_nxt_hyperv)
				{
					AddCompressorControl();
				}
				AddBSXposedControl();
			}
			if (Engine.Settings.Instance.Emulator >= Emulator.Memu7)
			{
				dpRoot.Visibility = DockVisibility.Hidden;
				dpHelpers.Visibility = DockVisibility.Hidden;
			}
			if (Engine.Settings.Instance.Emulator >= Emulator.Nox6)
			{
				dpDevice.Visibility = DockVisibility.Hidden;
			}
		}

		private void AddBSRootControl()
		{
			bsRootControl1 = new BSRootControl();
			bsRootControl1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			bsRootControl1.Location = new Point(3, 18);
			bsRootControl1.Margin = new Padding(3, 21, 3, 21);
			bsRootControl1.Name = "bsRootControl1";
			bsRootControl1.Size = new Size(flpRoot.Width, 70);
			bsRootControl1.TabIndex = 0;
			flpRoot.Controls.Add(bsRootControl1);
		}

		private void AddBSHelperControl()
		{
			bsHelpersControl1 = new BSHelpersControl();
			bsHelpersControl1.Location = new Point(3, 18);
			bsHelpersControl1.Margin = new Padding(3, 2, 3, 2);
			bsHelpersControl1.Name = "bsHelpersControl1";
			bsHelpersControl1.Size = new Size(flpHelpers.Width, 70);
			bsHelpersControl1.TabIndex = 0;
			flpHelpers.Controls.Add(bsHelpersControl1);
		}

		private void AddBSXposedControl()
		{
			bsXposedControl1 = new BSXposedControl();
			bsXposedControl1.Location = new Point(3, 2);
			bsXposedControl1.Margin = new Padding(3, 2, 3, 2);
			bsXposedControl1.Name = "bsXposedControl1";
			bsXposedControl1.TabIndex = 0;
			flpRoot.Controls.Add(bsXposedControl1);
		}

		private void AddBSHiddenFeatureControl()
		{
			bsHiddenFeatureControl1 = new BSHiddenFeatureControl();
			bsHiddenFeatureControl1.Location = new Point(3, 100);
			bsHiddenFeatureControl1.Margin = new Padding(3, 2, 3, 2);
			bsHiddenFeatureControl1.Name = "bsHiddenFeatureControl1";
			bsHiddenFeatureControl1.Size = new Size(flpHelpers.Width, 39);
			bsHiddenFeatureControl1.TabIndex = 1;
			flpHelpers.Controls.Add(bsHiddenFeatureControl1);
		}

		private void AddBSFactoryResetControl()
		{
			bSFactoryResetControl1 = new BSFactoryResetControl();
			bSFactoryResetControl1.Location = new Point(3, 100);
			bSFactoryResetControl1.Margin = new Padding(3, 2, 3, 2);
			bSFactoryResetControl1.Name = "bsHiddenFeatureControl1";
			bSFactoryResetControl1.Size = new Size(flpHelpers.Width, 39);
			bSFactoryResetControl1.TabIndex = 1;
			flpHelpers.Controls.Add(bSFactoryResetControl1);
		}

		private void AddCompressorControl()
		{
			compressorControl1 = new AnyVMCompressControl();
			compressorControl1.Location = new Point(3, 140);
			compressorControl1.Margin = new Padding(3, 2, 3, 2);
			compressorControl1.Name = "compressorControl1";
			compressorControl1.Size = new Size(flpHelpers.Width, 39);
			compressorControl1.TabIndex = 2;
			flpHelpers.Controls.Add(compressorControl1);
		}

		private void Subscribe()
		{
			MainEngine.Instance.EmulatorChanged += new SmartExitHelper().Instance_EmulatorChanged;
			if (MainEngine.Instance.AnyVMCollection != null)
			{
				MainEngine.Instance.AnyVMCollection.LoadingDataChanged += AnyVMCollection_LoadingDataChanged;
			}
		}

		private void AttachHelpers()
		{
			new LogSimpleHelper(barItemLog);
			barManager1.HighlightedLinkChanged += (object o, HighlightedLinkChangedEventArgs e) =>
			{
				repoItemHyperSite.Appearance.ForeColor = (((e.Link as BarEditItemLink)?.Edit.Name == "repoItemHyperSite") ? CommonColors.GetSystemColor(CommonColors.HighlightText) : EditorsSkins.GetSkin(base.LookAndFeel.ActiveLookAndFeel).Colors.GetColor(EditorsSkins.SkinHyperlinkTextColor));
			};
			UserLookAndFeel.Default.StyleChanged += Default_StyleChanged;
		}

		private void Default_StyleChanged(object sender, EventArgs e)
		{
			Skin skin = CommonSkins.GetSkin(base.LookAndFeel);
			Color hotTrackColor = Color.FromArgb(60, 113, 168, 243);
			anyVMControl1._GridHotTrackHelper.HotTrackColor = hotTrackColor;
			anyVMControl1.ReadOnlyColor = skin.Colors["ReadOnly"];
			BackColorInit();
		}

		private void AnyVMCollection_LoadingDataChanged(object sender, EventArgsBool e)
		{
			this.InvokeEx(() =>
			{
				anyVMMultiControl1.Visible = !e.Value;
				anyVMControl1.Visible = !e.Value;
				ProgressPanelInit();
				progressPanel1.Visible = e.Value;
			});
		}

		private void ProgressPanelInit()
		{
			if (progressPanel1 == null)
			{
				progressPanel1 = new ProgressPanel
				{
					Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right),
					AutoWidth = true,
					BarAnimationElementThickness = 2,
					ContentAlignment = ContentAlignment.MiddleCenter,
					Location = new Point(3, 2),
					Margin = new Padding(3, 2, 3, 2),
					Name = "progressPanel1",
					Size = new Size(287, 50),
					TabIndex = 4
				};
				progressPanel1.Height = anyVMMultiControl1.Height + anyVMControl1.Height;
				tlpAnyVm.Controls.Add(progressPanel1, 0, 0);
			}
		}

		public void UpdateLanguage(ResXResourceSet set)
		{
			this.LanguageTranslator(set);
		}
	}
}
