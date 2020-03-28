using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Engine;
using Engine.Sub;
using Helpers;
using VirtualMachines;

namespace CustomControls
{
	partial class AnyVMDeviceControl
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
			this.flpDeviceProps = new System.Windows.Forms.FlowLayoutPanel();
			this.anyVMDeviceUniversalControl1 = new CustomControls.AnyVMDeviceUniversalControl();
			this.flpDeviceProps.SuspendLayout();
			base.SuspendLayout();
			this.flpDeviceProps.Controls.Add(this.anyVMDeviceUniversalControl1);
			this.flpDeviceProps.Dock = System.Windows.Forms.DockStyle.Fill;
			this.flpDeviceProps.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
			this.flpDeviceProps.Location = new System.Drawing.Point(0, 0);
			this.flpDeviceProps.Name = "flpDeviceProps";
			this.flpDeviceProps.Size = new System.Drawing.Size(435, 219);
			this.flpDeviceProps.TabIndex = 8;
			this.flpDeviceProps.WrapContents = false;
			this.anyVMDeviceUniversalControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.anyVMDeviceUniversalControl1.DeviceProp = null;
			this.anyVMDeviceUniversalControl1.Location = new System.Drawing.Point(3, 2);
			this.anyVMDeviceUniversalControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.anyVMDeviceUniversalControl1.Name = "anyVMDeviceUniversalControl1";
			this.anyVMDeviceUniversalControl1.Size = new System.Drawing.Size(0, 32);
			this.anyVMDeviceUniversalControl1.TabIndex = 0;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.flpDeviceProps);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "AnyVMDeviceControl";
			base.Size = new System.Drawing.Size(435, 219);
			this.flpDeviceProps.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		private FlowLayoutPanel flpDeviceProps;

		private AnyVMDeviceUniversalControl anyVMDeviceUniversalControl1;
	}
}
