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
	partial class FMNameForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomControls.FMNameForm));
			this.teName = new DevExpress.XtraEditors.TextEdit();
			this.lcNameTitle = new DevExpress.XtraEditors.LabelControl();
			this.sbOk = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.teName.Properties).BeginInit();
			base.SuspendLayout();
			this.teName.Location = new System.Drawing.Point(99, 12);
			this.teName.Name = "teName";
			this.teName.Size = new System.Drawing.Size(185, 20);
			this.teName.TabIndex = 1;
			this.lcNameTitle.Location = new System.Drawing.Point(12, 15);
			this.lcNameTitle.Name = "lcNameTitle";
			this.lcNameTitle.Size = new System.Drawing.Size(31, 13);
			this.lcNameTitle.TabIndex = 0;
			this.lcNameTitle.Text = "Name:";
			this.sbOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.sbOk.Location = new System.Drawing.Point(209, 46);
			this.sbOk.Name = "sbOk";
			this.sbOk.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbOk.Size = new System.Drawing.Size(75, 23);
			this.sbOk.TabIndex = 2;
			this.sbOk.Text = "OK";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(306, 83);
			base.Controls.Add(this.lcNameTitle);
			base.Controls.Add(this.teName);
			base.Controls.Add(this.sbOk);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Name = "FMNameForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			((System.ComponentModel.ISupportInitialize)this.teName.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbOk;

		private TextEdit teName;

		private LabelControl lcNameTitle;
	}
}
