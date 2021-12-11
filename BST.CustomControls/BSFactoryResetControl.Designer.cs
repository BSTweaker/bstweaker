using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;
using Engine.Sub;

namespace CustomControls
{
	partial class BSFactoryResetControl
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
			this.lueFactoryResetDiskSize = new DevExpress.XtraEditors.LookUpEdit();
			this.lcFactoryResetTitle = new DevExpress.XtraEditors.LabelControl();
			this.sbApply = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.lueFactoryResetDiskSize.Properties).BeginInit();
			base.SuspendLayout();
			this.lueFactoryResetDiskSize.Location = new System.Drawing.Point(123, 1);
			this.lueFactoryResetDiskSize.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lueFactoryResetDiskSize.Name = "lueFactoryResetDiskSize";
			this.lueFactoryResetDiskSize.Properties.AllowFocused = false;
			this.lueFactoryResetDiskSize.Properties.Appearance.Options.UseTextOptions = true;
			this.lueFactoryResetDiskSize.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
			this.lueFactoryResetDiskSize.Properties.AutoHeight = false;
			this.lueFactoryResetDiskSize.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.lueFactoryResetDiskSize.Properties.DropDownRows = 12;
			this.lueFactoryResetDiskSize.Size = new System.Drawing.Size(71, 23);
			this.lueFactoryResetDiskSize.TabIndex = 18;
			this.lcFactoryResetTitle.Location = new System.Drawing.Point(3, 5);
			this.lcFactoryResetTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcFactoryResetTitle.Name = "lcFactoryResetTitle";
			this.lcFactoryResetTitle.Size = new System.Drawing.Size(68, 13);
			this.lcFactoryResetTitle.TabIndex = 2;
			this.lcFactoryResetTitle.Text = "Factory Reset";
			this.sbApply.DotColor = System.Drawing.Color.Red;
			this.sbApply.Location = new System.Drawing.Point(200, 1);
			this.sbApply.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbApply.Name = "sbApply";
			this.sbApply.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbApply.Size = new System.Drawing.Size(75, 23);
			this.sbApply.TabIndex = 1;
			this.sbApply.Text = "Apply";
			this.sbApply.Click += new System.EventHandler(sbApply_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lueFactoryResetDiskSize);
			base.Controls.Add(this.lcFactoryResetTitle);
			base.Controls.Add(this.sbApply);
			base.Name = "BSFactoryResetControl";
			base.Size = new System.Drawing.Size(279, 25);
			((System.ComponentModel.ISupportInitialize)this.lueFactoryResetDiskSize.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private CustomSimpleButton sbApply;

		private LabelControl lcFactoryResetTitle;

		private LookUpEdit lueFactoryResetDiskSize;
	}
}
