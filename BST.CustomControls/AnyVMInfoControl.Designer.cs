using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	partial class AnyVMInfoControl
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
			this.lcProgramDirTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcDataDirTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcSelectedDataDirTitle = new DevExpress.XtraEditors.LabelControl();
			this.hyperlcProgramDir = new DevExpress.XtraEditors.HyperlinkLabelControl();
			this.hyperlcDataDir = new DevExpress.XtraEditors.HyperlinkLabelControl();
			this.hyperlcSelectedDataDir = new DevExpress.XtraEditors.HyperlinkLabelControl();
			this.lcVersionTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcVersion = new DevExpress.XtraEditors.LabelControl();
			base.SuspendLayout();
			this.lcProgramDirTitle.Location = new System.Drawing.Point(3, 4);
			this.lcProgramDirTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcProgramDirTitle.Name = "lcProgramDirTitle";
			this.lcProgramDirTitle.Size = new System.Drawing.Size(69, 16);
			this.lcProgramDirTitle.TabIndex = 0;
			this.lcProgramDirTitle.Text = "Program Dir";
			this.lcDataDirTitle.Location = new System.Drawing.Point(3, 38);
			this.lcDataDirTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcDataDirTitle.Name = "lcDataDirTitle";
			this.lcDataDirTitle.Size = new System.Drawing.Size(46, 16);
			this.lcDataDirTitle.TabIndex = 0;
			this.lcDataDirTitle.Text = "Data Dir";
			this.lcDataDirTitle.Click += new System.EventHandler(lcDataDirTitle_Click);
			this.lcSelectedDataDirTitle.Location = new System.Drawing.Point(3, 71);
			this.lcSelectedDataDirTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcSelectedDataDirTitle.Name = "lcSelectedDataDirTitle";
			this.lcSelectedDataDirTitle.Size = new System.Drawing.Size(101, 16);
			this.lcSelectedDataDirTitle.TabIndex = 0;
			this.lcSelectedDataDirTitle.Text = "Selected Instance";
			this.hyperlcProgramDir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.hyperlcProgramDir.Appearance.Options.UseTextOptions = true;
			this.hyperlcProgramDir.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.hyperlcProgramDir.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.hyperlcProgramDir.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
			this.hyperlcProgramDir.Location = new System.Drawing.Point(159, 4);
			this.hyperlcProgramDir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.hyperlcProgramDir.Name = "hyperlcProgramDir";
			this.hyperlcProgramDir.Size = new System.Drawing.Size(279, 16);
			this.hyperlcProgramDir.TabIndex = 4;
			this.hyperlcProgramDir.Text = "C:\\";
			this.hyperlcDataDir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.hyperlcDataDir.Appearance.Options.UseTextOptions = true;
			this.hyperlcDataDir.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.hyperlcDataDir.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.hyperlcDataDir.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
			this.hyperlcDataDir.Location = new System.Drawing.Point(159, 38);
			this.hyperlcDataDir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.hyperlcDataDir.Name = "hyperlcDataDir";
			this.hyperlcDataDir.Size = new System.Drawing.Size(279, 16);
			this.hyperlcDataDir.TabIndex = 5;
			this.hyperlcDataDir.Text = "C:\\";
			this.hyperlcSelectedDataDir.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.hyperlcSelectedDataDir.Appearance.Options.UseTextOptions = true;
			this.hyperlcSelectedDataDir.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.hyperlcSelectedDataDir.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.hyperlcSelectedDataDir.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
			this.hyperlcSelectedDataDir.Location = new System.Drawing.Point(159, 71);
			this.hyperlcSelectedDataDir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.hyperlcSelectedDataDir.Name = "hyperlcSelectedDataDir";
			this.hyperlcSelectedDataDir.Size = new System.Drawing.Size(279, 16);
			this.hyperlcSelectedDataDir.TabIndex = 6;
			this.hyperlcSelectedDataDir.Text = "C:\\";
			this.lcVersionTitle.Location = new System.Drawing.Point(3, 106);
			this.lcVersionTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcVersionTitle.Name = "lcVersionTitle";
			this.lcVersionTitle.Size = new System.Drawing.Size(43, 16);
			this.lcVersionTitle.TabIndex = 7;
			this.lcVersionTitle.Text = "Version";
			this.lcVersion.Location = new System.Drawing.Point(159, 106);
			this.lcVersion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcVersion.Name = "lcVersion";
			this.lcVersion.Size = new System.Drawing.Size(20, 16);
			this.lcVersion.TabIndex = 8;
			this.lcVersion.Text = "Ver";
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcVersion);
			base.Controls.Add(this.lcVersionTitle);
			base.Controls.Add(this.hyperlcSelectedDataDir);
			base.Controls.Add(this.hyperlcDataDir);
			base.Controls.Add(this.hyperlcProgramDir);
			base.Controls.Add(this.lcProgramDirTitle);
			base.Controls.Add(this.lcDataDirTitle);
			base.Controls.Add(this.lcSelectedDataDirTitle);
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "AnyVMInfoControl";
			base.Size = new System.Drawing.Size(441, 146);
			base.DoubleClick += new System.EventHandler(AnyVMInfoControl_DoubleClick);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LabelControl lcProgramDirTitle;

		private LabelControl lcDataDirTitle;

		private LabelControl lcSelectedDataDirTitle;

		private HyperlinkLabelControl hyperlcProgramDir;

		private HyperlinkLabelControl hyperlcDataDir;

		private HyperlinkLabelControl hyperlcSelectedDataDir;

		private LabelControl lcVersionTitle;

		private LabelControl lcVersion;
	}
}
