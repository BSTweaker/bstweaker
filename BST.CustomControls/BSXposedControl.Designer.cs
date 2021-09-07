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
			base.SuspendLayout();
			this.lcXposedTitle.Location = new System.Drawing.Point(3, 3);
			this.lcXposedTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcXposedTitle.Name = "lcXposedTitle";
			this.lcXposedTitle.Size = new System.Drawing.Size(64, 13);
			this.lcXposedTitle.TabIndex = 0;
			this.lcXposedTitle.Text = "Xposed (x86)";
			this.sbXposedUnPatch.DotColor = System.Drawing.Color.Lime;
			this.sbXposedUnPatch.Location = new System.Drawing.Point(200, 0);
			this.sbXposedUnPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbXposedUnPatch.Name = "sbXposedUnPatch";
			this.sbXposedUnPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbXposedUnPatch.Size = new System.Drawing.Size(75, 23);
			this.sbXposedUnPatch.TabIndex = 2;
			this.sbXposedUnPatch.Text = "UnPatch";
			this.sbXposedUnPatch.Click += new System.EventHandler(sbXposedUnPatch_Click);
			this.sbXposedPatch.DotColor = System.Drawing.Color.Lime;
			this.sbXposedPatch.Location = new System.Drawing.Point(120, 0);
			this.sbXposedPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbXposedPatch.Name = "sbXposedPatch";
			this.sbXposedPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbXposedPatch.Size = new System.Drawing.Size(75, 23);
			this.sbXposedPatch.TabIndex = 1;
			this.sbXposedPatch.Text = "Patch";
			this.sbXposedPatch.Click += new System.EventHandler(sbXposedPatch_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbXposedUnPatch);
			base.Controls.Add(this.sbXposedPatch);
			base.Controls.Add(this.lcXposedTitle);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "BSXposedControl";
			base.Size = new System.Drawing.Size(295, 26);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LabelControl lcXposedTitle;

		private CustomSimpleButton sbXposedPatch;

		private CustomSimpleButton sbXposedUnPatch;
	}
}
