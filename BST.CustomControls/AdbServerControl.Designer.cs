using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Properties;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	partial class AdbServerControl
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
			this.lcAdbServerState = new DevExpress.XtraEditors.LabelControl();
			this.sbAdbServerRestart = new CustomControls.CustomSimpleButton();
			base.SuspendLayout();
			this.lcAdbServerState.ImageAlignToText = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
			this.lcAdbServerState.ImageOptions.Alignment = System.Drawing.ContentAlignment.MiddleLeft;
			this.lcAdbServerState.ImageOptions.Image = CustomControls.Properties.Resources.link_disconnected_16x16;
			this.lcAdbServerState.IndentBetweenImageAndText = 10;
			this.lcAdbServerState.Location = new System.Drawing.Point(3, 6);
			this.lcAdbServerState.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcAdbServerState.Name = "lcAdbServerState";
			this.lcAdbServerState.Size = new System.Drawing.Size(93, 20);
			this.lcAdbServerState.TabIndex = 0;
			this.lcAdbServerState.Text = "ADB Server";
			this.sbAdbServerRestart.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.sbAdbServerRestart.ImageOptions.Image = CustomControls.Properties.Resources.restart_24x24;
			this.sbAdbServerRestart.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.sbAdbServerRestart.Location = new System.Drawing.Point(220, 1);
			this.sbAdbServerRestart.Margin = new System.Windows.Forms.Padding(0);
			this.sbAdbServerRestart.Name = "sbAdbServerRestart";
			this.sbAdbServerRestart.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbAdbServerRestart.Size = new System.Drawing.Size(59, 30);
			this.sbAdbServerRestart.TabIndex = 1;
			this.sbAdbServerRestart.Click += new System.EventHandler(sbAdbServerRestart_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbAdbServerRestart);
			base.Controls.Add(this.lcAdbServerState);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "AdbServerControl";
			base.Size = new System.Drawing.Size(281, 32);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LabelControl lcAdbServerState;

		private CustomSimpleButton sbAdbServerRestart;
	}
}
