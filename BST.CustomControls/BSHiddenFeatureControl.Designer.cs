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
	partial class BSHiddenFeatureControl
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
			this.lcSingleTabTitle = new DevExpress.XtraEditors.LabelControl();
			this.sbNCSoftUnPatch = new CustomControls.CustomSimpleButton();
			this.sbNCSoftPatch = new CustomControls.CustomSimpleButton();
			base.SuspendLayout();
			this.lcSingleTabTitle.Location = new System.Drawing.Point(3, 6);
			this.lcSingleTabTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcSingleTabTitle.Name = "lcSingleTabTitle";
			this.lcSingleTabTitle.Size = new System.Drawing.Size(97, 16);
			this.lcSingleTabTitle.TabIndex = 1;
			this.lcSingleTabTitle.Text = "Single Tab mode";
			this.sbNCSoftUnPatch.DotColor = System.Drawing.Color.Lime;
			this.sbNCSoftUnPatch.Location = new System.Drawing.Point(233, 0);
			this.sbNCSoftUnPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbNCSoftUnPatch.Name = "sbNCSoftUnPatch";
			this.sbNCSoftUnPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbNCSoftUnPatch.Size = new System.Drawing.Size(87, 28);
			this.sbNCSoftUnPatch.TabIndex = 7;
			this.sbNCSoftUnPatch.Text = "UnPatch";
			this.sbNCSoftUnPatch.Click += new System.EventHandler(sbCustomUIUnPatch_Click);
			this.sbNCSoftPatch.DotColor = System.Drawing.Color.Lime;
			this.sbNCSoftPatch.Location = new System.Drawing.Point(140, 0);
			this.sbNCSoftPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbNCSoftPatch.Name = "sbNCSoftPatch";
			this.sbNCSoftPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbNCSoftPatch.Size = new System.Drawing.Size(87, 28);
			this.sbNCSoftPatch.TabIndex = 2;
			this.sbNCSoftPatch.Text = "Patch";
			this.sbNCSoftPatch.Click += new System.EventHandler(sbCustomUIPatch_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcSingleTabTitle);
			base.Controls.Add(this.sbNCSoftUnPatch);
			base.Controls.Add(this.sbNCSoftPatch);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "BSHiddenFeatureControl";
			base.Size = new System.Drawing.Size(325, 31);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbNCSoftPatch;

		private LabelControl lcSingleTabTitle;

		private CustomSimpleButton sbNCSoftUnPatch;
	}
}
