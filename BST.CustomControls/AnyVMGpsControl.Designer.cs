using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using Engine;
using Engine.Sub;
using Helpers;
using VirtualMachines;

namespace CustomControls
{
	partial class AnyVMGpsControl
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
			this.teLatitude = new DevExpress.XtraEditors.TextEdit();
			this.lcLatitudeTitle = new DevExpress.XtraEditors.LabelControl();
			this.teLongitude = new DevExpress.XtraEditors.TextEdit();
			this.lcLongitudeTitle = new DevExpress.XtraEditors.LabelControl();
			this.sbGenerateRandomGps = new CustomControls.CustomSimpleButton();
			this.sbApplyGps = new CustomControls.CustomSimpleButton();
			this.sbReadProperty = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.teLatitude.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.teLongitude.Properties).BeginInit();
			base.SuspendLayout();
			this.teLatitude.Location = new System.Drawing.Point(81, 3);
			this.teLatitude.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.teLatitude.Name = "teLatitude";
			this.teLatitude.Properties.AutoHeight = false;
			this.teLatitude.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
			this.teLatitude.Properties.Mask.EditMask = "-{0,1}\\d{0,3}[,|.]{0,1}\\d{0,20}";
			this.teLatitude.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
			this.teLatitude.Properties.Mask.ShowPlaceHolders = false;
			this.teLatitude.Size = new System.Drawing.Size(125, 23);
			this.teLatitude.TabIndex = 3;
			this.lcLatitudeTitle.Location = new System.Drawing.Point(3, 6);
			this.lcLatitudeTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcLatitudeTitle.Name = "lcLatitudeTitle";
			this.lcLatitudeTitle.Size = new System.Drawing.Size(39, 13);
			this.lcLatitudeTitle.TabIndex = 0;
			this.lcLatitudeTitle.Text = "Latitude";
			this.teLongitude.Location = new System.Drawing.Point(81, 32);
			this.teLongitude.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.teLongitude.Name = "teLongitude";
			this.teLongitude.Properties.AutoHeight = false;
			this.teLongitude.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
			this.teLongitude.Properties.Mask.EditMask = "-{0,1}\\d{0,3}[,|.]{0,1}\\d{0,20}";
			this.teLongitude.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
			this.teLongitude.Properties.Mask.ShowPlaceHolders = false;
			this.teLongitude.Size = new System.Drawing.Size(125, 23);
			this.teLongitude.TabIndex = 5;
			this.lcLongitudeTitle.Location = new System.Drawing.Point(3, 37);
			this.lcLongitudeTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcLongitudeTitle.Name = "lcLongitudeTitle";
			this.lcLongitudeTitle.Size = new System.Drawing.Size(47, 13);
			this.lcLongitudeTitle.TabIndex = 1;
			this.lcLongitudeTitle.Text = "Longitude";
			this.sbGenerateRandomGps.Location = new System.Drawing.Point(210, 32);
			this.sbGenerateRandomGps.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbGenerateRandomGps.Name = "sbGenerateRandomGps";
			this.sbGenerateRandomGps.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbGenerateRandomGps.Size = new System.Drawing.Size(69, 23);
			this.sbGenerateRandomGps.TabIndex = 6;
			this.sbGenerateRandomGps.Text = "Random";
			this.sbGenerateRandomGps.Click += new System.EventHandler(sbGenerateRandomGps_Click);
			this.sbApplyGps.Location = new System.Drawing.Point(357, 32);
			this.sbApplyGps.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbApplyGps.Name = "sbApplyGps";
			this.sbApplyGps.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbApplyGps.Size = new System.Drawing.Size(69, 23);
			this.sbApplyGps.TabIndex = 7;
			this.sbApplyGps.Text = "Apply";
			this.sbApplyGps.Click += new System.EventHandler(sbApplyGps_Click);
			this.sbReadProperty.Location = new System.Drawing.Point(284, 32);
			this.sbReadProperty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbReadProperty.Name = "sbReadProperty";
			this.sbReadProperty.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbReadProperty.Size = new System.Drawing.Size(69, 23);
			this.sbReadProperty.TabIndex = 10;
			this.sbReadProperty.Text = "Read";
			this.sbReadProperty.Visible = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbReadProperty);
			base.Controls.Add(this.lcLongitudeTitle);
			base.Controls.Add(this.lcLatitudeTitle);
			base.Controls.Add(this.teLongitude);
			base.Controls.Add(this.teLatitude);
			base.Controls.Add(this.sbGenerateRandomGps);
			base.Controls.Add(this.sbApplyGps);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "AnyVMGpsControl";
			base.Size = new System.Drawing.Size(431, 60);
			((System.ComponentModel.ISupportInitialize)this.teLatitude.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.teLongitude.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private TextEdit teLatitude;

		private LabelControl lcLatitudeTitle;

		private TextEdit teLongitude;

		private LabelControl lcLongitudeTitle;

		private CustomSimpleButton sbApplyGps;

		private CustomSimpleButton sbGenerateRandomGps;

		private CustomSimpleButton sbReadProperty;
	}
}
