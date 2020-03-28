using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Engine;
using FileManager;
using NLog;

namespace CustomControls
{
	partial class FileManagerControl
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
			this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
			this.filePanelControl1 = new CustomControls.FilePanelControl();
			this.filePanelControl2 = new CustomControls.FilePanelControl();
			this.layCtrlBottomButton = new DevExpress.XtraLayout.LayoutControl();
			this.sbFMCreateFile = new CustomControls.CustomSimpleButton();
			this.sbFMCreateFolder = new CustomControls.CustomSimpleButton();
			this.sbFMRename = new CustomControls.CustomSimpleButton();
			this.sbFMOpen = new CustomControls.CustomSimpleButton();
			this.sbFMCopy = new CustomControls.CustomSimpleButton();
			this.sbFMDelete = new CustomControls.CustomSimpleButton();
			this.sbFMMove = new CustomControls.CustomSimpleButton();
			this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
			this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcItemFile = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcItemFolder = new DevExpress.XtraLayout.LayoutControlItem();
			((System.ComponentModel.ISupportInitialize)this.splitContainerControl1).BeginInit();
			this.splitContainerControl1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.layCtrlBottomButton).BeginInit();
			this.layCtrlBottomButton.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.Root).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem5).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.lcItemFile).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.lcItemFolder).BeginInit();
			base.SuspendLayout();
			this.splitContainerControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.splitContainerControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.splitContainerControl1.Appearance.Options.UseBackColor = true;
			this.splitContainerControl1.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None;
			this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
			this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.splitContainerControl1.Name = "splitContainerControl1";
			this.splitContainerControl1.Panel1.Controls.Add(this.filePanelControl1);
			this.splitContainerControl1.Panel1.Text = "Panel1";
			this.splitContainerControl1.Panel2.Controls.Add(this.filePanelControl2);
			this.splitContainerControl1.Panel2.Text = "Panel2";
			this.splitContainerControl1.Size = new System.Drawing.Size(835, 530);
			this.splitContainerControl1.SplitterPosition = 427;
			this.splitContainerControl1.TabIndex = 0;
			this.filePanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.filePanelControl1.Location = new System.Drawing.Point(0, 0);
			this.filePanelControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.filePanelControl1.Name = "filePanelControl1";
			this.filePanelControl1.Size = new System.Drawing.Size(427, 530);
			this.filePanelControl1.TabIndex = 0;
			this.filePanelControl2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.filePanelControl2.Location = new System.Drawing.Point(0, 0);
			this.filePanelControl2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.filePanelControl2.Name = "filePanelControl2";
			this.filePanelControl2.Size = new System.Drawing.Size(398, 530);
			this.filePanelControl2.TabIndex = 0;
			this.layCtrlBottomButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.layCtrlBottomButton.AutoScroll = false;
			this.layCtrlBottomButton.Controls.Add(this.sbFMCreateFile);
			this.layCtrlBottomButton.Controls.Add(this.sbFMCreateFolder);
			this.layCtrlBottomButton.Controls.Add(this.sbFMRename);
			this.layCtrlBottomButton.Controls.Add(this.sbFMOpen);
			this.layCtrlBottomButton.Controls.Add(this.sbFMCopy);
			this.layCtrlBottomButton.Controls.Add(this.sbFMDelete);
			this.layCtrlBottomButton.Controls.Add(this.sbFMMove);
			this.layCtrlBottomButton.Location = new System.Drawing.Point(0, 532);
			this.layCtrlBottomButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.layCtrlBottomButton.Name = "layCtrlBottomButton";
			this.layCtrlBottomButton.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(661, 116, 650, 400);
			this.layCtrlBottomButton.Root = this.Root;
			this.layCtrlBottomButton.Size = new System.Drawing.Size(835, 26);
			this.layCtrlBottomButton.TabIndex = 11;
			this.layCtrlBottomButton.Text = "layoutControl1";
			this.sbFMCreateFile.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFMCreateFile.Location = new System.Drawing.Point(560, 27);
			this.sbFMCreateFile.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMCreateFile.Name = "sbFMCreateFile";
			this.sbFMCreateFile.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMCreateFile.Size = new System.Drawing.Size(134, 22);
			this.sbFMCreateFile.StyleController = this.layCtrlBottomButton;
			this.sbFMCreateFile.TabIndex = 11;
			this.sbFMCreateFile.Text = "F7 File";
			this.sbFMCreateFile.Click += new System.EventHandler(sbFMCreateFile_Click);
			this.sbFMCreateFolder.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFMCreateFolder.Location = new System.Drawing.Point(560, 2);
			this.sbFMCreateFolder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMCreateFolder.Name = "sbFMCreateFolder";
			this.sbFMCreateFolder.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMCreateFolder.Size = new System.Drawing.Size(134, 22);
			this.sbFMCreateFolder.StyleController = this.layCtrlBottomButton;
			this.sbFMCreateFolder.TabIndex = 10;
			this.sbFMCreateFolder.Text = "F7 Folder";
			this.sbFMCreateFolder.Click += new System.EventHandler(sbFMCreateFolder_Click);
			this.sbFMRename.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFMRename.Location = new System.Drawing.Point(2, 2);
			this.sbFMRename.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMRename.Name = "sbFMRename";
			this.sbFMRename.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMRename.Size = new System.Drawing.Size(135, 22);
			this.sbFMRename.StyleController = this.layCtrlBottomButton;
			this.sbFMRename.TabIndex = 5;
			this.sbFMRename.Text = "F2 Rename";
			this.sbFMRename.Click += new System.EventHandler(sbFMRename_Click);
			this.sbFMOpen.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFMOpen.Location = new System.Drawing.Point(141, 2);
			this.sbFMOpen.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMOpen.Name = "sbFMOpen";
			this.sbFMOpen.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMOpen.Size = new System.Drawing.Size(135, 22);
			this.sbFMOpen.StyleController = this.layCtrlBottomButton;
			this.sbFMOpen.TabIndex = 6;
			this.sbFMOpen.Text = "F3 Open";
			this.sbFMOpen.Click += new System.EventHandler(sbFMOpen_Click);
			this.sbFMCopy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFMCopy.Location = new System.Drawing.Point(280, 2);
			this.sbFMCopy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMCopy.Name = "sbFMCopy";
			this.sbFMCopy.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMCopy.Size = new System.Drawing.Size(135, 22);
			this.sbFMCopy.StyleController = this.layCtrlBottomButton;
			this.sbFMCopy.TabIndex = 7;
			this.sbFMCopy.Text = "F5 Copy";
			this.sbFMCopy.Click += new System.EventHandler(sbFMCopy_Click);
			this.sbFMDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFMDelete.Location = new System.Drawing.Point(698, 2);
			this.sbFMDelete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMDelete.Name = "sbFMDelete";
			this.sbFMDelete.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMDelete.Size = new System.Drawing.Size(135, 22);
			this.sbFMDelete.StyleController = this.layCtrlBottomButton;
			this.sbFMDelete.TabIndex = 9;
			this.sbFMDelete.Text = "F8 Delete";
			this.sbFMDelete.Click += new System.EventHandler(sbFMDelete_Click);
			this.sbFMMove.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbFMMove.Enabled = false;
			this.sbFMMove.Location = new System.Drawing.Point(419, 2);
			this.sbFMMove.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbFMMove.Name = "sbFMMove";
			this.sbFMMove.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbFMMove.Size = new System.Drawing.Size(137, 22);
			this.sbFMMove.StyleController = this.layCtrlBottomButton;
			this.sbFMMove.TabIndex = 8;
			this.sbFMMove.Text = "F6 Move";
			this.sbFMMove.Click += new System.EventHandler(sbFMMove_Click);
			this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
			this.Root.GroupBordersVisible = false;
			this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[7] { this.layoutControlItem3, this.layoutControlItem5, this.layoutControlItem4, this.layoutControlItem2, this.layoutControlItem1, this.lcItemFile, this.lcItemFolder });
			this.Root.Name = "Root";
			this.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
			this.Root.Size = new System.Drawing.Size(835, 51);
			this.Root.TextVisible = false;
			this.layoutControlItem3.Control = this.sbFMCopy;
			this.layoutControlItem3.Location = new System.Drawing.Point(278, 0);
			this.layoutControlItem3.Name = "layoutControlItem3";
			this.layoutControlItem3.Size = new System.Drawing.Size(139, 51);
			this.layoutControlItem3.Text = "lcItemCopy";
			this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem3.TextVisible = false;
			this.layoutControlItem5.Control = this.sbFMRename;
			this.layoutControlItem5.Location = new System.Drawing.Point(0, 0);
			this.layoutControlItem5.Name = "layoutControlItem5";
			this.layoutControlItem5.Size = new System.Drawing.Size(139, 51);
			this.layoutControlItem5.Text = "lcItemRename";
			this.layoutControlItem5.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem5.TextVisible = false;
			this.layoutControlItem4.Control = this.sbFMOpen;
			this.layoutControlItem4.Location = new System.Drawing.Point(139, 0);
			this.layoutControlItem4.Name = "layoutControlItem4";
			this.layoutControlItem4.Size = new System.Drawing.Size(139, 51);
			this.layoutControlItem4.Text = "lcItemOpen";
			this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem4.TextVisible = false;
			this.layoutControlItem2.Control = this.sbFMDelete;
			this.layoutControlItem2.Location = new System.Drawing.Point(696, 0);
			this.layoutControlItem2.Name = "layoutControlItem2";
			this.layoutControlItem2.Size = new System.Drawing.Size(139, 51);
			this.layoutControlItem2.Text = "lcItemDelete";
			this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem2.TextVisible = false;
			this.layoutControlItem1.Control = this.sbFMMove;
			this.layoutControlItem1.Location = new System.Drawing.Point(417, 0);
			this.layoutControlItem1.Name = "layoutControlItem1";
			this.layoutControlItem1.Size = new System.Drawing.Size(141, 51);
			this.layoutControlItem1.Text = "lcItemMove";
			this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem1.TextVisible = false;
			this.lcItemFile.Control = this.sbFMCreateFile;
			this.lcItemFile.Location = new System.Drawing.Point(558, 26);
			this.lcItemFile.Name = "lcItemFile";
			this.lcItemFile.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 1, 2);
			this.lcItemFile.Size = new System.Drawing.Size(138, 25);
			this.lcItemFile.TextSize = new System.Drawing.Size(0, 0);
			this.lcItemFile.TextVisible = false;
			this.lcItemFolder.Control = this.sbFMCreateFolder;
			this.lcItemFolder.Location = new System.Drawing.Point(558, 0);
			this.lcItemFolder.Name = "lcItemFolder";
			this.lcItemFolder.Size = new System.Drawing.Size(138, 26);
			this.lcItemFolder.TextSize = new System.Drawing.Size(0, 0);
			this.lcItemFolder.TextVisible = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.layCtrlBottomButton);
			base.Controls.Add(this.splitContainerControl1);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "FileManagerControl";
			base.Size = new System.Drawing.Size(835, 560);
			((System.ComponentModel.ISupportInitialize)this.splitContainerControl1).EndInit();
			this.splitContainerControl1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.layCtrlBottomButton).EndInit();
			this.layCtrlBottomButton.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.Root).EndInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem5).EndInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.layoutControlItem1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.lcItemFile).EndInit();
			((System.ComponentModel.ISupportInitialize)this.lcItemFolder).EndInit();
			base.ResumeLayout(false);
		}

		private SplitContainerControl splitContainerControl1;

		private LayoutControl layCtrlBottomButton;

		private CustomSimpleButton sbFMCreateFile;

		internal CustomSimpleButton sbFMCreateFolder;

		private CustomSimpleButton sbFMRename;

		private CustomSimpleButton sbFMOpen;

		private CustomSimpleButton sbFMCopy;

		private CustomSimpleButton sbFMDelete;

		private CustomSimpleButton sbFMMove;

		private LayoutControlGroup Root;

		private LayoutControlItem layoutControlItem3;

		private LayoutControlItem layoutControlItem5;

		private LayoutControlItem layoutControlItem4;

		private LayoutControlItem layoutControlItem2;

		private LayoutControlItem layoutControlItem1;

		public LayoutControlItem lcItemFile;

		public LayoutControlItem lcItemFolder;

		private FilePanelControl filePanelControl1;

		private FilePanelControl filePanelControl2;
	}
}
