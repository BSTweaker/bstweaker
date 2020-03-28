using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using NLog;

namespace CustomControls
{
	partial class FMPermissionsForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomControls.FMPermissionsForm));
			this.teName = new DevExpress.XtraEditors.TextEdit();
			this.lcNameTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcOwnerTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcGroupTitle = new DevExpress.XtraEditors.LabelControl();
			this.ceIncludeSubfolders = new DevExpress.XtraEditors.CheckEdit();
			this.ceDontSetExecute = new DevExpress.XtraEditors.CheckEdit();
			this.lcOthersTitle = new DevExpress.XtraEditors.LabelControl();
			this.cePermOwR = new DevExpress.XtraEditors.CheckEdit();
			this.cePermOwW = new DevExpress.XtraEditors.CheckEdit();
			this.cePermOwE = new DevExpress.XtraEditors.CheckEdit();
			this.cePermUID = new DevExpress.XtraEditors.CheckEdit();
			this.cePermGID = new DevExpress.XtraEditors.CheckEdit();
			this.cePermSticky = new DevExpress.XtraEditors.CheckEdit();
			this.cePermGrE = new DevExpress.XtraEditors.CheckEdit();
			this.cePermGrW = new DevExpress.XtraEditors.CheckEdit();
			this.cePermGrR = new DevExpress.XtraEditors.CheckEdit();
			this.cePermOtE = new DevExpress.XtraEditors.CheckEdit();
			this.cePermOtW = new DevExpress.XtraEditors.CheckEdit();
			this.cePermOtR = new DevExpress.XtraEditors.CheckEdit();
			this.teModeOctal = new DevExpress.XtraEditors.TextEdit();
			this.teModeOctalFile = new DevExpress.XtraEditors.TextEdit();
			this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
			this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
			this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
			this.sbCancel = new CustomControls.CustomSimpleButton();
			this.sbOk = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.teName.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.ceIncludeSubfolders.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.ceDontSetExecute.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOwR.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOwW.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOwE.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermUID.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGID.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermSticky.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGrE.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGrW.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGrR.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOtE.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOtW.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOtR.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.teModeOctal.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.teModeOctalFile.Properties).BeginInit();
			base.SuspendLayout();
			this.teName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.teName.Enabled = false;
			this.teName.Location = new System.Drawing.Point(113, 15);
			this.teName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.teName.Name = "teName";
			this.teName.Size = new System.Drawing.Size(334, 22);
			this.teName.TabIndex = 1;
			this.lcNameTitle.Location = new System.Drawing.Point(14, 18);
			this.lcNameTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcNameTitle.Name = "lcNameTitle";
			this.lcNameTitle.Size = new System.Drawing.Size(38, 16);
			this.lcNameTitle.TabIndex = 0;
			this.lcNameTitle.Text = "Name:";
			this.lcOwnerTitle.Location = new System.Drawing.Point(14, 87);
			this.lcOwnerTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcOwnerTitle.Name = "lcOwnerTitle";
			this.lcOwnerTitle.Size = new System.Drawing.Size(38, 16);
			this.lcOwnerTitle.TabIndex = 5;
			this.lcOwnerTitle.Text = "Owner";
			this.lcGroupTitle.Location = new System.Drawing.Point(13, 128);
			this.lcGroupTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcGroupTitle.Name = "lcGroupTitle";
			this.lcGroupTitle.Size = new System.Drawing.Size(34, 16);
			this.lcGroupTitle.TabIndex = 5;
			this.lcGroupTitle.Text = "Group";
			this.ceIncludeSubfolders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.ceIncludeSubfolders.Location = new System.Drawing.Point(14, 210);
			this.ceIncludeSubfolders.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.ceIncludeSubfolders.Name = "ceIncludeSubfolders";
			this.ceIncludeSubfolders.Properties.Caption = "Include all subfolders and files";
			this.ceIncludeSubfolders.Size = new System.Drawing.Size(352, 20);
			this.ceIncludeSubfolders.TabIndex = 8;
			this.ceDontSetExecute.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.ceDontSetExecute.Location = new System.Drawing.Point(13, 242);
			this.ceDontSetExecute.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.ceDontSetExecute.Name = "ceDontSetExecute";
			this.ceDontSetExecute.Properties.Caption = "Don't set execute (X) on child files";
			this.ceDontSetExecute.Size = new System.Drawing.Size(353, 20);
			this.ceDontSetExecute.TabIndex = 9;
			this.lcOthersTitle.Location = new System.Drawing.Point(13, 166);
			this.lcOthersTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcOthersTitle.Name = "lcOthersTitle";
			this.lcOthersTitle.Size = new System.Drawing.Size(38, 16);
			this.lcOthersTitle.TabIndex = 10;
			this.lcOthersTitle.Text = "Others";
			this.cePermOwR.Location = new System.Drawing.Point(159, 85);
			this.cePermOwR.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermOwR.Name = "cePermOwR";
			this.cePermOwR.Properties.AutoWidth = true;
			this.cePermOwR.Properties.Caption = "";
			this.cePermOwR.Size = new System.Drawing.Size(20, 20);
			this.cePermOwR.TabIndex = 11;
			this.cePermOwR.Tag = "3";
			this.cePermOwW.Location = new System.Drawing.Point(199, 85);
			this.cePermOwW.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermOwW.Name = "cePermOwW";
			this.cePermOwW.Properties.AutoWidth = true;
			this.cePermOwW.Properties.Caption = "";
			this.cePermOwW.Size = new System.Drawing.Size(20, 20);
			this.cePermOwW.TabIndex = 12;
			this.cePermOwW.Tag = "4";
			this.cePermOwE.Location = new System.Drawing.Point(238, 85);
			this.cePermOwE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermOwE.Name = "cePermOwE";
			this.cePermOwE.Properties.AutoWidth = true;
			this.cePermOwE.Properties.Caption = "";
			this.cePermOwE.Size = new System.Drawing.Size(20, 20);
			this.cePermOwE.TabIndex = 13;
			this.cePermOwE.Tag = "5";
			this.cePermUID.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cePermUID.Location = new System.Drawing.Point(335, 85);
			this.cePermUID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermUID.Name = "cePermUID";
			this.cePermUID.Properties.Caption = "Set UID";
			this.cePermUID.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.cePermUID.Size = new System.Drawing.Size(112, 20);
			this.cePermUID.TabIndex = 14;
			this.cePermUID.Tag = "0";
			this.cePermGID.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cePermGID.Location = new System.Drawing.Point(335, 126);
			this.cePermGID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermGID.Name = "cePermGID";
			this.cePermGID.Properties.Caption = "Set GID";
			this.cePermGID.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.cePermGID.Size = new System.Drawing.Size(112, 20);
			this.cePermGID.TabIndex = 15;
			this.cePermGID.Tag = "1";
			this.cePermSticky.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.cePermSticky.Location = new System.Drawing.Point(335, 164);
			this.cePermSticky.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermSticky.Name = "cePermSticky";
			this.cePermSticky.Properties.Caption = "Sticky bit";
			this.cePermSticky.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.cePermSticky.Size = new System.Drawing.Size(112, 20);
			this.cePermSticky.TabIndex = 16;
			this.cePermSticky.Tag = "2";
			this.cePermGrE.Location = new System.Drawing.Point(238, 124);
			this.cePermGrE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermGrE.Name = "cePermGrE";
			this.cePermGrE.Properties.AutoWidth = true;
			this.cePermGrE.Properties.Caption = "";
			this.cePermGrE.Size = new System.Drawing.Size(20, 20);
			this.cePermGrE.TabIndex = 19;
			this.cePermGrE.Tag = "8";
			this.cePermGrW.Location = new System.Drawing.Point(199, 124);
			this.cePermGrW.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermGrW.Name = "cePermGrW";
			this.cePermGrW.Properties.AutoWidth = true;
			this.cePermGrW.Properties.Caption = "";
			this.cePermGrW.Size = new System.Drawing.Size(20, 20);
			this.cePermGrW.TabIndex = 18;
			this.cePermGrW.Tag = "7";
			this.cePermGrR.Location = new System.Drawing.Point(159, 124);
			this.cePermGrR.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermGrR.Name = "cePermGrR";
			this.cePermGrR.Properties.AutoWidth = true;
			this.cePermGrR.Properties.Caption = "";
			this.cePermGrR.Size = new System.Drawing.Size(20, 20);
			this.cePermGrR.TabIndex = 17;
			this.cePermGrR.Tag = "6";
			this.cePermOtE.Location = new System.Drawing.Point(238, 162);
			this.cePermOtE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermOtE.Name = "cePermOtE";
			this.cePermOtE.Properties.AutoWidth = true;
			this.cePermOtE.Properties.Caption = "";
			this.cePermOtE.Size = new System.Drawing.Size(20, 20);
			this.cePermOtE.TabIndex = 22;
			this.cePermOtE.Tag = "11";
			this.cePermOtW.Location = new System.Drawing.Point(199, 162);
			this.cePermOtW.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermOtW.Name = "cePermOtW";
			this.cePermOtW.Properties.AutoWidth = true;
			this.cePermOtW.Properties.Caption = "";
			this.cePermOtW.Size = new System.Drawing.Size(20, 20);
			this.cePermOtW.TabIndex = 21;
			this.cePermOtW.Tag = "10";
			this.cePermOtR.Location = new System.Drawing.Point(159, 162);
			this.cePermOtR.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.cePermOtR.Name = "cePermOtR";
			this.cePermOtR.Properties.AutoWidth = true;
			this.cePermOtR.Properties.Caption = "";
			this.cePermOtR.Size = new System.Drawing.Size(20, 20);
			this.cePermOtR.TabIndex = 20;
			this.cePermOtR.Tag = "9";
			this.teModeOctal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.teModeOctal.Enabled = false;
			this.teModeOctal.Location = new System.Drawing.Point(372, 209);
			this.teModeOctal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.teModeOctal.Name = "teModeOctal";
			this.teModeOctal.Size = new System.Drawing.Size(73, 22);
			this.teModeOctal.TabIndex = 23;
			this.teModeOctalFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.teModeOctalFile.Enabled = false;
			this.teModeOctalFile.Location = new System.Drawing.Point(372, 239);
			this.teModeOctalFile.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.teModeOctalFile.Name = "teModeOctalFile";
			this.teModeOctalFile.Size = new System.Drawing.Size(73, 22);
			this.teModeOctalFile.TabIndex = 24;
			this.labelControl1.Location = new System.Drawing.Point(164, 53);
			this.labelControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.labelControl1.Name = "labelControl1";
			this.labelControl1.Size = new System.Drawing.Size(9, 16);
			this.labelControl1.TabIndex = 25;
			this.labelControl1.Text = "R";
			this.labelControl2.Location = new System.Drawing.Point(203, 53);
			this.labelControl2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.labelControl2.Name = "labelControl2";
			this.labelControl2.Size = new System.Drawing.Size(12, 16);
			this.labelControl2.TabIndex = 26;
			this.labelControl2.Text = "W";
			this.labelControl3.Location = new System.Drawing.Point(244, 53);
			this.labelControl3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.labelControl3.Name = "labelControl3";
			this.labelControl3.Size = new System.Drawing.Size(8, 16);
			this.labelControl3.TabIndex = 27;
			this.labelControl3.Text = "X";
			this.sbCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.sbCancel.Location = new System.Drawing.Point(13, 274);
			this.sbCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbCancel.Name = "sbCancel";
			this.sbCancel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbCancel.Size = new System.Drawing.Size(75, 28);
			this.sbCancel.TabIndex = 4;
			this.sbCancel.Text = "Cancel";
			this.sbOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.sbOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.sbOk.Location = new System.Drawing.Point(372, 274);
			this.sbOk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.sbOk.Name = "sbOk";
			this.sbOk.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbOk.Size = new System.Drawing.Size(75, 28);
			this.sbOk.TabIndex = 2;
			this.sbOk.Text = "OK";
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(457, 309);
			base.Controls.Add(this.labelControl3);
			base.Controls.Add(this.labelControl2);
			base.Controls.Add(this.labelControl1);
			base.Controls.Add(this.teModeOctalFile);
			base.Controls.Add(this.teModeOctal);
			base.Controls.Add(this.cePermOtE);
			base.Controls.Add(this.cePermOtW);
			base.Controls.Add(this.cePermOtR);
			base.Controls.Add(this.cePermGrE);
			base.Controls.Add(this.cePermGrW);
			base.Controls.Add(this.cePermGrR);
			base.Controls.Add(this.cePermSticky);
			base.Controls.Add(this.cePermGID);
			base.Controls.Add(this.cePermUID);
			base.Controls.Add(this.cePermOwE);
			base.Controls.Add(this.cePermOwW);
			base.Controls.Add(this.cePermOwR);
			base.Controls.Add(this.lcOthersTitle);
			base.Controls.Add(this.ceDontSetExecute);
			base.Controls.Add(this.ceIncludeSubfolders);
			base.Controls.Add(this.lcGroupTitle);
			base.Controls.Add(this.lcOwnerTitle);
			base.Controls.Add(this.sbCancel);
			base.Controls.Add(this.lcNameTitle);
			base.Controls.Add(this.teName);
			base.Controls.Add(this.sbOk);
			this.Font = new System.Drawing.Font("Tahoma", 9.75f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "FMPermissionsForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			((System.ComponentModel.ISupportInitialize)this.teName.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.ceIncludeSubfolders.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.ceDontSetExecute.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOwR.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOwW.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOwE.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermUID.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGID.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermSticky.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGrE.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGrW.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermGrR.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOtE.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOtW.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.cePermOtR.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.teModeOctal.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.teModeOctalFile.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbOk;

		private TextEdit teName;

		private LabelControl lcNameTitle;

		private CustomSimpleButton sbCancel;

		private LabelControl lcOwnerTitle;

		private LabelControl lcGroupTitle;

		private CheckEdit ceIncludeSubfolders;

		private CheckEdit ceDontSetExecute;

		private LabelControl lcOthersTitle;

		private CheckEdit cePermOwR;

		private CheckEdit cePermOwW;

		private CheckEdit cePermOwE;

		private CheckEdit cePermUID;

		private CheckEdit cePermGID;

		private CheckEdit cePermSticky;

		private CheckEdit cePermGrE;

		private CheckEdit cePermGrW;

		private CheckEdit cePermGrR;

		private CheckEdit cePermOtE;

		private CheckEdit cePermOtW;

		private CheckEdit cePermOtR;

		private TextEdit teModeOctal;

		private TextEdit teModeOctalFile;

		private LabelControl labelControl1;

		private LabelControl labelControl2;

		private LabelControl labelControl3;
	}
}
