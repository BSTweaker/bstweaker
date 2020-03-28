using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;

namespace CustomControls
{
	partial class CheckUpdateControl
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
			this.hyperlcCheckUpdate = new DevExpress.XtraEditors.HyperlinkLabelControl();
			this.rGroupUpdate = new DevExpress.XtraEditors.RadioGroup();
			this.sbCheckUpdate = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.rGroupUpdate.Properties).BeginInit();
			base.SuspendLayout();
			this.hyperlcCheckUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.hyperlcCheckUpdate.Appearance.Options.UseTextOptions = true;
			this.hyperlcCheckUpdate.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
			this.hyperlcCheckUpdate.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.hyperlcCheckUpdate.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
			this.hyperlcCheckUpdate.Location = new System.Drawing.Point(0, 32);
			this.hyperlcCheckUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.hyperlcCheckUpdate.Name = "hyperlcCheckUpdate";
			this.hyperlcCheckUpdate.Size = new System.Drawing.Size(358, 22);
			this.hyperlcCheckUpdate.TabIndex = 2;
			this.hyperlcCheckUpdate.Text = "Actual version: 6.01.01";
			this.rGroupUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.rGroupUpdate.EditValue = 1;
			this.rGroupUpdate.Location = new System.Drawing.Point(0, 61);
			this.rGroupUpdate.Name = "rGroupUpdate";
			this.rGroupUpdate.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.rGroupUpdate.Properties.Appearance.Options.UseBackColor = true;
			this.rGroupUpdate.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[4]
			{
				new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Every day"),
				new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Every week"),
				new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Every month"),
				new DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Disable")
			});
			this.rGroupUpdate.Size = new System.Drawing.Size(358, 181);
			this.rGroupUpdate.TabIndex = 3;
			this.sbCheckUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.sbCheckUpdate.Location = new System.Drawing.Point(0, 0);
			this.sbCheckUpdate.Margin = new System.Windows.Forms.Padding(0);
			this.sbCheckUpdate.Name = "sbCheckUpdate";
			this.sbCheckUpdate.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbCheckUpdate.Size = new System.Drawing.Size(358, 28);
			this.sbCheckUpdate.TabIndex = 0;
			this.sbCheckUpdate.Text = "Check update";
			this.sbCheckUpdate.Click += new System.EventHandler(sbCheckUpdate_Click);
			base.Appearance.BackColor = System.Drawing.Color.Transparent;
			base.Appearance.Options.UseBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbCheckUpdate);
			base.Controls.Add(this.rGroupUpdate);
			base.Controls.Add(this.hyperlcCheckUpdate);
			base.Margin = new System.Windows.Forms.Padding(0);
			base.Name = "CheckUpdateControl";
			base.Size = new System.Drawing.Size(358, 242);
			((System.ComponentModel.ISupportInitialize)this.rGroupUpdate.Properties).EndInit();
			base.ResumeLayout(false);
		}

		private HyperlinkLabelControl hyperlcCheckUpdate;

		private CustomSimpleButton sbCheckUpdate;

		private RadioGroup rGroupUpdate;
	}
}
