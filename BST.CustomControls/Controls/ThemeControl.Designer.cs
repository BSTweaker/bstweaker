using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CustomControls.Controls
{
	partial class ThemeControl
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
			this.lueSkinSelector = new DevExpress.XtraEditors.LookUpEdit();
			this.lcThemeSelectorTitle = new DevExpress.XtraEditors.LabelControl();
			((System.ComponentModel.ISupportInitialize)this.lueSkinSelector.Properties).BeginInit();
			base.SuspendLayout();
			this.lueSkinSelector.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lueSkinSelector.Location = new System.Drawing.Point(100, 0);
			this.lueSkinSelector.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lueSkinSelector.Name = "lueSkinSelector";
			this.lueSkinSelector.Properties.AllowFocused = false;
			this.lueSkinSelector.Properties.AppearanceDropDown.BackColor2 = System.Drawing.Color.FromArgb(255, 128, 0);
			this.lueSkinSelector.Properties.AutoHeight = false;
			this.lueSkinSelector.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.lueSkinSelector.Properties.DropDownRows = 20;
			this.lueSkinSelector.Size = new System.Drawing.Size(269, 28);
			this.lueSkinSelector.TabIndex = 6;
			this.lcThemeSelectorTitle.Location = new System.Drawing.Point(3, 6);
			this.lcThemeSelectorTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcThemeSelectorTitle.Name = "lcThemeSelectorTitle";
			this.lcThemeSelectorTitle.Size = new System.Drawing.Size(40, 16);
			this.lcThemeSelectorTitle.TabIndex = 11;
			this.lcThemeSelectorTitle.Text = "Theme";
			base.Appearance.BackColor = System.Drawing.Color.Transparent;
			base.Appearance.Options.UseBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcThemeSelectorTitle);
			base.Controls.Add(this.lueSkinSelector);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "ThemeControl";
			base.Size = new System.Drawing.Size(369, 28);
			((System.ComponentModel.ISupportInitialize)this.lueSkinSelector.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LookUpEdit lueSkinSelector;

		private LabelControl lcThemeSelectorTitle;
	}
}
