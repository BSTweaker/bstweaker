using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CustomControls.Controls
{
	partial class LanguageControl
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
			this.lueLanguage = new DevExpress.XtraEditors.LookUpEdit();
			this.lcLanguageSelectorTitle = new DevExpress.XtraEditors.LabelControl();
			((System.ComponentModel.ISupportInitialize)this.lueLanguage.Properties).BeginInit();
			base.SuspendLayout();
			this.lueLanguage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lueLanguage.Location = new System.Drawing.Point(100, 0);
			this.lueLanguage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lueLanguage.Name = "lueLanguage";
			this.lueLanguage.Properties.AllowFocused = false;
			this.lueLanguage.Properties.AppearanceDropDown.BackColor2 = System.Drawing.Color.FromArgb(255, 128, 0);
			this.lueLanguage.Properties.AutoHeight = false;
			this.lueLanguage.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.lueLanguage.Properties.DropDownRows = 10;
			this.lueLanguage.Size = new System.Drawing.Size(227, 28);
			this.lueLanguage.TabIndex = 10;
			this.lcLanguageSelectorTitle.Location = new System.Drawing.Point(3, 6);
			this.lcLanguageSelectorTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcLanguageSelectorTitle.Name = "lcLanguageSelectorTitle";
			this.lcLanguageSelectorTitle.Size = new System.Drawing.Size(55, 16);
			this.lcLanguageSelectorTitle.TabIndex = 11;
			this.lcLanguageSelectorTitle.Text = "Language";
			base.Appearance.BackColor = System.Drawing.Color.Transparent;
			base.Appearance.Options.UseBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcLanguageSelectorTitle);
			base.Controls.Add(this.lueLanguage);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "LanguageControl";
			base.Size = new System.Drawing.Size(327, 28);
			((System.ComponentModel.ISupportInitialize)this.lueLanguage.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LookUpEdit lueLanguage;

		private LabelControl lcLanguageSelectorTitle;
	}
}
