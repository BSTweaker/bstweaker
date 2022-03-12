using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CustomControls.Controls
{
	partial class EmulatorSelectorControl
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
			this.lueEmulatorSelector = new DevExpress.XtraEditors.LookUpEdit();
			this.lcEmulatorSelectorTitle = new DevExpress.XtraEditors.LabelControl();
			((System.ComponentModel.ISupportInitialize)this.lueEmulatorSelector.Properties).BeginInit();
			base.SuspendLayout();
			this.lueEmulatorSelector.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lueEmulatorSelector.Location = new System.Drawing.Point(68, 0);
			this.lueEmulatorSelector.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lueEmulatorSelector.Name = "lueEmulatorSelector";
			this.lueEmulatorSelector.Properties.AllowFocused = false;
			this.lueEmulatorSelector.Properties.AutoHeight = false;
			this.lueEmulatorSelector.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.lueEmulatorSelector.Properties.DropDownRows = 8;
			this.lueEmulatorSelector.Size = new System.Drawing.Size(198, 23);
			this.lueEmulatorSelector.TabIndex = 9;
			this.lcEmulatorSelectorTitle.Location = new System.Drawing.Point(3, 5);
			this.lcEmulatorSelectorTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcEmulatorSelectorTitle.Name = "lcEmulatorSelectorTitle";
			this.lcEmulatorSelectorTitle.Size = new System.Drawing.Size(42, 13);
			this.lcEmulatorSelectorTitle.TabIndex = 10;
			this.lcEmulatorSelectorTitle.Text = "Emulator";
			base.Appearance.BackColor = System.Drawing.Color.Transparent;
			base.Appearance.Options.UseBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcEmulatorSelectorTitle);
			base.Controls.Add(this.lueEmulatorSelector);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "EmulatorSelectorControl";
			base.Size = new System.Drawing.Size(266, 23);
			((System.ComponentModel.ISupportInitialize)this.lueEmulatorSelector.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LookUpEdit lueEmulatorSelector;

		private LabelControl lcEmulatorSelectorTitle;
	}
}
