using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using Engine;

namespace CustomControls
{
	partial class AnyVMDeviceUniversalControl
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
			this.lcProperty = new DevExpress.XtraEditors.LabelControl();
			this.teProperty = new DevExpress.XtraEditors.TextEdit();
			this.sbGenerateRandomProperty = new CustomControls.CustomSimpleButton();
			this.sbApplyProperty = new CustomControls.CustomSimpleButton();
			this.sbReadProperty = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.teProperty.Properties).BeginInit();
			base.SuspendLayout();
			this.lcProperty.Location = new System.Drawing.Point(3, 6);
			this.lcProperty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcProperty.Name = "lcProperty";
			this.lcProperty.Size = new System.Drawing.Size(42, 13);
			this.lcProperty.TabIndex = 8;
			this.lcProperty.Text = "Property";
			this.teProperty.Location = new System.Drawing.Point(81, 2);
			this.teProperty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.teProperty.Name = "teProperty";
			this.teProperty.Properties.AutoHeight = false;
			this.teProperty.Properties.Mask.EditMask = "\\d*";
			this.teProperty.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
			this.teProperty.Properties.Mask.ShowPlaceHolders = false;
			this.teProperty.Properties.MaxLength = 14;
			this.teProperty.Size = new System.Drawing.Size(125, 23);
			this.teProperty.TabIndex = 10;
			this.sbGenerateRandomProperty.Location = new System.Drawing.Point(210, 2);
			this.sbGenerateRandomProperty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbGenerateRandomProperty.Name = "sbGenerateRandomProperty";
			this.sbGenerateRandomProperty.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbGenerateRandomProperty.Size = new System.Drawing.Size(69, 23);
			this.sbGenerateRandomProperty.TabIndex = 11;
			this.sbGenerateRandomProperty.Text = "Random";
			this.sbGenerateRandomProperty.Click += new System.EventHandler(sbGenerateRandomProperty_Click);
			this.sbApplyProperty.Location = new System.Drawing.Point(357, 2);
			this.sbApplyProperty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbApplyProperty.Name = "sbApplyProperty";
			this.sbApplyProperty.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbApplyProperty.Size = new System.Drawing.Size(69, 23);
			this.sbApplyProperty.TabIndex = 12;
			this.sbApplyProperty.Text = "Apply";
			this.sbApplyProperty.Click += new System.EventHandler(sbApplyProperty_Click);
			this.sbReadProperty.Location = new System.Drawing.Point(284, 2);
			this.sbReadProperty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbReadProperty.Name = "sbReadProperty";
			this.sbReadProperty.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbReadProperty.Size = new System.Drawing.Size(69, 23);
			this.sbReadProperty.TabIndex = 9;
			this.sbReadProperty.Text = "Read";
			this.sbReadProperty.Click += new System.EventHandler(sbReadProperty_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lcProperty);
			base.Controls.Add(this.teProperty);
			base.Controls.Add(this.sbGenerateRandomProperty);
			base.Controls.Add(this.sbApplyProperty);
			base.Controls.Add(this.sbReadProperty);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "AnyVMDeviceUniversalControl";
			base.Size = new System.Drawing.Size(430, 26);
			((System.ComponentModel.ISupportInitialize)this.teProperty.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LabelControl lcProperty;

		private TextEdit teProperty;

		private CustomSimpleButton sbGenerateRandomProperty;

		private CustomSimpleButton sbApplyProperty;

		private CustomSimpleButton sbReadProperty;
	}
}
