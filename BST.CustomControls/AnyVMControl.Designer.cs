using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Helpers;
using CustomControls.Properties;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Engine;
using Engine.Sub;
using VirtualMachines;

namespace CustomControls
{
	partial class AnyVMControl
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
			this.colIsBusy = new DevExpress.XtraGrid.Columns.GridColumn();
			this.gridControl1 = new DevExpress.XtraGrid.GridControl();
			this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.colIsPrimary = new DevExpress.XtraGrid.Columns.GridColumn();
			this.repoItemPrimary = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
			this.colIsChecked = new DevExpress.XtraGrid.Columns.GridColumn();
			this.repoItemCeIsChecked = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
			this.colVmName = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colVmTitle = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colProgress = new DevExpress.XtraGrid.Columns.GridColumn();
			this.repoItemProgressEmpty = new DevExpress.XtraEditors.Repository.RepositoryItemProgressBar();
			this.colAction = new DevExpress.XtraGrid.Columns.GridColumn();
			this.repoItemCeAction = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
			this.colIsConnected = new DevExpress.XtraGrid.Columns.GridColumn();
			this.repoItemCeIsConnected = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
			this.colCbIsConnected = new DevExpress.XtraGrid.Columns.GridColumn();
			this.coCblIsRunning = new DevExpress.XtraGrid.Columns.GridColumn();
			this.repoItemProgressBar = new DevExpress.XtraEditors.Repository.RepositoryItemProgressBar();
			this.popupMenu1 = new DevExpress.XtraBars.PopupMenu(this.components);
			this.bbiReloadVms = new DevExpress.XtraBars.BarButtonItem();
			this.bbiStopAll = new DevExpress.XtraBars.BarButtonItem();
			this.bbiForceKill = new DevExpress.XtraBars.BarButtonItem();
			this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			this.bbiSubCreate = new DevExpress.XtraBars.BarSubItem();
			this.bbiCreateVm71 = new DevExpress.XtraBars.BarButtonItem();
			this.bbiCreateVm76 = new DevExpress.XtraBars.BarButtonItem();
			this.bbiCreateVm51 = new DevExpress.XtraBars.BarButtonItem();
			this.bbiCreateVm44 = new DevExpress.XtraBars.BarButtonItem();
			((System.ComponentModel.ISupportInitialize)this.gridControl1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.gridView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemPrimary).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemCeIsChecked).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemProgressEmpty).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemCeAction).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemCeIsConnected).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemProgressBar).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.popupMenu1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.barManager1).BeginInit();
			base.SuspendLayout();
			this.colIsBusy.Caption = "IsBusy";
			this.colIsBusy.FieldName = "IsBusy";
			this.colIsBusy.Name = "colIsBusy";
			this.colIsBusy.UnboundType = DevExpress.Data.UnboundColumnType.Boolean;
			this.gridControl1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gridControl1.Location = new System.Drawing.Point(0, 0);
			this.gridControl1.MainView = this.gridView1;
			this.gridControl1.Name = "gridControl1";
			this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[6] { this.repoItemCeIsChecked, this.repoItemCeAction, this.repoItemCeIsConnected, this.repoItemPrimary, this.repoItemProgressBar, this.repoItemProgressEmpty });
			this.gridControl1.Size = new System.Drawing.Size(361, 250);
			this.gridControl1.TabIndex = 0;
			this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[1] { this.gridView1 });
			this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[10] { this.colIsPrimary, this.colIsChecked, this.colVmName, this.colVmTitle, this.colProgress, this.colAction, this.colIsConnected, this.colIsBusy, this.colCbIsConnected, this.coCblIsRunning });
			this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
			this.gridView1.GridControl = this.gridControl1;
			this.gridView1.Name = "gridView1";
			this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
			this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
			this.gridView1.OptionsView.ShowColumnHeaders = false;
			this.gridView1.OptionsView.ShowGroupPanel = false;
			this.gridView1.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.False;
			this.gridView1.OptionsView.ShowIndicator = false;
			this.gridView1.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
			this.gridView1.RowHeight = 32;
			this.colIsPrimary.Caption = "IsPrimary";
			this.colIsPrimary.ColumnEdit = this.repoItemPrimary;
			this.colIsPrimary.FieldName = "IsPrimary";
			this.colIsPrimary.MaxWidth = 27;
			this.colIsPrimary.MinWidth = 27;
			this.colIsPrimary.Name = "colIsPrimary";
			this.colIsPrimary.Visible = true;
			this.colIsPrimary.VisibleIndex = 0;
			this.colIsPrimary.Width = 27;
			this.repoItemPrimary.AutoHeight = false;
			this.repoItemPrimary.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Radio;
			this.repoItemPrimary.Name = "repoItemPrimary";
			this.colIsChecked.Caption = "IsChecked";
			this.colIsChecked.ColumnEdit = this.repoItemCeIsChecked;
			this.colIsChecked.FieldName = "IsChecked";
			this.colIsChecked.MaxWidth = 27;
			this.colIsChecked.MinWidth = 27;
			this.colIsChecked.Name = "colIsChecked";
			this.colIsChecked.Visible = true;
			this.colIsChecked.VisibleIndex = 1;
			this.colIsChecked.Width = 27;
			this.repoItemCeIsChecked.AutoHeight = false;
			this.repoItemCeIsChecked.Name = "repoItemCeIsChecked";
			this.colVmName.Caption = "VmName";
			this.colVmName.FieldName = "VmName";
			this.colVmName.Name = "colVmName";
			this.colVmName.OptionsColumn.AllowEdit = false;
			this.colVmName.OptionsColumn.ReadOnly = true;
			this.colVmName.Width = 154;
			this.colVmTitle.Caption = "Title";
			this.colVmTitle.FieldName = "Title";
			this.colVmTitle.Name = "colVmTitle";
			this.colVmTitle.OptionsColumn.AllowEdit = false;
			this.colVmTitle.OptionsColumn.ReadOnly = true;
			this.colVmTitle.Visible = true;
			this.colVmTitle.VisibleIndex = 2;
			this.colVmTitle.Width = 159;
			this.colProgress.Caption = "Progress";
			this.colProgress.ColumnEdit = this.repoItemProgressEmpty;
			this.colProgress.FieldName = "Progress";
			this.colProgress.MinWidth = 27;
			this.colProgress.Name = "colProgress";
			this.colProgress.Visible = false;
			this.colProgress.VisibleIndex = -1;
			this.colProgress.Width = 86;
			this.repoItemProgressEmpty.EndColor = System.Drawing.Color.Transparent;
			this.repoItemProgressEmpty.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
			this.repoItemProgressEmpty.LookAndFeel.UseDefaultLookAndFeel = false;
			this.repoItemProgressEmpty.Name = "repoItemProgressEmpty";
			this.repoItemProgressEmpty.StartColor = System.Drawing.Color.Transparent;
			this.colAction.Caption = "Action";
			this.colAction.ColumnEdit = this.repoItemCeAction;
			this.colAction.FieldName = "IsRunning";
			this.colAction.MaxWidth = 27;
			this.colAction.MinWidth = 27;
			this.colAction.Name = "colAction";
			this.colAction.OptionsColumn.ReadOnly = true;
			this.colAction.Visible = true;
			this.colAction.VisibleIndex = 4;
			this.colAction.Width = 27;
			this.repoItemCeAction.Appearance.Options.UseBackColor = true;
			this.repoItemCeAction.Appearance.Options.UseBorderColor = true;
			this.repoItemCeAction.AutoWidth = true;
			this.repoItemCeAction.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Custom;
			this.repoItemCeAction.ImageOptions.ImageChecked = CustomControls.Properties.Resources.stop_24x24;
			this.repoItemCeAction.ImageOptions.ImageUnchecked = CustomControls.Properties.Resources.start_24x24;
			this.repoItemCeAction.Name = "repoItemCeAction";
			this.colIsConnected.Caption = "IsConnected";
			this.colIsConnected.ColumnEdit = this.repoItemCeIsConnected;
			this.colIsConnected.FieldName = "IsConnected";
			this.colIsConnected.MaxWidth = 27;
			this.colIsConnected.MinWidth = 27;
			this.colIsConnected.Name = "colIsConnected";
			this.colIsConnected.OptionsColumn.ReadOnly = true;
			this.colIsConnected.Visible = true;
			this.colIsConnected.VisibleIndex = 5;
			this.colIsConnected.Width = 27;
			this.repoItemCeIsConnected.AutoHeight = false;
			this.repoItemCeIsConnected.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.Custom;
			this.repoItemCeIsConnected.ImageOptions.ImageChecked = CustomControls.Properties.Resources.link_connected_16x16;
			this.repoItemCeIsConnected.ImageOptions.ImageUnchecked = CustomControls.Properties.Resources.link_disconnected_16x16;
			this.repoItemCeIsConnected.Name = "repoItemCeIsConnected";
			this.colCbIsConnected.Caption = "IsConnected";
			this.colCbIsConnected.FieldName = "IsConnected";
			this.colCbIsConnected.Name = "colCbIsConnected";
			this.coCblIsRunning.Caption = "IsRunning";
			this.coCblIsRunning.FieldName = "IsRunning";
			this.coCblIsRunning.Name = "coCblIsRunning";
			this.coCblIsRunning.OptionsColumn.ReadOnly = true;
			this.repoItemProgressBar.EndColor = System.Drawing.Color.Empty;
			this.repoItemProgressBar.Name = "repoItemProgressBar";
			this.repoItemProgressBar.ProgressPadding = new System.Windows.Forms.Padding(0, 10, 0, 10);
			this.repoItemProgressBar.ShowTitle = true;
			this.repoItemProgressBar.StartColor = System.Drawing.Color.Empty;
			this.popupMenu1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[4]
			{
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiReloadVms),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiStopAll),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiForceKill),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiSubCreate)
			});
			this.popupMenu1.Manager = this.barManager1;
			this.popupMenu1.Name = "popupMenu1";
			this.bbiReloadVms.Caption = "Reload";
			this.bbiReloadVms.Id = 0;
			this.bbiReloadVms.Name = "bbiReloadVms";
			this.bbiReloadVms.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(bbiReloadVms_ItemClick);
			this.bbiStopAll.Caption = "Stop All";
			this.bbiStopAll.Id = 3;
			this.bbiStopAll.Name = "bbiStopAll";
			this.bbiStopAll.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(bbiStopAll_ItemClick);
			this.bbiForceKill.Caption = "Force Kill";
			this.bbiForceKill.Id = 2;
			this.bbiForceKill.ItemAppearance.Normal.ForeColor = System.Drawing.Color.Red;
			this.bbiForceKill.ItemAppearance.Normal.Options.UseForeColor = true;
			this.bbiForceKill.Name = "bbiForceKill";
			this.bbiForceKill.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(bbiForceKill_ItemClick);
			this.barManager1.DockControls.Add(this.barDockControlTop);
			this.barManager1.DockControls.Add(this.barDockControlBottom);
			this.barManager1.DockControls.Add(this.barDockControlLeft);
			this.barManager1.DockControls.Add(this.barDockControlRight);
			this.barManager1.Form = this;
			this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[8] { this.bbiReloadVms, this.bbiForceKill, this.bbiStopAll, this.bbiSubCreate, this.bbiCreateVm71, this.bbiCreateVm76, this.bbiCreateVm51, this.bbiCreateVm44 });
			this.barManager1.MaxItemId = 15;
			this.barDockControlTop.CausesValidation = false;
			this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
			this.barDockControlTop.Manager = this.barManager1;
			this.barDockControlTop.Size = new System.Drawing.Size(361, 0);
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 250);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Size = new System.Drawing.Size(361, 0);
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 0);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 250);
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(361, 0);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Size = new System.Drawing.Size(0, 250);
			this.bbiSubCreate.Caption = "Create";
			this.bbiSubCreate.Id = 10;
			this.bbiSubCreate.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[4]
			{
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiCreateVm71),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiCreateVm76),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiCreateVm51),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiCreateVm44)
			});
			this.bbiSubCreate.Name = "bbiSubCreate";
			this.bbiCreateVm71.Caption = "Android 7.1";
			this.bbiCreateVm71.Id = 11;
			this.bbiCreateVm71.Name = "bbiCreateVm71";
			this.bbiCreateVm71.Tag = 71;
			this.bbiCreateVm71.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(bbiCreateVm71_ItemClick);
			this.bbiCreateVm76.Caption = "Android 7.1 x64";
			this.bbiCreateVm76.Id = 12;
			this.bbiCreateVm76.Name = "bbiCreateVm76";
			this.bbiCreateVm76.Tag = 76;
			this.bbiCreateVm76.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(bbiCreateVm76_ItemClick);
			this.bbiCreateVm51.Caption = "Android 5.1";
			this.bbiCreateVm51.Id = 13;
			this.bbiCreateVm51.Name = "bbiCreateVm51";
			this.bbiCreateVm51.Tag = 51;
			this.bbiCreateVm51.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(bbiCreateVm51_ItemClick);
			this.bbiCreateVm44.Caption = "Android 4.4";
			this.bbiCreateVm44.Id = 14;
			this.bbiCreateVm44.Name = "bbiCreateVm44";
			this.bbiCreateVm44.Tag = 44;
			this.bbiCreateVm44.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(bbiCreateVm44_ItemClick);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.gridControl1);
			base.Controls.Add(this.barDockControlLeft);
			base.Controls.Add(this.barDockControlRight);
			base.Controls.Add(this.barDockControlBottom);
			base.Controls.Add(this.barDockControlTop);
			base.Name = "AnyVMControl";
			base.Size = new System.Drawing.Size(361, 250);
			((System.ComponentModel.ISupportInitialize)this.gridControl1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.gridView1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemPrimary).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemCeIsChecked).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemProgressEmpty).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemCeAction).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemCeIsConnected).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemProgressBar).EndInit();
			((System.ComponentModel.ISupportInitialize)this.popupMenu1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.barManager1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private GridColumn colIsChecked;

		private RepositoryItemCheckEdit repoItemCeIsChecked;

		private GridColumn colVmName;

		private GridColumn colIsBusy;

		private GridColumn colIsConnected;

		private GridColumn colAction;

		private GridColumn coCblIsRunning;

		private RepositoryItemCheckEdit repoItemCeIsConnected;

		private GridColumn colCbIsConnected;

		private RepositoryItemCheckEdit repoItemCeAction;

		private GridColumn colIsPrimary;

		private RepositoryItemCheckEdit repoItemPrimary;

		private GridControl gridControl1;

		public GridView gridView1;

		private GridColumn colProgress;

		private RepositoryItemProgressBar repoItemProgressBar;

		private RepositoryItemProgressBar repoItemProgressEmpty;

		private PopupMenu popupMenu1;

		private BarButtonItem bbiReloadVms;

		public BarManager barManager1;

		private BarDockControl barDockControlTop;

		private BarDockControl barDockControlBottom;

		private BarDockControl barDockControlLeft;

		private BarDockControl barDockControlRight;

		private BarButtonItem bbiForceKill;

		private BarButtonItem bbiStopAll;

		private GridColumn colVmTitle;

		private BarSubItem bbiSubCreate;

		private BarButtonItem bbiCreateVm71;

		private BarButtonItem bbiCreateVm76;

		private BarButtonItem bbiCreateVm51;

		private BarButtonItem bbiCreateVm44;
	}
}
