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
	partial class BSXposedControl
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
			this.lcXposedTitle = new DevExpress.XtraEditors.LabelControl();
			this.sbXposedUnPatch = new CustomControls.CustomSimpleButton();
			this.sbXposedPatch = new CustomControls.CustomSimpleButton();
			this.sbXposedInstall = new CustomControls.CustomSimpleButton();
			this.sbXposedFlash = new CustomControls.CustomSimpleButton();
			base.SuspendLayout();
			this.lcXposedTitle.Location = new System.Drawing.Point(3, 2);
			this.lcXposedTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcXposedTitle.Name = "lcXposedTitle";
			this.lcXposedTitle.Size = new System.Drawing.Size(100, 13);
			this.lcXposedTitle.TabIndex = 0;
			this.lcXposedTitle.Text = "Xposed (Nougat 7.1)";
			this.sbXposedUnPatch.DotColor = System.Drawing.Color.Lime;
			this.sbXposedUnPatch.Location = new System.Drawing.Point(0, 54);
			this.sbXposedUnPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbXposedUnPatch.Name = "sbXposedUnPatch";
			this.sbXposedUnPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbXposedUnPatch.Size = new System.Drawing.Size(75, 23);
			this.sbXposedUnPatch.TabIndex = 2;
			this.sbXposedUnPatch.Text = "UnPatch";
			this.sbXposedPatch.DotColor = System.Drawing.Color.Lime;
			this.sbXposedPatch.Location = new System.Drawing.Point(0, 27);
			this.sbXposedPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbXposedPatch.Name = "sbXposedPatch";
			this.sbXposedPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbXposedPatch.Size = new System.Drawing.Size(75, 23);
			this.sbXposedPatch.TabIndex = 1;
			this.sbXposedPatch.Text = "Patch";
			this.sbXposedInstall.DotColor = System.Drawing.Color.Lime;
			this.sbXposedInstall.Location = new System.Drawing.Point(81, 27);
			this.sbXposedInstall.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbXposedInstall.Name = "sbXposedInstall";
			this.sbXposedInstall.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbXposedInstall.Size = new System.Drawing.Size(75, 23);
			this.sbXposedInstall.TabIndex = 3;
			this.sbXposedInstall.Text = "Install";
			this.sbXposedFlash.DotColor = System.Drawing.Color.Lime;
			this.sbXposedFlash.Location = new System.Drawing.Point(81, 54);
			this.sbXposedFlash.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbXposedFlash.Name = "sbXposedFlash";
			this.sbXposedFlash.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbXposedFlash.Size = new System.Drawing.Size(75, 23);
			this.sbXposedFlash.TabIndex = 4;
			this.sbXposedFlash.Text = "Flash";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbXposedFlash);
			base.Controls.Add(this.sbXposedInstall);
			base.Controls.Add(this.sbXposedUnPatch);
			base.Controls.Add(this.sbXposedPatch);
			base.Controls.Add(this.lcXposedTitle);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "BSXposedControl";
			base.Size = new System.Drawing.Size(166, 87);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LabelControl lcXposedTitle;

		private CustomSimpleButton sbXposedPatch;

		private CustomSimpleButton sbXposedUnPatch;

		private CustomSimpleButton sbXposedInstall;

		private CustomSimpleButton sbXposedFlash;
	}
}
