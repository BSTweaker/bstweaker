using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using FileManager;
using NLog;

namespace CustomControls
{
	partial class FMProgressForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomControls.FMProgressForm));
			this.pbProgress = new DevExpress.XtraEditors.ProgressBarControl();
			this.lcFileName = new DevExpress.XtraEditors.LabelControl();
			this.sbCancel = new CustomControls.CustomSimpleButton();
			this.pbTotalProgress = new DevExpress.XtraEditors.ProgressBarControl();
			this.lcTotalProgress = new DevExpress.XtraEditors.LabelControl();
			((System.ComponentModel.ISupportInitialize)this.pbProgress.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pbTotalProgress.Properties).BeginInit();
			base.SuspendLayout();
			this.pbProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.pbProgress.Location = new System.Drawing.Point(12, 119);
			this.pbProgress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.pbProgress.Name = "pbProgress";
			this.pbProgress.Size = new System.Drawing.Size(497, 30);
			this.pbProgress.TabIndex = 0;
			this.lcFileName.Appearance.Options.UseTextOptions = true;
			this.lcFileName.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.lcFileName.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.lcFileName.Location = new System.Drawing.Point(12, 80);
			this.lcFileName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcFileName.Name = "lcFileName";
			this.lcFileName.Size = new System.Drawing.Size(497, 33);
			this.lcFileName.TabIndex = 1;
			this.sbCancel.Location = new System.Drawing.Point(434, 155);
			this.sbCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbCancel.Name = "sbCancel";
			this.sbCancel.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbCancel.Size = new System.Drawing.Size(75, 23);
			this.sbCancel.TabIndex = 2;
			this.sbCancel.Text = "Cancel";
			this.sbCancel.Click += new System.EventHandler(sbCancel_Click);
			this.pbTotalProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.pbTotalProgress.Location = new System.Drawing.Point(12, 44);
			this.pbTotalProgress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.pbTotalProgress.Name = "pbTotalProgress";
			this.pbTotalProgress.Size = new System.Drawing.Size(497, 30);
			this.pbTotalProgress.TabIndex = 3;
			this.lcTotalProgress.Appearance.Options.UseTextOptions = true;
			this.lcTotalProgress.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
			this.lcTotalProgress.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.lcTotalProgress.Location = new System.Drawing.Point(12, 5);
			this.lcTotalProgress.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcTotalProgress.Name = "lcTotalProgress";
			this.lcTotalProgress.Size = new System.Drawing.Size(497, 33);
			this.lcTotalProgress.TabIndex = 4;
			base.Appearance.Options.UseFont = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(525, 189);
			this.CloseBox = false;
			base.Controls.Add(this.lcTotalProgress);
			base.Controls.Add(this.pbTotalProgress);
			base.Controls.Add(this.sbCancel);
			base.Controls.Add(this.lcFileName);
			base.Controls.Add(this.pbProgress);
			this.Font = new System.Drawing.Font("Tahoma", 9.75f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.Name = "FMProgressForm";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Progress";
			((System.ComponentModel.ISupportInitialize)this.pbProgress.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pbTotalProgress.Properties).EndInit();
			base.ResumeLayout(false);
		}

		private ProgressBarControl pbProgress;

		private LabelControl lcFileName;

		private CustomSimpleButton sbCancel;

		private ProgressBarControl pbTotalProgress;

		private LabelControl lcTotalProgress;
	}
}
