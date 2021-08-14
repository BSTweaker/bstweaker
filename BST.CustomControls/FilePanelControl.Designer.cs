using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CustomControls.Helpers;
using CustomControls.Properties;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Engine;
using FileEx;
using FileManager;
using NLog;

namespace CustomControls
{
	partial class FilePanelControl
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomControls.FilePanelControl));
			this.colLength = new DevExpress.XtraGrid.Columns.GridColumn();
			this.gridControl1 = new DevExpress.XtraGrid.GridControl();
			this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.colFullName = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colName = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colOwner = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colGroup = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colAttribute = new DevExpress.XtraGrid.Columns.GridColumn();
			this.teRootDirectory = new DevExpress.XtraEditors.TextEdit();
			this.sbFMRefresh = new CustomControls.CustomSimpleButton();
			this.flpDrives = new System.Windows.Forms.FlowLayoutPanel();
			this.lueEngine = new DevExpress.XtraEditors.LookUpEdit();
			this.sbFavourites = new CustomControls.CustomSimpleButton();
			this.popupMenu1 = new DevExpress.XtraBars.PopupMenu(this.components);
			this.bbiCreateFolder = new DevExpress.XtraBars.BarButtonItem();
			this.bbiCreateFile = new DevExpress.XtraBars.BarButtonItem();
			this.bbiOpen = new DevExpress.XtraBars.BarButtonItem();
			this.bbiRename = new DevExpress.XtraBars.BarButtonItem();
			this.bbiDelete = new DevExpress.XtraBars.BarButtonItem();
			this.bbiChangeOwner = new DevExpress.XtraBars.BarButtonItem();
			this.bbiChangePermissions = new DevExpress.XtraBars.BarButtonItem();
			this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			this.lueFavouritesFolders = new DevExpress.XtraEditors.LookUpEdit();
			((System.ComponentModel.ISupportInitialize)this.gridControl1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.gridView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.teRootDirectory.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.lueEngine.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.popupMenu1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.barManager1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.lueFavouritesFolders.Properties).BeginInit();
			base.SuspendLayout();
			this.colLength.AppearanceHeader.Options.UseTextOptions = true;
			this.colLength.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
			this.colLength.Caption = "Size";
			this.colLength.DisplayFormat.FormatString = "N0";
			this.colLength.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
			this.colLength.FieldName = "Length";
			this.colLength.MinWidth = 17;
			this.colLength.Name = "colLength";
			this.colLength.Visible = true;
			this.colLength.VisibleIndex = 1;
			this.colLength.Width = 83;
			this.gridControl1.AllowDrop = true;
			this.gridControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.gridControl1.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.gridControl1.Location = new System.Drawing.Point(0, 44);
			this.gridControl1.MainView = this.gridView1;
			this.gridControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.gridControl1.Name = "gridControl1";
			this.gridControl1.Size = new System.Drawing.Size(508, 293);
			this.gridControl1.TabIndex = 4;
			this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[1] { this.gridView1 });
			this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
			this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
			this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[6] { this.colFullName, this.colName, this.colLength, this.colOwner, this.colGroup, this.colAttribute });
			this.gridView1.DetailHeight = 284;
			this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
			this.gridView1.GridControl = this.gridControl1;
			this.gridView1.Name = "gridView1";
			this.gridView1.OptionsBehavior.Editable = false;
			this.gridView1.OptionsCustomization.AllowFilter = false;
			this.gridView1.OptionsCustomization.AllowGroup = false;
			this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
			this.gridView1.OptionsSelection.MultiSelect = true;
			this.gridView1.OptionsView.ShowGroupPanel = false;
			this.gridView1.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.False;
			this.gridView1.OptionsView.ShowIndicator = false;
			this.gridView1.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.True;
			this.colFullName.Caption = "FullName";
			this.colFullName.FieldName = "FullName";
			this.colFullName.MinWidth = 43;
			this.colFullName.Name = "colFullName";
			this.colFullName.Width = 43;
			this.colName.Caption = "Name";
			this.colName.FieldName = "Name";
			this.colName.MinWidth = 17;
			this.colName.Name = "colName";
			this.colName.Visible = true;
			this.colName.VisibleIndex = 0;
			this.colName.Width = 221;
			this.colOwner.AppearanceHeader.Options.UseTextOptions = true;
			this.colOwner.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
			this.colOwner.Caption = "Owner";
			this.colOwner.FieldName = "Owner";
			this.colOwner.MinWidth = 17;
			this.colOwner.Name = "colOwner";
			this.colOwner.Visible = true;
			this.colOwner.VisibleIndex = 2;
			this.colOwner.Width = 58;
			this.colGroup.AppearanceHeader.Options.UseTextOptions = true;
			this.colGroup.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
			this.colGroup.Caption = "Group";
			this.colGroup.FieldName = "Group";
			this.colGroup.MinWidth = 17;
			this.colGroup.Name = "colGroup";
			this.colGroup.Visible = true;
			this.colGroup.VisibleIndex = 3;
			this.colGroup.Width = 58;
			this.colAttribute.AppearanceHeader.Options.UseTextOptions = true;
			this.colAttribute.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
			this.colAttribute.Caption = "Attribute";
			this.colAttribute.FieldName = "Attribute";
			this.colAttribute.MinWidth = 17;
			this.colAttribute.Name = "colAttribute";
			this.colAttribute.Visible = true;
			this.colAttribute.VisibleIndex = 4;
			this.colAttribute.Width = 90;
			this.teRootDirectory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.teRootDirectory.EditValue = "/";
			this.teRootDirectory.Enabled = false;
			this.teRootDirectory.Location = new System.Drawing.Point(0, 23);
			this.teRootDirectory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.teRootDirectory.Name = "teRootDirectory";
			this.teRootDirectory.Properties.AllowFocused = false;
			this.teRootDirectory.Properties.AutoHeight = false;
			this.teRootDirectory.Size = new System.Drawing.Size(406, 18);
			this.teRootDirectory.TabIndex = 2;
			this.sbFMRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.sbFMRefresh.ImageOptions.Image = CustomControls.Properties.Resources.restart_16x16;
			this.sbFMRefresh.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.sbFMRefresh.Location = new System.Drawing.Point(476, 23);
			this.sbFMRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMRefresh.Name = "sbFMRefresh";
			this.sbFMRefresh.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMRefresh.Size = new System.Drawing.Size(33, 18);
			this.sbFMRefresh.TabIndex = 3;
			this.sbFMRefresh.Click += new System.EventHandler(sbFMRefresh_Click);
			this.flpDrives.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.flpDrives.Location = new System.Drawing.Point(0, 1);
			this.flpDrives.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.flpDrives.Name = "flpDrives";
			this.flpDrives.Size = new System.Drawing.Size(383, 20);
			this.flpDrives.TabIndex = 0;
			this.lueEngine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.lueEngine.Location = new System.Drawing.Point(389, 2);
			this.lueEngine.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lueEngine.Name = "lueEngine";
			this.lueEngine.Properties.AllowFocused = false;
			this.lueEngine.Properties.AllowMouseWheel = false;
			this.lueEngine.Properties.AutoHeight = false;
			this.lueEngine.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.lueEngine.Size = new System.Drawing.Size(119, 18);
			this.lueEngine.TabIndex = 1;
			this.sbFavourites.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.sbFavourites.ImageOptions.Image = CustomControls.Properties.Resources.star_empty_16x16;
			this.sbFavourites.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.sbFavourites.Location = new System.Drawing.Point(437, 23);
			this.sbFavourites.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFavourites.Name = "sbFavourites";
			this.sbFavourites.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFavourites.Size = new System.Drawing.Size(33, 18);
			this.sbFavourites.TabIndex = 11;
			this.sbFavourites.Click += new System.EventHandler(sbFavourites_Click);
			this.popupMenu1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[7]
			{
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiCreateFolder),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiCreateFile),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiOpen),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiRename),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiDelete),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiChangeOwner),
				new DevExpress.XtraBars.LinkPersistInfo(this.bbiChangePermissions)
			});
			this.popupMenu1.Manager = this.barManager1;
			this.popupMenu1.Name = "popupMenu1";
			this.bbiCreateFolder.Caption = "Create Folder";
			this.bbiCreateFolder.Id = 0;
			this.bbiCreateFolder.Name = "bbiCreateFolder";
			this.bbiCreateFile.Caption = "Create File";
			this.bbiCreateFile.Id = 1;
			this.bbiCreateFile.Name = "bbiCreateFile";
			this.bbiOpen.Caption = "Open";
			this.bbiOpen.Id = 2;
			this.bbiOpen.Name = "bbiOpen";
			this.bbiRename.Caption = "Rename";
			this.bbiRename.Id = 3;
			this.bbiRename.Name = "bbiRename";
			this.bbiDelete.Caption = "Delete";
			this.bbiDelete.Id = 4;
			this.bbiDelete.Name = "bbiDelete";
			this.bbiChangeOwner.Caption = "Change owner";
			this.bbiChangeOwner.Id = 5;
			this.bbiChangeOwner.Name = "bbiChangeOwner";
			this.bbiChangePermissions.Caption = "Change permissions";
			this.bbiChangePermissions.Id = 6;
			this.bbiChangePermissions.Name = "bbiChangePermissions";
			this.barManager1.DockControls.Add(this.barDockControlTop);
			this.barManager1.DockControls.Add(this.barDockControlBottom);
			this.barManager1.DockControls.Add(this.barDockControlLeft);
			this.barManager1.DockControls.Add(this.barDockControlRight);
			this.barManager1.Form = this;
			this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[7] { this.bbiCreateFolder, this.bbiCreateFile, this.bbiOpen, this.bbiRename, this.bbiDelete, this.bbiChangeOwner, this.bbiChangePermissions });
			this.barManager1.MaxItemId = 7;
			this.barDockControlTop.CausesValidation = false;
			this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
			this.barDockControlTop.Manager = this.barManager1;
			this.barDockControlTop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.barDockControlTop.Size = new System.Drawing.Size(508, 0);
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 339);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.barDockControlBottom.Size = new System.Drawing.Size(508, 0);
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 0);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 339);
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(508, 0);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.barDockControlRight.Size = new System.Drawing.Size(0, 339);
			this.lueFavouritesFolders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.lueFavouritesFolders.EditValue = "";
			this.lueFavouritesFolders.Location = new System.Drawing.Point(409, 23);
			this.lueFavouritesFolders.Margin = new System.Windows.Forms.Padding(0);
			this.lueFavouritesFolders.MenuManager = this.barManager1;
			this.lueFavouritesFolders.Name = "lueFavouritesFolders";
			this.lueFavouritesFolders.Properties.AllowFocused = false;
			this.lueFavouritesFolders.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[2]
			{
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", ""),
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Path", "", 20, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)
			});
			this.lueFavouritesFolders.Properties.ContextImageOptions.Image = (System.Drawing.Image)resources.GetObject("lueFavouritesFolders.Properties.ContextImageOptions.Image");
			this.lueFavouritesFolders.Properties.DropDownRows = 10;
			this.lueFavouritesFolders.Properties.ShowHeader = false;
			this.lueFavouritesFolders.Size = new System.Drawing.Size(24, 20);
			this.lueFavouritesFolders.TabIndex = 16;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbFavourites);
			base.Controls.Add(this.flpDrives);
			base.Controls.Add(this.lueEngine);
			base.Controls.Add(this.sbFMRefresh);
			base.Controls.Add(this.gridControl1);
			base.Controls.Add(this.teRootDirectory);
			base.Controls.Add(this.lueFavouritesFolders);
			base.Controls.Add(this.barDockControlLeft);
			base.Controls.Add(this.barDockControlRight);
			base.Controls.Add(this.barDockControlBottom);
			base.Controls.Add(this.barDockControlTop);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "FilePanelControl";
			base.Size = new System.Drawing.Size(508, 339);
			((System.ComponentModel.ISupportInitialize)this.gridControl1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.gridView1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.teRootDirectory.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.lueEngine.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.popupMenu1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.barManager1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.lueFavouritesFolders.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private GridColumn colName;

		private GridColumn colLength;

		private TextEdit teRootDirectory;

		private CustomSimpleButton sbFMRefresh;

		private FlowLayoutPanel flpDrives;

		internal LookUpEdit lueEngine;

		public GridView gridView1;

		private GridColumn colFullName;

		private GridColumn colOwner;

		private GridColumn colGroup;

		private GridColumn colAttribute;

		public GridControl gridControl1;

		private CustomSimpleButton sbFavourites;

		internal PopupMenu popupMenu1;

		internal BarButtonItem bbiCreateFolder;

		public BarManager barManager1;

		private BarDockControl barDockControlTop;

		private BarDockControl barDockControlBottom;

		private BarDockControl barDockControlLeft;

		private BarDockControl barDockControlRight;

		internal BarButtonItem bbiCreateFile;

		internal BarButtonItem bbiOpen;

		internal BarButtonItem bbiRename;

		internal BarButtonItem bbiDelete;

		private LookUpEdit lueFavouritesFolders;

		internal BarButtonItem bbiChangeOwner;

		internal BarButtonItem bbiChangePermissions;
	}
}
