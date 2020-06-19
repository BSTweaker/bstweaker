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
	partial class MainForm
	{
		private IContainer components;

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(BlueStacksTweaker.SplashScreen1), true, false);
			DevExpress.XtraBars.Docking2010.Views.Tabbed.DockingContainer dockingContainer = new DevExpress.XtraBars.Docking2010.Views.Tabbed.DockingContainer();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlueStacksTweaker.MainForm));
			this.documentGroupMain = new DevExpress.XtraBars.Docking2010.Views.Tabbed.DocumentGroup(this.components);
			this.document1 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.document3 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.document6 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.document4 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.document7 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.document2 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.document5 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.docLog = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.docInfo = new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document(this.components);
			this.ribbonPage2 = new DevExpress.XtraBars.Ribbon.RibbonPage();
			this.ribbonPage3 = new DevExpress.XtraBars.Ribbon.RibbonPage();
			this.dockManager = new DevExpress.XtraBars.Docking.DockManager(this.components);
			this.barAndDockingController1 = new DevExpress.XtraBars.BarAndDockingController(this.components);
			this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
			this.bar1 = new DevExpress.XtraBars.Bar();
			this.barItemLog = new DevExpress.XtraBars.BarStaticItem();
			this.barItemSite = new DevExpress.XtraBars.BarEditItem();
			this.repoItemHyperSite = new CustomControls.CustomRepositoryItemHyperLinkEdit();
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			this.repositoryItemHypertextLabel1 = new DevExpress.XtraEditors.Repository.RepositoryItemHypertextLabel();
			this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
			this.repositoryItemProgressBar1 = new DevExpress.XtraEditors.Repository.RepositoryItemProgressBar();
			this.repositoryItemHyperLinkEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit();
			this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
			this.repositoryItemTextEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
			this.repositoryItemHyperLinkEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit();
			this.dpMain = new DevExpress.XtraBars.Docking.DockPanel();
			this.dockPanel2_Container = new DevExpress.XtraBars.Docking.ControlContainer();
			this.tlpAnyVm = new System.Windows.Forms.TableLayoutPanel();
			this.adbServerControl1 = new CustomControls.AdbServerControl();
			this.anyVMMultiControl1 = new CustomControls.AnyVMMultiControl();
			this.anyVMControl1 = new CustomControls.AnyVMControl();
			this.dpInfo = new DevExpress.XtraBars.Docking.DockPanel();
			this.controlContainer2 = new DevExpress.XtraBars.Docking.ControlContainer();
			this.tlpInfo = new System.Windows.Forms.TableLayoutPanel();
			this.anyVMInfoControl1 = new CustomControls.AnyVMInfoControl();
			this.lcNoWarranty = new DevExpress.XtraEditors.LabelControl();
			this.sbFileManager = new CustomControls.CustomSimpleButton();
			this.dpLogsExtend = new DevExpress.XtraBars.Docking.DockPanel();
			this.dockPanel4_Container = new DevExpress.XtraBars.Docking.ControlContainer();
			this.logExendControl1 = new CustomControls.LogExendControl();
			this.dpRoot = new DevExpress.XtraBars.Docking.DockPanel();
			this.controlContainer1 = new DevExpress.XtraBars.Docking.ControlContainer();
			this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
			this.dpPhone = new DevExpress.XtraBars.Docking.DockPanel();
			this.controlContainer3 = new DevExpress.XtraBars.Docking.ControlContainer();
			this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
			this.anyVMPhoneControl1 = new CustomControls.AnyVMPhoneControl();
			this.dpSettings = new DevExpress.XtraBars.Docking.DockPanel();
			this.dockPanel1_Container = new DevExpress.XtraBars.Docking.ControlContainer();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.checkUpdateControl1 = new CustomControls.CheckUpdateControl();
			this.webServerControl2 = new CustomControls.WebServerControl();
			this.emulatorSelectorControl1 = new CustomControls.Controls.EmulatorSelectorControl();
			this.themeControl1 = new CustomControls.Controls.ThemeControl();
			this.languageControl1 = new CustomControls.Controls.LanguageControl();
			this.ceAdbAutoRestart = new DevExpress.XtraEditors.CheckEdit();
			this.dpHelpers = new DevExpress.XtraBars.Docking.DockPanel();
			this.controlContainer4 = new DevExpress.XtraBars.Docking.ControlContainer();
			this.panelControl4 = new DevExpress.XtraEditors.PanelControl();
			this.dpDevice = new DevExpress.XtraBars.Docking.DockPanel();
			this.controlContainer5 = new DevExpress.XtraBars.Docking.ControlContainer();
			this.panelControl5 = new DevExpress.XtraEditors.PanelControl();
			this.anyVMDeviceControl1 = new CustomControls.AnyVMDeviceControl();
			this.documentManager1 = new DevExpress.XtraBars.Docking2010.DocumentManager(this.components);
			this.tabbedView1 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.TabbedView(this.components);
			this.documentGroup1 = new DevExpress.XtraBars.Docking2010.Views.Tabbed.DocumentGroup(this.components);
			this.barLinkContainerItem1 = new DevExpress.XtraBars.BarLinkContainerItem();
			this.barEditItem1 = new DevExpress.XtraBars.BarEditItem();
			((System.ComponentModel.ISupportInitialize)this.documentGroupMain).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.document1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.document3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.document6).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.document4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.document7).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.document2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.document5).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.docLog).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.docInfo).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dockManager).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.barAndDockingController1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.barManager1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemHyperSite).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemHypertextLabel1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemTextEdit1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemProgressBar1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemHyperLinkEdit1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemTextEdit2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemTextEdit3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemHyperLinkEdit2).BeginInit();
			this.dpMain.SuspendLayout();
			this.dockPanel2_Container.SuspendLayout();
			this.tlpAnyVm.SuspendLayout();
			this.dpInfo.SuspendLayout();
			this.controlContainer2.SuspendLayout();
			this.tlpInfo.SuspendLayout();
			this.dpLogsExtend.SuspendLayout();
			this.dockPanel4_Container.SuspendLayout();
			this.dpRoot.SuspendLayout();
			this.controlContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.panelControl3).BeginInit();
			this.dpPhone.SuspendLayout();
			this.controlContainer3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.panelControl2).BeginInit();
			this.panelControl2.SuspendLayout();
			this.dpSettings.SuspendLayout();
			this.dockPanel1_Container.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.ceAdbAutoRestart.Properties).BeginInit();
			this.dpHelpers.SuspendLayout();
			this.controlContainer4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.panelControl4).BeginInit();
			this.dpDevice.SuspendLayout();
			this.controlContainer5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.panelControl5).BeginInit();
			this.panelControl5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.documentManager1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.tabbedView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.documentGroup1).BeginInit();
			base.SuspendLayout();
			this.documentGroupMain.Items.AddRange(new DevExpress.XtraBars.Docking2010.Views.Tabbed.Document[7] { this.document1, this.document3, this.document6, this.document4, this.document7, this.document2, this.document5 });
			this.document1.Caption = "Info";
			this.document1.ControlName = "dpInfo";
			this.document1.FloatLocation = new System.Drawing.Point(408, 152);
			this.document1.FloatSize = new System.Drawing.Size(500, 300);
			this.document1.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.document1.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.document1.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.document3.Caption = "Root";
			this.document3.ControlName = "dpRoot";
			this.document3.FloatLocation = new System.Drawing.Point(354, 139);
			this.document3.FloatSize = new System.Drawing.Size(500, 300);
			this.document3.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.document3.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.document3.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.document6.Caption = "Helpers";
			this.document6.ControlName = "dpHelpers";
			this.document6.FloatLocation = new System.Drawing.Point(434, 140);
			this.document6.FloatSize = new System.Drawing.Size(200, 200);
			this.document6.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.document6.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.document6.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.document4.Caption = "Phone";
			this.document4.ControlName = "dpPhone";
			this.document4.FloatLocation = new System.Drawing.Point(439, 143);
			this.document4.FloatSize = new System.Drawing.Size(500, 300);
			this.document4.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.document4.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.document4.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.document7.Caption = "Device";
			this.document7.ControlName = "dpDevice";
			this.document7.FloatLocation = new System.Drawing.Point(671, 141);
			this.document7.FloatSize = new System.Drawing.Size(200, 200);
			this.document7.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.document7.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.document7.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.document2.Caption = "Logs";
			this.document2.ControlName = "dpLogsExtend";
			this.document2.FloatLocation = new System.Drawing.Point(592, 152);
			this.document2.FloatSize = new System.Drawing.Size(500, 300);
			this.document2.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.document2.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.document2.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.document5.Caption = "Settings";
			this.document5.ControlName = "dpSettings";
			this.document5.FloatLocation = new System.Drawing.Point(659, 140);
			this.document5.FloatSize = new System.Drawing.Size(500, 300);
			this.document5.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.document5.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.document5.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.docLog.Caption = "Logs";
			this.docLog.ControlName = "dpLogsExtend";
			this.docLog.FloatLocation = new System.Drawing.Point(550, 342);
			this.docLog.FloatSize = new System.Drawing.Size(500, 300);
			this.docLog.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.docLog.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.docLog.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.docInfo.Caption = "Info";
			this.docInfo.ControlName = "dpInfo";
			this.docInfo.FloatLocation = new System.Drawing.Point(326, 246);
			this.docInfo.FloatSize = new System.Drawing.Size(200, 200);
			this.docInfo.Properties.AllowClose = DevExpress.Utils.DefaultBoolean.False;
			this.docInfo.Properties.AllowFloat = DevExpress.Utils.DefaultBoolean.True;
			this.docInfo.Properties.AllowFloatOnDoubleClick = DevExpress.Utils.DefaultBoolean.True;
			this.ribbonPage2.Name = "ribbonPage2";
			this.ribbonPage2.Text = "ribbonPage2";
			this.ribbonPage3.Name = "ribbonPage3";
			this.ribbonPage3.Text = "ribbonPage3";
			this.dockManager.Controller = this.barAndDockingController1;
			this.dockManager.DockingOptions.ShowCloseButton = false;
			this.dockManager.DockingOptions.ShowMaximizeButton = false;
			this.dockManager.Form = this;
			this.dockManager.MenuManager = this.barManager1;
			this.dockManager.RootPanels.AddRange(new DevExpress.XtraBars.Docking.DockPanel[8] { this.dpMain, this.dpInfo, this.dpLogsExtend, this.dpRoot, this.dpPhone, this.dpSettings, this.dpHelpers, this.dpDevice });
			this.dockManager.TopZIndexControls.AddRange(new string[11]
			{
				"DevExpress.XtraBars.BarDockControl", "DevExpress.XtraBars.StandaloneBarDockControl", "System.Windows.Forms.StatusBar", "System.Windows.Forms.MenuStrip", "System.Windows.Forms.StatusStrip", "DevExpress.XtraBars.Ribbon.RibbonStatusBar", "DevExpress.XtraBars.Ribbon.RibbonControl", "DevExpress.XtraBars.Navigation.OfficeNavigationBar", "DevExpress.XtraBars.Navigation.TileNavPane", "DevExpress.XtraBars.TabFormControl",
				"DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl"
			});
			this.barAndDockingController1.PropertiesBar.AllowLinkLighting = false;
			this.barManager1.AllowCustomization = false;
			this.barManager1.AllowQuickCustomization = false;
			this.barManager1.AllowShowToolbarsPopup = false;
			this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[1] { this.bar1 });
			this.barManager1.Controller = this.barAndDockingController1;
			this.barManager1.DockControls.Add(this.barDockControlTop);
			this.barManager1.DockControls.Add(this.barDockControlBottom);
			this.barManager1.DockControls.Add(this.barDockControlLeft);
			this.barManager1.DockControls.Add(this.barDockControlRight);
			this.barManager1.DockManager = this.dockManager;
			this.barManager1.Form = this;
			this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[2] { this.barItemLog, this.barItemSite });
			this.barManager1.MaxItemId = 13;
			this.barManager1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[8] { this.repositoryItemHypertextLabel1, this.repositoryItemTextEdit1, this.repositoryItemProgressBar1, this.repositoryItemHyperLinkEdit1, this.repoItemHyperSite, this.repositoryItemTextEdit2, this.repositoryItemTextEdit3, this.repositoryItemHyperLinkEdit2 });
			this.barManager1.StatusBar = this.bar1;
			this.bar1.BarName = "Пользовательская 2";
			this.bar1.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
			this.bar1.DockCol = 0;
			this.bar1.DockRow = 0;
			this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
			this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[2]
			{
				new DevExpress.XtraBars.LinkPersistInfo(this.barItemLog),
				new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.Width, this.barItemSite, "", false, true, true, 121)
			});
			this.bar1.OptionsBar.AllowQuickCustomization = false;
			this.bar1.OptionsBar.DrawDragBorder = false;
			this.bar1.OptionsBar.UseWholeRow = true;
			this.bar1.Text = "Пользовательская 2";
			this.barItemLog.AutoSize = DevExpress.XtraBars.BarStaticItemSize.Spring;
			this.barItemLog.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.barItemLog.Caption = "Info";
			this.barItemLog.Id = 0;
			this.barItemLog.ItemAppearance.Normal.Options.UseTextOptions = true;
			this.barItemLog.ItemAppearance.Normal.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.barItemLog.Name = "barItemLog";
			this.barItemSite.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
			this.barItemSite.ContentHorizontalAlignment = DevExpress.XtraBars.BarItemContentAlignment.Far;
			this.barItemSite.Edit = this.repoItemHyperSite;
			this.barItemSite.EditValue = "www.bstweaker.tk";
			this.barItemSite.Id = 8;
			this.barItemSite.Name = "barItemSite";
			this.barItemSite.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(barItemSite_ItemClick);
			this.repoItemHyperSite.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.repoItemHyperSite.Appearance.Options.UseBackColor = true;
			this.repoItemHyperSite.Appearance.Options.UseFont = true;
			this.repoItemHyperSite.Appearance.Options.UseTextOptions = true;
			this.repoItemHyperSite.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.repoItemHyperSite.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.repoItemHyperSite.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.repoItemHyperSite.Name = "repoItemHyperSite";
			this.barDockControlTop.CausesValidation = false;
			this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
			this.barDockControlTop.Manager = this.barManager1;
			this.barDockControlTop.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.barDockControlTop.Size = new System.Drawing.Size(820, 0);
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 395);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.barDockControlBottom.Size = new System.Drawing.Size(820, 25);
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 0);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 395);
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(820, 0);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.barDockControlRight.Size = new System.Drawing.Size(0, 395);
			this.repositoryItemHypertextLabel1.Name = "repositoryItemHypertextLabel1";
			this.repositoryItemTextEdit1.AutoHeight = false;
			this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
			this.repositoryItemProgressBar1.Name = "repositoryItemProgressBar1";
			this.repositoryItemHyperLinkEdit1.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold);
			this.repositoryItemHyperLinkEdit1.Appearance.Options.UseFont = true;
			this.repositoryItemHyperLinkEdit1.Appearance.Options.UseTextOptions = true;
			this.repositoryItemHyperLinkEdit1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.repositoryItemHyperLinkEdit1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.repositoryItemHyperLinkEdit1.Name = "repositoryItemHyperLinkEdit1";
			this.repositoryItemTextEdit2.AutoHeight = false;
			this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
			this.repositoryItemTextEdit3.AutoHeight = false;
			this.repositoryItemTextEdit3.Name = "repositoryItemTextEdit3";
			this.repositoryItemHyperLinkEdit2.AutoHeight = false;
			this.repositoryItemHyperLinkEdit2.Name = "repositoryItemHyperLinkEdit2";
			this.dpMain.Controls.Add(this.dockPanel2_Container);
			this.dpMain.Dock = DevExpress.XtraBars.Docking.DockingStyle.Left;
			this.dpMain.FloatSize = new System.Drawing.Size(500, 300);
			this.dpMain.ID = new System.Guid("a92c367e-e2a8-43b9-9a00-5ea6e3cc969e");
			this.dpMain.Location = new System.Drawing.Point(0, 0);
			this.dpMain.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.dpMain.Name = "dpMain";
			this.dpMain.OriginalSize = new System.Drawing.Size(300, 200);
			this.dpMain.Size = new System.Drawing.Size(300, 395);
			this.dpMain.Text = "Main";
			this.dockPanel2_Container.Controls.Add(this.tlpAnyVm);
			this.dockPanel2_Container.Location = new System.Drawing.Point(3, 30);
			this.dockPanel2_Container.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.dockPanel2_Container.Name = "dockPanel2_Container";
			this.dockPanel2_Container.Size = new System.Drawing.Size(293, 362);
			this.dockPanel2_Container.TabIndex = 0;
			this.tlpAnyVm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.tlpAnyVm.ColumnCount = 1;
			this.tlpAnyVm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tlpAnyVm.Controls.Add(this.adbServerControl1, 0, 4);
			this.tlpAnyVm.Controls.Add(this.anyVMMultiControl1, 0, 1);
			this.tlpAnyVm.Controls.Add(this.anyVMControl1, 0, 2);
			this.tlpAnyVm.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpAnyVm.Location = new System.Drawing.Point(0, 0);
			this.tlpAnyVm.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.tlpAnyVm.Name = "tlpAnyVm";
			this.tlpAnyVm.RowCount = 5;
			this.tlpAnyVm.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tlpAnyVm.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tlpAnyVm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tlpAnyVm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0f));
			this.tlpAnyVm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39f));
			this.tlpAnyVm.Size = new System.Drawing.Size(293, 362);
			this.tlpAnyVm.TabIndex = 3;
			this.adbServerControl1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.adbServerControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.adbServerControl1.Appearance.Options.UseBackColor = true;
			this.adbServerControl1.Location = new System.Drawing.Point(4, 327);
			this.adbServerControl1.Margin = new System.Windows.Forms.Padding(4);
			this.adbServerControl1.Name = "adbServerControl1";
			this.adbServerControl1.Size = new System.Drawing.Size(285, 31);
			this.adbServerControl1.TabIndex = 2;
			this.anyVMMultiControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.anyVMMultiControl1.Appearance.Options.UseBackColor = true;
			this.anyVMMultiControl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.anyVMMultiControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.anyVMMultiControl1.Location = new System.Drawing.Point(4, 5);
			this.anyVMMultiControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.anyVMMultiControl1.Name = "anyVMMultiControl1";
			this.anyVMMultiControl1.Size = new System.Drawing.Size(285, 41);
			this.anyVMMultiControl1.TabIndex = 0;
			this.anyVMControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.anyVMControl1.Appearance.Options.UseBackColor = true;
			this.anyVMControl1.Cursor = System.Windows.Forms.Cursors.Default;
			this.anyVMControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.anyVMControl1.Location = new System.Drawing.Point(4, 56);
			this.anyVMControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.anyVMControl1.Name = "anyVMControl1";
			this.anyVMControl1.Size = new System.Drawing.Size(285, 262);
			this.anyVMControl1.TabIndex = 1;
			this.dpInfo.Controls.Add(this.controlContainer2);
			this.dpInfo.DockedAsTabbedDocument = true;
			this.dpInfo.FloatLocation = new System.Drawing.Point(408, 152);
			this.dpInfo.FloatSize = new System.Drawing.Size(500, 300);
			this.dpInfo.ID = new System.Guid("ff338dbc-352c-4fca-b531-82183566c59a");
			this.dpInfo.Name = "dpInfo";
			this.dpInfo.OriginalSize = new System.Drawing.Size(200, 200);
			this.dpInfo.SavedIndex = 1;
			this.dpInfo.SavedMdiDocument = true;
			this.dpInfo.Text = "Info";
			this.controlContainer2.Controls.Add(this.tlpInfo);
			this.controlContainer2.Location = new System.Drawing.Point(0, 0);
			this.controlContainer2.Margin = new System.Windows.Forms.Padding(4, 90, 4, 90);
			this.controlContainer2.Name = "controlContainer2";
			this.controlContainer2.Size = new System.Drawing.Size(514, 361);
			this.controlContainer2.TabIndex = 0;
			this.tlpInfo.ColumnCount = 2;
			this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tlpInfo.Controls.Add(this.anyVMInfoControl1, 0, 0);
			this.tlpInfo.Controls.Add(this.lcNoWarranty, 1, 1);
			this.tlpInfo.Controls.Add(this.sbFileManager, 0, 1);
			this.tlpInfo.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpInfo.Location = new System.Drawing.Point(0, 0);
			this.tlpInfo.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.tlpInfo.Name = "tlpInfo";
			this.tlpInfo.RowCount = 2;
			this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tlpInfo.Size = new System.Drawing.Size(514, 361);
			this.tlpInfo.TabIndex = 0;
			this.anyVMInfoControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.anyVMInfoControl1.Appearance.Options.UseBackColor = true;
			this.tlpInfo.SetColumnSpan(this.anyVMInfoControl1, 2);
			this.anyVMInfoControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.anyVMInfoControl1.Location = new System.Drawing.Point(4, 18);
			this.anyVMInfoControl1.Margin = new System.Windows.Forms.Padding(4, 18, 4, 18);
			this.anyVMInfoControl1.Name = "anyVMInfoControl1";
			this.anyVMInfoControl1.Size = new System.Drawing.Size(506, 280);
			this.anyVMInfoControl1.TabIndex = 0;
			this.anyVMInfoControl1.Load += new System.EventHandler(anyVMInfoControl1_Load);
			this.lcNoWarranty.AllowHtmlString = true;
			this.lcNoWarranty.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lcNoWarranty.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold);
			this.lcNoWarranty.Appearance.ForeColor = System.Drawing.Color.Red;
			this.lcNoWarranty.Appearance.Options.UseFont = true;
			this.lcNoWarranty.Appearance.Options.UseForeColor = true;
			this.lcNoWarranty.Appearance.Options.UseTextOptions = true;
			this.lcNoWarranty.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.lcNoWarranty.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.lcNoWarranty.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
			this.lcNoWarranty.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.lcNoWarranty.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.lcNoWarranty.Location = new System.Drawing.Point(261, 318);
			this.lcNoWarranty.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.lcNoWarranty.Name = "lcNoWarranty";
			this.lcNoWarranty.Size = new System.Drawing.Size(249, 41);
			this.lcNoWarranty.TabIndex = 1;
			this.lcNoWarranty.Text = "This version is for testers only!!!";
			this.sbFileManager.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFileManager.ImageOptions.Image = BlueStacksTweaker.Properties.Resources.column_24x24;
			this.sbFileManager.Location = new System.Drawing.Point(4, 326);
			this.sbFileManager.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.sbFileManager.Name = "sbFileManager";
			this.sbFileManager.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFileManager.Size = new System.Drawing.Size(189, 33);
			this.sbFileManager.TabIndex = 2;
			this.sbFileManager.Text = "File Manager";
			this.sbFileManager.Click += new System.EventHandler(sbFileManager_Click);
			this.dpLogsExtend.Controls.Add(this.dockPanel4_Container);
			this.dpLogsExtend.DockedAsTabbedDocument = true;
			this.dpLogsExtend.FloatLocation = new System.Drawing.Point(592, 152);
			this.dpLogsExtend.FloatSize = new System.Drawing.Size(500, 300);
			this.dpLogsExtend.ID = new System.Guid("d1daaeb2-957f-488a-bc8c-6de12d51fb71");
			this.dpLogsExtend.Name = "dpLogsExtend";
			this.dpLogsExtend.OriginalSize = new System.Drawing.Size(200, 200);
			this.dpLogsExtend.SavedIndex = 2;
			this.dpLogsExtend.SavedMdiDocument = true;
			this.dpLogsExtend.Text = "Logs";
			this.dockPanel4_Container.Controls.Add(this.logExendControl1);
			this.dockPanel4_Container.Location = new System.Drawing.Point(0, 0);
			this.dockPanel4_Container.Margin = new System.Windows.Forms.Padding(4, 90, 4, 90);
			this.dockPanel4_Container.Name = "dockPanel4_Container";
			this.dockPanel4_Container.Size = new System.Drawing.Size(514, 361);
			this.dockPanel4_Container.TabIndex = 0;
			this.logExendControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.logExendControl1.Location = new System.Drawing.Point(0, 0);
			this.logExendControl1.Margin = new System.Windows.Forms.Padding(4, 39, 4, 39);
			this.logExendControl1.Name = "logExendControl1";
			this.logExendControl1.Size = new System.Drawing.Size(514, 361);
			this.logExendControl1.TabIndex = 0;
			this.dpRoot.Controls.Add(this.controlContainer1);
			this.dpRoot.DockedAsTabbedDocument = true;
			this.dpRoot.FloatLocation = new System.Drawing.Point(354, 139);
			this.dpRoot.FloatSize = new System.Drawing.Size(500, 300);
			this.dpRoot.ID = new System.Guid("67847a78-db91-4823-a53a-4ce86e3afdab");
			this.dpRoot.Name = "dpRoot";
			this.dpRoot.OriginalSize = new System.Drawing.Size(200, 200);
			this.dpRoot.SavedIndex = 3;
			this.dpRoot.SavedMdiDocument = true;
			this.dpRoot.Text = "Root";
			this.controlContainer1.Controls.Add(this.panelControl3);
			this.controlContainer1.Location = new System.Drawing.Point(0, 0);
			this.controlContainer1.Margin = new System.Windows.Forms.Padding(4, 90, 4, 90);
			this.controlContainer1.Name = "controlContainer1";
			this.controlContainer1.Size = new System.Drawing.Size(514, 361);
			this.controlContainer1.TabIndex = 0;
			this.panelControl3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelControl3.Location = new System.Drawing.Point(0, 0);
			this.panelControl3.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.panelControl3.Name = "panelControl3";
			this.panelControl3.Size = new System.Drawing.Size(514, 361);
			this.panelControl3.TabIndex = 1;
			this.dpPhone.Controls.Add(this.controlContainer3);
			this.dpPhone.DockedAsTabbedDocument = true;
			this.dpPhone.FloatLocation = new System.Drawing.Point(439, 143);
			this.dpPhone.FloatSize = new System.Drawing.Size(500, 300);
			this.dpPhone.ID = new System.Guid("3dd61368-729c-40a3-81f2-77591651bfa1");
			this.dpPhone.Name = "dpPhone";
			this.dpPhone.OriginalSize = new System.Drawing.Size(200, 200);
			this.dpPhone.SavedIndex = 4;
			this.dpPhone.SavedMdiDocument = true;
			this.dpPhone.Text = "Phone";
			this.controlContainer3.Controls.Add(this.panelControl2);
			this.controlContainer3.Location = new System.Drawing.Point(0, 0);
			this.controlContainer3.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.controlContainer3.Name = "controlContainer3";
			this.controlContainer3.Size = new System.Drawing.Size(514, 361);
			this.controlContainer3.TabIndex = 0;
			this.panelControl2.Controls.Add(this.anyVMPhoneControl1);
			this.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelControl2.Location = new System.Drawing.Point(0, 0);
			this.panelControl2.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.panelControl2.Name = "panelControl2";
			this.panelControl2.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);
			this.panelControl2.Size = new System.Drawing.Size(514, 361);
			this.panelControl2.TabIndex = 1;
			this.anyVMPhoneControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.anyVMPhoneControl1.Location = new System.Drawing.Point(2, 20);
			this.anyVMPhoneControl1.Margin = new System.Windows.Forms.Padding(4, 18, 4, 2);
			this.anyVMPhoneControl1.Name = "anyVMPhoneControl1";
			this.anyVMPhoneControl1.PhoneBrand = null;
			this.anyVMPhoneControl1.PhoneManufacturer = null;
			this.anyVMPhoneControl1.PhoneModel = null;
			this.anyVMPhoneControl1.PhoneNumber = null;
			this.anyVMPhoneControl1.Size = new System.Drawing.Size(510, 339);
			this.anyVMPhoneControl1.SubCountry = null;
			this.anyVMPhoneControl1.SubOperator = null;
			this.anyVMPhoneControl1.SubPhone = null;
			this.anyVMPhoneControl1.TabIndex = 0;
			this.dpSettings.Controls.Add(this.dockPanel1_Container);
			this.dpSettings.DockedAsTabbedDocument = true;
			this.dpSettings.FloatLocation = new System.Drawing.Point(659, 140);
			this.dpSettings.FloatSize = new System.Drawing.Size(500, 300);
			this.dpSettings.ID = new System.Guid("84ae5493-4999-4694-88e0-a1ce4f07e190");
			this.dpSettings.Name = "dpSettings";
			this.dpSettings.OriginalSize = new System.Drawing.Size(200, 200);
			this.dpSettings.SavedIndex = 5;
			this.dpSettings.SavedMdiDocument = true;
			this.dpSettings.Text = "Settings";
			this.dockPanel1_Container.Controls.Add(this.tableLayoutPanel1);
			this.dockPanel1_Container.Location = new System.Drawing.Point(0, 0);
			this.dockPanel1_Container.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.dockPanel1_Container.Name = "dockPanel1_Container";
			this.dockPanel1_Container.Size = new System.Drawing.Size(514, 361);
			this.dockPanel1_Container.TabIndex = 0;
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.Controls.Add(this.checkUpdateControl1, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.webServerControl2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.emulatorSelectorControl1, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.themeControl1, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.languageControl1, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.ceAdbAutoRestart, 0, 5);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(4, 18, 4, 18);
			this.tableLayoutPanel1.RowCount = 6;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new System.Drawing.Size(514, 361);
			this.tableLayoutPanel1.TabIndex = 13;
			this.checkUpdateControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.checkUpdateControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.checkUpdateControl1.Appearance.Options.UseBackColor = true;
			this.checkUpdateControl1.Location = new System.Drawing.Point(261, 20);
			this.checkUpdateControl1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 10);
			this.checkUpdateControl1.Name = "checkUpdateControl1";
			this.tableLayoutPanel1.SetRowSpan(this.checkUpdateControl1, 4);
			this.checkUpdateControl1.Size = new System.Drawing.Size(245, 210);
			this.checkUpdateControl1.TabIndex = 6;
			this.webServerControl2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.webServerControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.webServerControl2.Appearance.Options.UseBackColor = true;
			this.webServerControl2.Location = new System.Drawing.Point(8, 20);
			this.webServerControl2.Margin = new System.Windows.Forms.Padding(4, 2, 4, 10);
			this.webServerControl2.Name = "webServerControl2";
			this.webServerControl2.Size = new System.Drawing.Size(245, 66);
			this.webServerControl2.TabIndex = 11;
			this.emulatorSelectorControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.emulatorSelectorControl1.Location = new System.Drawing.Point(8, 96);
			this.emulatorSelectorControl1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 2);
			this.emulatorSelectorControl1.Name = "emulatorSelectorControl1";
			this.emulatorSelectorControl1.Size = new System.Drawing.Size(245, 48);
			this.emulatorSelectorControl1.TabIndex = 13;
			this.themeControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.themeControl1.Location = new System.Drawing.Point(8, 146);
			this.themeControl1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 2);
			this.themeControl1.Name = "themeControl1";
			this.themeControl1.Size = new System.Drawing.Size(245, 48);
			this.themeControl1.TabIndex = 14;
			this.languageControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.languageControl1.Location = new System.Drawing.Point(8, 196);
			this.languageControl1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 2);
			this.languageControl1.Name = "languageControl1";
			this.languageControl1.Size = new System.Drawing.Size(245, 48);
			this.languageControl1.TabIndex = 15;
			this.ceAdbAutoRestart.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.ceAdbAutoRestart.Location = new System.Drawing.Point(8, 321);
			this.ceAdbAutoRestart.Margin = new System.Windows.Forms.Padding(4, 22, 4, 2);
			this.ceAdbAutoRestart.Name = "ceAdbAutoRestart";
			this.ceAdbAutoRestart.Properties.Caption = "ADB Server Auto Restart";
			this.ceAdbAutoRestart.Size = new System.Drawing.Size(245, 20);
			this.ceAdbAutoRestart.TabIndex = 12;
			this.ceAdbAutoRestart.Tag = "";
			this.dpHelpers.Controls.Add(this.controlContainer4);
			this.dpHelpers.DockedAsTabbedDocument = true;
			this.dpHelpers.FloatLocation = new System.Drawing.Point(434, 140);
			this.dpHelpers.ID = new System.Guid("ffeaeed2-89e5-49f5-9042-df42a6fd6e4b");
			this.dpHelpers.Name = "dpHelpers";
			this.dpHelpers.OriginalSize = new System.Drawing.Size(200, 200);
			this.dpHelpers.SavedIndex = 6;
			this.dpHelpers.SavedMdiDocument = true;
			this.dpHelpers.Text = "Helpers";
			this.controlContainer4.Controls.Add(this.panelControl4);
			this.controlContainer4.Location = new System.Drawing.Point(0, 0);
			this.controlContainer4.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.controlContainer4.Name = "controlContainer4";
			this.controlContainer4.Size = new System.Drawing.Size(514, 361);
			this.controlContainer4.TabIndex = 0;
			this.panelControl4.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelControl4.Location = new System.Drawing.Point(0, 0);
			this.panelControl4.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.panelControl4.Name = "panelControl4";
			this.panelControl4.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);
			this.panelControl4.Size = new System.Drawing.Size(514, 361);
			this.panelControl4.TabIndex = 0;
			this.dpDevice.Controls.Add(this.controlContainer5);
			this.dpDevice.DockedAsTabbedDocument = true;
			this.dpDevice.FloatLocation = new System.Drawing.Point(671, 141);
			this.dpDevice.ID = new System.Guid("87599405-f801-4924-b5ab-26210db8d826");
			this.dpDevice.Name = "dpDevice";
			this.dpDevice.Options.ShowCloseButton = false;
			this.dpDevice.OriginalSize = new System.Drawing.Size(200, 200);
			this.dpDevice.SavedIndex = 7;
			this.dpDevice.SavedMdiDocument = true;
			this.dpDevice.Text = "Device";
			this.controlContainer5.Controls.Add(this.panelControl5);
			this.controlContainer5.Location = new System.Drawing.Point(0, 0);
			this.controlContainer5.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.controlContainer5.Name = "controlContainer5";
			this.controlContainer5.Size = new System.Drawing.Size(514, 361);
			this.controlContainer5.TabIndex = 0;
			this.panelControl5.Controls.Add(this.anyVMDeviceControl1);
			this.panelControl5.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelControl5.Location = new System.Drawing.Point(0, 0);
			this.panelControl5.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.panelControl5.Name = "panelControl5";
			this.panelControl5.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);
			this.panelControl5.Size = new System.Drawing.Size(514, 361);
			this.panelControl5.TabIndex = 1;
			this.anyVMDeviceControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.anyVMDeviceControl1.Location = new System.Drawing.Point(2, 20);
			this.anyVMDeviceControl1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			this.anyVMDeviceControl1.Name = "anyVMDeviceControl1";
			this.anyVMDeviceControl1.Size = new System.Drawing.Size(510, 339);
			this.anyVMDeviceControl1.TabIndex = 2;
			this.documentManager1.BarAndDockingController = this.barAndDockingController1;
			this.documentManager1.ContainerControl = this;
			this.documentManager1.MenuManager = this.barManager1;
			this.documentManager1.View = this.tabbedView1;
			this.documentManager1.ViewCollection.AddRange(new DevExpress.XtraBars.Docking2010.Views.BaseView[1] { this.tabbedView1 });
			this.tabbedView1.AppearancePage.Header.FontSizeDelta = -1;
			this.tabbedView1.AppearancePage.Header.Options.UseFont = true;
			this.tabbedView1.AppearancePage.Header.Options.UseTextOptions = true;
			this.tabbedView1.AppearancePage.Header.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.tabbedView1.AppearancePage.HeaderActive.FontSizeDelta = -1;
			this.tabbedView1.AppearancePage.HeaderActive.Options.UseFont = true;
			this.tabbedView1.AppearancePage.HeaderActive.Options.UseTextOptions = true;
			this.tabbedView1.AppearancePage.HeaderActive.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.tabbedView1.AppearancePage.HeaderDisabled.FontSizeDelta = -1;
			this.tabbedView1.AppearancePage.HeaderDisabled.Options.UseFont = true;
			this.tabbedView1.AppearancePage.HeaderDisabled.Options.UseTextOptions = true;
			this.tabbedView1.AppearancePage.HeaderDisabled.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.tabbedView1.AppearancePage.HeaderHotTracked.FontSizeDelta = -1;
			this.tabbedView1.AppearancePage.HeaderHotTracked.Options.UseFont = true;
			this.tabbedView1.AppearancePage.HeaderSelected.FontSizeDelta = -1;
			this.tabbedView1.AppearancePage.HeaderSelected.Options.UseFont = true;
			this.tabbedView1.AppearancePage.HeaderSelected.Options.UseTextOptions = true;
			this.tabbedView1.AppearancePage.HeaderSelected.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.tabbedView1.DocumentGroups.AddRange(new DevExpress.XtraBars.Docking2010.Views.Tabbed.DocumentGroup[1] { this.documentGroupMain });
			this.tabbedView1.Documents.AddRange(new DevExpress.XtraBars.Docking2010.Views.BaseDocument[7] { this.document1, this.document3, this.document5, this.document7, this.document2, this.document6, this.document4 });
			dockingContainer.Element = this.documentGroupMain;
			this.tabbedView1.RootContainer.Nodes.AddRange(new DevExpress.XtraBars.Docking2010.Views.Tabbed.DockingContainer[1] { dockingContainer });
			this.barLinkContainerItem1.Caption = "barLinkContainerItem1";
			this.barLinkContainerItem1.Id = 1;
			this.barLinkContainerItem1.Name = "barLinkContainerItem1";
			this.barEditItem1.Caption = "barEditItem1";
			this.barEditItem1.Edit = this.repositoryItemHyperLinkEdit2;
			this.barEditItem1.Id = 11;
			this.barEditItem1.Name = "barEditItem1";
			base.Appearance.Options.UseFont = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(820, 420);
			base.Controls.Add(this.dpMain);
			base.Controls.Add(this.barDockControlLeft);
			base.Controls.Add(this.barDockControlRight);
			base.Controls.Add(this.barDockControlBottom);
			base.Controls.Add(this.barDockControlTop);
			base.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
			base.Name = "MainForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BlueStacks Tweaker";
			((System.ComponentModel.ISupportInitialize)this.documentGroupMain).EndInit();
			((System.ComponentModel.ISupportInitialize)this.document1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.document3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.document6).EndInit();
			((System.ComponentModel.ISupportInitialize)this.document4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.document7).EndInit();
			((System.ComponentModel.ISupportInitialize)this.document2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.document5).EndInit();
			((System.ComponentModel.ISupportInitialize)this.docLog).EndInit();
			((System.ComponentModel.ISupportInitialize)this.docInfo).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dockManager).EndInit();
			((System.ComponentModel.ISupportInitialize)this.barAndDockingController1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.barManager1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemHyperSite).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemHypertextLabel1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemTextEdit1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemProgressBar1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemHyperLinkEdit1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemTextEdit2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemTextEdit3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repositoryItemHyperLinkEdit2).EndInit();
			this.dpMain.ResumeLayout(false);
			this.dockPanel2_Container.ResumeLayout(false);
			this.tlpAnyVm.ResumeLayout(false);
			this.dpInfo.ResumeLayout(false);
			this.controlContainer2.ResumeLayout(false);
			this.tlpInfo.ResumeLayout(false);
			this.tlpInfo.PerformLayout();
			this.dpLogsExtend.ResumeLayout(false);
			this.dockPanel4_Container.ResumeLayout(false);
			this.dpRoot.ResumeLayout(false);
			this.controlContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.panelControl3).EndInit();
			this.dpPhone.ResumeLayout(false);
			this.controlContainer3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.panelControl2).EndInit();
			this.panelControl2.ResumeLayout(false);
			this.dpSettings.ResumeLayout(false);
			this.dockPanel1_Container.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.ceAdbAutoRestart.Properties).EndInit();
			this.dpHelpers.ResumeLayout(false);
			this.controlContainer4.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.panelControl4).EndInit();
			this.dpDevice.ResumeLayout(false);
			this.controlContainer5.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.panelControl5).EndInit();
			this.panelControl5.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.documentManager1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.tabbedView1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.documentGroup1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private RibbonPage ribbonPage2;

		private RibbonPage ribbonPage3;

		private DockManager dockManager;

		private DockPanel dpMain;

		private ControlContainer dockPanel2_Container;

		private DockPanel dpLogsExtend;

		private ControlContainer dockPanel4_Container;

		private LogExendControl logExendControl1;

		private DocumentManager documentManager1;

		private Document docLog;

		private AnyVMControl anyVMControl1;

		private Document docInfo;

		private TableLayoutPanel tlpAnyVm;

		private AdbServerControl adbServerControl1;

		private AnyVMMultiControl anyVMMultiControl1;

		private DocumentGroup documentGroup1;

		private DockPanel dpInfo;

		private ControlContainer controlContainer2;

		private AnyVMInfoControl anyVMInfoControl1;

		private Document document1;

		private Document document2;

		private Document document3;

		private DockPanel dpRoot;

		private ControlContainer controlContainer1;

		private TableLayoutPanel tlpInfo;

		private Document document4;

		private DockPanel dpPhone;

		private ControlContainer controlContainer3;

		private BarDockControl barDockControlLeft;

		private BarManager barManager1;

		private Bar bar1;

		private BarStaticItem barItemLog;

		private BarDockControl barDockControlTop;

		private BarDockControl barDockControlBottom;

		private BarDockControl barDockControlRight;

		private BarLinkContainerItem barLinkContainerItem1;

		private RepositoryItemProgressBar repositoryItemProgressBar1;

		private RepositoryItemHyperLinkEdit repositoryItemHyperLinkEdit1;

		private RepositoryItemHypertextLabel repositoryItemHypertextLabel1;

		private RepositoryItemTextEdit repositoryItemTextEdit1;

		private BarEditItem barItemSite;

		private CustomRepositoryItemHyperLinkEdit repoItemHyperSite;

		private RepositoryItemTextEdit repositoryItemTextEdit2;

		private RepositoryItemTextEdit repositoryItemTextEdit3;

		private BarAndDockingController barAndDockingController1;

		private RepositoryItemHyperLinkEdit repositoryItemHyperLinkEdit2;

		private BarEditItem barEditItem1;

		private Document document5;

		private DockPanel dpSettings;

		private ControlContainer dockPanel1_Container;

		private CheckUpdateControl checkUpdateControl1;

		private PanelControl panelControl2;

		private LabelControl lcNoWarranty;

		private PanelControl panelControl3;

		private WebServerControl webServerControl2;

		private Document document6;

		private DockPanel dpHelpers;

		private ControlContainer controlContainer4;

		private PanelControl panelControl4;

		private Document document7;

		private DockPanel dpDevice;

		private ControlContainer controlContainer5;

		private PanelControl panelControl5;

		private TabbedView tabbedView1;

		private DocumentGroup documentGroupMain;

		private CustomSimpleButton sbFileManager;

		private TableLayoutPanel tableLayoutPanel1;

		private CheckEdit ceAdbAutoRestart;

		private EmulatorSelectorControl emulatorSelectorControl1;

		private ThemeControl themeControl1;

		private LanguageControl languageControl1;

		private AnyVMDeviceControl anyVMDeviceControl1;

		private AnyVMPhoneControl anyVMPhoneControl1;
	}
}
