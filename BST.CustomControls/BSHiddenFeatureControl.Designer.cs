using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using VirtualMachines;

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
			this.sbHomeScreentUnPatch = new CustomControls.CustomSimpleButton();
			this.sbHomeScreenPatch = new CustomControls.CustomSimpleButton();
			this.lcBSHideLauncher = new DevExpress.XtraEditors.LabelControl();
			base.SuspendLayout();
			this.lcSingleTabTitle.Location = new System.Drawing.Point(3, 5);
			this.lcSingleTabTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcSingleTabTitle.Name = "lcSingleTabTitle";
			this.lcSingleTabTitle.Size = new System.Drawing.Size(78, 13);
			this.lcSingleTabTitle.TabIndex = 1;
			this.lcSingleTabTitle.Text = "Single Tab mode";
			this.lcSingleTabTitle.Visible = false;
			this.sbHomeScreentUnPatch.DotColor = System.Drawing.Color.Lime;
			this.sbHomeScreentUnPatch.Location = new System.Drawing.Point(200, 0);
			this.sbHomeScreentUnPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbHomeScreentUnPatch.Name = "sbHomeScreentUnPatch";
			this.sbHomeScreentUnPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbHomeScreentUnPatch.Size = new System.Drawing.Size(75, 23);
			this.sbHomeScreentUnPatch.TabIndex = 7;
			this.sbHomeScreentUnPatch.Text = "UnPatch";
			this.sbHomeScreenPatch.DotColor = System.Drawing.Color.Lime;
			this.sbHomeScreenPatch.Location = new System.Drawing.Point(120, 0);
			this.sbHomeScreenPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbHomeScreenPatch.Name = "sbHomeScreenPatch";
			this.sbHomeScreenPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbHomeScreenPatch.Size = new System.Drawing.Size(75, 23);
			this.sbHomeScreenPatch.TabIndex = 2;
			this.sbHomeScreenPatch.Text = "Patch";
			this.lcBSHideLauncher.Location = new System.Drawing.Point(3, 5);
			this.lcBSHideLauncher.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcBSHideLauncher.Name = "lcBSHideLauncher";
			this.lcBSHideLauncher.Size = new System.Drawing.Size(68, 13);
			this.lcBSHideLauncher.TabIndex = 8;
			this.lcBSHideLauncher.Text = "Hide Launcher";
			this.lcBSHideLauncher.ToolTip = "Install any Launcher before the patch";
			this.lcBSHideLauncher.Visible = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcBSHideLauncher);
			base.Controls.Add(this.lcSingleTabTitle);
			base.Controls.Add(this.sbHomeScreentUnPatch);
			base.Controls.Add(this.sbHomeScreenPatch);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "BSHiddenFeatureControl";
			base.Size = new System.Drawing.Size(279, 25);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbHomeScreenPatch;

		private LabelControl lcSingleTabTitle;

		private CustomSimpleButton sbHomeScreentUnPatch;

		private LabelControl lcBSHideLauncher;
	}
}
