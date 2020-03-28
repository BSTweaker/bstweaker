using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CustomControls.Properties;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	partial class AnyVMMultiControl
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
			this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
			this.sbDeleteVm = new CustomControls.CustomSimpleButton();
			this.sbStopVm = new CustomControls.CustomSimpleButton();
			this.sbStartVm = new CustomControls.CustomSimpleButton();
			this.ceSelectAll = new DevExpress.XtraEditors.CheckEdit();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.flowLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.ceSelectAll.Properties).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.flowLayoutPanel1.Controls.Add(this.sbDeleteVm);
			this.flowLayoutPanel1.Controls.Add(this.sbStopVm);
			this.flowLayoutPanel1.Controls.Add(this.sbStartVm);
			this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new System.Drawing.Point(94, 0);
			this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
			this.flowLayoutPanel1.MinimumSize = new System.Drawing.Size(120, 0);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.flowLayoutPanel1.Size = new System.Drawing.Size(180, 32);
			this.flowLayoutPanel1.TabIndex = 2;
			this.sbDeleteVm.ImageOptions.Image = CustomControls.Properties.Resources.trash_24x24;
			this.sbDeleteVm.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.sbDeleteVm.Location = new System.Drawing.Point(145, 3);
			this.sbDeleteVm.Name = "sbDeleteVm";
			this.sbDeleteVm.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbDeleteVm.Size = new System.Drawing.Size(32, 26);
			this.sbDeleteVm.TabIndex = 3;
			this.sbDeleteVm.Click += new System.EventHandler(sbDeleteVm_Click);
			this.sbStopVm.ImageOptions.Image = CustomControls.Properties.Resources.stop_24x24;
			this.sbStopVm.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.sbStopVm.Location = new System.Drawing.Point(107, 3);
			this.sbStopVm.Name = "sbStopVm";
			this.sbStopVm.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbStopVm.Size = new System.Drawing.Size(32, 26);
			this.sbStopVm.TabIndex = 2;
			this.sbStopVm.Click += new System.EventHandler(sbStopVm_Click);
			this.sbStartVm.ImageOptions.Image = CustomControls.Properties.Resources.start_24x24;
			this.sbStartVm.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.sbStartVm.Location = new System.Drawing.Point(69, 3);
			this.sbStartVm.Name = "sbStartVm";
			this.sbStartVm.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbStartVm.Size = new System.Drawing.Size(32, 26);
			this.sbStartVm.TabIndex = 0;
			this.sbStartVm.Click += new System.EventHandler(sbStartVm_Click);
			this.ceSelectAll.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.ceSelectAll.Location = new System.Drawing.Point(3, 6);
			this.ceSelectAll.Name = "ceSelectAll";
			this.ceSelectAll.Properties.AllowFocused = false;
			this.ceSelectAll.Properties.Appearance.Options.UseTextOptions = true;
			this.ceSelectAll.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
			this.ceSelectAll.Properties.Caption = "Select All";
			this.ceSelectAll.Size = new System.Drawing.Size(88, 19);
			this.ceSelectAll.TabIndex = 1;
			this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 94f));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Controls.Add(this.ceSelectAll, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 1, 0);
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(274, 32);
			this.tableLayoutPanel1.TabIndex = 4;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			base.Controls.Add(this.tableLayoutPanel1);
			base.Name = "AnyVMMultiControl";
			base.Size = new System.Drawing.Size(277, 32);
			this.flowLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.ceSelectAll.Properties).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		private FlowLayoutPanel flowLayoutPanel1;

		private CheckEdit ceSelectAll;

		private TableLayoutPanel tableLayoutPanel1;

		private CustomSimpleButton sbStartVm;

		private CustomSimpleButton sbStopVm;

		private CustomSimpleButton sbDeleteVm;
	}
}
