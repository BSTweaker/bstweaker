using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace CustomControls
{
	partial class FMCopyForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomControls.FMCopyForm));
			this.sbOk = new CustomControls.CustomSimpleButton();
			this.sbCancel = new CustomControls.CustomSimpleButton();
			this.ceOverwriteExist = new DevExpress.XtraEditors.CheckEdit();
			this.lcCopyToLabel = new DevExpress.XtraEditors.LabelControl();
			this.lcDirectoryName = new DevExpress.XtraEditors.LabelControl();
			((System.ComponentModel.ISupportInitialize)this.ceOverwriteExist.Properties).BeginInit();
			base.SuspendLayout();
			this.sbOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.sbOk.Location = new System.Drawing.Point(307, 83);
			this.sbOk.Name = "sbOk";
			this.sbOk.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbOk.Size = new System.Drawing.Size(64, 23);
			this.sbOk.TabIndex = 2;
			this.sbOk.Text = "OK";
			this.sbOk.Click += new System.EventHandler(sbOk_Click);
			this.sbCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.sbCancel.Location = new System.Drawing.Point(10, 83);
			this.sbCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbCancel.Name = "sbCancel";
			this.sbCancel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbCancel.Size = new System.Drawing.Size(64, 23);
			this.sbCancel.TabIndex = 3;
			this.sbCancel.Text = "Cancel";
			this.sbCancel.Click += new System.EventHandler(sbCancel_Click);
			this.ceOverwriteExist.EditValue = true;
			this.ceOverwriteExist.Location = new System.Drawing.Point(10, 50);
			this.ceOverwriteExist.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.ceOverwriteExist.Name = "ceOverwriteExist";
			this.ceOverwriteExist.Properties.Caption = "Overwrite existing files";
			this.ceOverwriteExist.Size = new System.Drawing.Size(361, 20);
			this.ceOverwriteExist.TabIndex = 4;
			this.lcCopyToLabel.Location = new System.Drawing.Point(10, 13);
			this.lcCopyToLabel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcCopyToLabel.Name = "lcCopyToLabel";
			this.lcCopyToLabel.Size = new System.Drawing.Size(42, 13);
			this.lcCopyToLabel.TabIndex = 6;
			this.lcCopyToLabel.Text = "Copy to:";
			this.lcDirectoryName.Appearance.Options.UseTextOptions = true;
			this.lcDirectoryName.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.lcDirectoryName.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
			this.lcDirectoryName.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.lcDirectoryName.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.lcDirectoryName.Location = new System.Drawing.Point(93, 13);
			this.lcDirectoryName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcDirectoryName.Name = "lcDirectoryName";
			this.lcDirectoryName.Size = new System.Drawing.Size(279, 32);
			this.lcDirectoryName.TabIndex = 7;
			this.lcDirectoryName.Text = "path";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(381, 115);
			base.Controls.Add(this.lcDirectoryName);
			base.Controls.Add(this.lcCopyToLabel);
			base.Controls.Add(this.ceOverwriteExist);
			base.Controls.Add(this.sbCancel);
			base.Controls.Add(this.sbOk);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Name = "FMCopyForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			((System.ComponentModel.ISupportInitialize)this.ceOverwriteExist.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbOk;

		private CustomSimpleButton sbCancel;

		private CheckEdit ceOverwriteExist;

		private LabelControl lcCopyToLabel;

		private LabelControl lcDirectoryName;
	}
}
