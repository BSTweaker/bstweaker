using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;

namespace BlueStacksTweaker
{
	partial class SplashScreen1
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
			this.marqueeProgressBarControl1 = new DevExpress.XtraEditors.MarqueeProgressBarControl();
			this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
			((System.ComponentModel.ISupportInitialize)this.marqueeProgressBarControl1.Properties).BeginInit();
			base.SuspendLayout();
			this.marqueeProgressBarControl1.EditValue = 0;
			this.marqueeProgressBarControl1.Location = new System.Drawing.Point(23, 81);
			this.marqueeProgressBarControl1.Name = "marqueeProgressBarControl1";
			this.marqueeProgressBarControl1.Size = new System.Drawing.Size(404, 12);
			this.marqueeProgressBarControl1.TabIndex = 5;
			this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold);
			this.labelControl2.Appearance.Options.UseFont = true;
			this.labelControl2.Location = new System.Drawing.Point(23, 35);
			this.labelControl2.Name = "labelControl2";
			this.labelControl2.Size = new System.Drawing.Size(198, 16);
			this.labelControl2.TabIndex = 7;
			this.labelControl2.Text = "BlueStacks Tweaker Starting...";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(450, 144);
			base.Controls.Add(this.labelControl2);
			base.Controls.Add(this.marqueeProgressBarControl1);
			base.Name = "SplashScreen1";
			this.Text = "Form1";
			((System.ComponentModel.ISupportInitialize)this.marqueeProgressBarControl1.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private MarqueeProgressBarControl marqueeProgressBarControl1;

		private LabelControl labelControl2;
	}
}
