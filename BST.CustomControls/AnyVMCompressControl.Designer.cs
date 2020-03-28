using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;

namespace CustomControls
{
	partial class AnyVMCompressControl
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
			this.sbCompress = new CustomControls.CustomSimpleButton();
			this.sbZeroFill = new CustomControls.CustomSimpleButton();
			this.lcCompressDriveTitle = new DevExpress.XtraEditors.LabelControl();
			base.SuspendLayout();
			this.sbCompress.DotColor = System.Drawing.Color.Red;
			this.sbCompress.Location = new System.Drawing.Point(233, 0);
			this.sbCompress.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbCompress.Name = "sbCompress";
			this.sbCompress.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbCompress.Size = new System.Drawing.Size(87, 28);
			this.sbCompress.TabIndex = 1;
			this.sbCompress.Text = "Compress";
			this.sbCompress.Click += new System.EventHandler(sbCompress_Click);
			this.sbZeroFill.DotColor = System.Drawing.Color.Lime;
			this.sbZeroFill.Location = new System.Drawing.Point(140, 0);
			this.sbZeroFill.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbZeroFill.Name = "sbZeroFill";
			this.sbZeroFill.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbZeroFill.Size = new System.Drawing.Size(87, 28);
			this.sbZeroFill.TabIndex = 0;
			this.sbZeroFill.Text = "Prepare";
			this.sbZeroFill.Click += new System.EventHandler(sbZeroFill_Click);
			this.lcCompressDriveTitle.Location = new System.Drawing.Point(3, 6);
			this.lcCompressDriveTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcCompressDriveTitle.Name = "lcCompressDriveTitle";
			this.lcCompressDriveTitle.Size = new System.Drawing.Size(95, 16);
			this.lcCompressDriveTitle.TabIndex = 2;
			this.lcCompressDriveTitle.Text = "Compress drives";
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcCompressDriveTitle);
			base.Controls.Add(this.sbCompress);
			base.Controls.Add(this.sbZeroFill);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "AnyVMCompressControl";
			base.Size = new System.Drawing.Size(325, 31);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbZeroFill;

		private CustomSimpleButton sbCompress;

		private LabelControl lcCompressDriveTitle;
	}
}
