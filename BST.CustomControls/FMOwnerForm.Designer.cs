using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;

namespace CustomControls
{
	partial class FMOwnerForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomControls.FMOwnerForm));
			this.teName = new DevExpress.XtraEditors.TextEdit();
			this.lcNameTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcOwnerTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcGroupTitle = new DevExpress.XtraEditors.LabelControl();
			this.lookUpEdit1 = new DevExpress.XtraEditors.LookUpEdit();
			this.lookUpEdit2 = new DevExpress.XtraEditors.LookUpEdit();
			this.ceIncludeSubfolders = new DevExpress.XtraEditors.CheckEdit();
			this.sbCancel = new CustomControls.CustomSimpleButton();
			this.sbOk = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.teName.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.lookUpEdit1.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.lookUpEdit2.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.ceIncludeSubfolders.Properties).BeginInit();
			base.SuspendLayout();
			this.teName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.teName.Enabled = false;
			this.teName.Location = new System.Drawing.Point(115, 15);
			this.teName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.teName.Name = "teName";
			this.teName.Size = new System.Drawing.Size(216, 22);
			this.teName.TabIndex = 1;
			this.lcNameTitle.Location = new System.Drawing.Point(14, 18);
			this.lcNameTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcNameTitle.Name = "lcNameTitle";
			this.lcNameTitle.Size = new System.Drawing.Size(38, 16);
			this.lcNameTitle.TabIndex = 0;
			this.lcNameTitle.Text = "Name:";
			this.lcOwnerTitle.Location = new System.Drawing.Point(14, 55);
			this.lcOwnerTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcOwnerTitle.Name = "lcOwnerTitle";
			this.lcOwnerTitle.Size = new System.Drawing.Size(38, 16);
			this.lcOwnerTitle.TabIndex = 5;
			this.lcOwnerTitle.Text = "Owner";
			this.lcGroupTitle.Location = new System.Drawing.Point(13, 97);
			this.lcGroupTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcGroupTitle.Name = "lcGroupTitle";
			this.lcGroupTitle.Size = new System.Drawing.Size(34, 16);
			this.lcGroupTitle.TabIndex = 5;
			this.lcGroupTitle.Text = "Group";
			this.lookUpEdit1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lookUpEdit1.Location = new System.Drawing.Point(115, 52);
			this.lookUpEdit1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lookUpEdit1.Name = "lookUpEdit1";
			this.lookUpEdit1.Properties.AllowFocused = false;
			this.lookUpEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.lookUpEdit1.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[2]
			{
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Uid", "Uid"),
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "Name", 20, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)
			});
			this.lookUpEdit1.Properties.ShowHeader = false;
			this.lookUpEdit1.Size = new System.Drawing.Size(216, 22);
			this.lookUpEdit1.TabIndex = 6;
			this.lookUpEdit2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lookUpEdit2.Location = new System.Drawing.Point(115, 94);
			this.lookUpEdit2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lookUpEdit2.Name = "lookUpEdit2";
			this.lookUpEdit2.Properties.AllowFocused = false;
			this.lookUpEdit2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.lookUpEdit2.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[2]
			{
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Uid", "Group"),
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "Name", 20, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)
			});
			this.lookUpEdit2.Properties.ShowHeader = false;
			this.lookUpEdit2.Size = new System.Drawing.Size(216, 22);
			this.lookUpEdit2.TabIndex = 7;
			this.ceIncludeSubfolders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.ceIncludeSubfolders.Location = new System.Drawing.Point(13, 133);
			this.ceIncludeSubfolders.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.ceIncludeSubfolders.Name = "ceIncludeSubfolders";
			this.ceIncludeSubfolders.Properties.Caption = "Include all subfolders and files";
			this.ceIncludeSubfolders.Size = new System.Drawing.Size(316, 20);
			this.ceIncludeSubfolders.TabIndex = 8;
			this.sbCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.sbCancel.Location = new System.Drawing.Point(13, 170);
			this.sbCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbCancel.Name = "sbCancel";
			this.sbCancel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbCancel.Size = new System.Drawing.Size(75, 28);
			this.sbCancel.TabIndex = 4;
			this.sbCancel.Text = "Cancel";
			this.sbOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.sbOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.sbOk.Location = new System.Drawing.Point(257, 170);
			this.sbOk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.sbOk.Name = "sbOk";
			this.sbOk.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbOk.Size = new System.Drawing.Size(75, 28);
			this.sbOk.TabIndex = 2;
			this.sbOk.Text = "OK";
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(339, 205);
			base.Controls.Add(this.ceIncludeSubfolders);
			base.Controls.Add(this.lookUpEdit2);
			base.Controls.Add(this.lookUpEdit1);
			base.Controls.Add(this.lcGroupTitle);
			base.Controls.Add(this.lcOwnerTitle);
			base.Controls.Add(this.sbCancel);
			base.Controls.Add(this.lcNameTitle);
			base.Controls.Add(this.teName);
			base.Controls.Add(this.sbOk);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "FMOwnerForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			((System.ComponentModel.ISupportInitialize)this.teName.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.lookUpEdit1.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.lookUpEdit2.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.ceIncludeSubfolders.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbOk;

		private TextEdit teName;

		private LabelControl lcNameTitle;

		private CustomSimpleButton sbCancel;

		private LabelControl lcOwnerTitle;

		private LabelControl lcGroupTitle;

		private LookUpEdit lookUpEdit1;

		private LookUpEdit lookUpEdit2;

		private CheckEdit ceIncludeSubfolders;
	}
}
