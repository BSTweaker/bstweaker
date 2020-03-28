using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using Engine;
using Engine.Sub;
using Helpers;
using VirtualMachines;

namespace CustomControls
{
	partial class AnyVMPhoneControl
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
			this.lcPhoneBrandTitle = new DevExpress.XtraEditors.LabelControl();
			this.tePhoneBrand = new DevExpress.XtraEditors.TextEdit();
			this.lcPhoneManufacturerTitle = new DevExpress.XtraEditors.LabelControl();
			this.tePhoneManufacturer = new DevExpress.XtraEditors.TextEdit();
			this.lcPhoneModelTitle = new DevExpress.XtraEditors.LabelControl();
			this.tePhoneModel = new DevExpress.XtraEditors.TextEdit();
			this.lcPhoneDeviceTitle = new DevExpress.XtraEditors.LabelControl();
			this.luePhoneModel = new DevExpress.XtraEditors.LookUpEdit();
			this.lcPhoneCountryTitle = new DevExpress.XtraEditors.LabelControl();
			this.luePhoneCountry = new DevExpress.XtraEditors.LookUpEdit();
			this.lcPhoneOperatorTitle = new DevExpress.XtraEditors.LabelControl();
			this.luePhoneOperator = new DevExpress.XtraEditors.LookUpEdit();
			this.lcPhoneNumberTitle = new DevExpress.XtraEditors.LabelControl();
			this.tePhoneNumber = new DevExpress.XtraEditors.TextEdit();
			this.pPhoneNum = new System.Windows.Forms.Panel();
			this.sbGenerateRandomPhoneNumber = new CustomControls.CustomSimpleButton();
			this.sbApply = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.tePhoneBrand.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.tePhoneManufacturer.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.tePhoneModel.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.luePhoneModel.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.luePhoneCountry.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.luePhoneOperator.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.tePhoneNumber.Properties).BeginInit();
			this.pPhoneNum.SuspendLayout();
			base.SuspendLayout();
			this.lcPhoneBrandTitle.Location = new System.Drawing.Point(289, 9);
			this.lcPhoneBrandTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPhoneBrandTitle.Name = "lcPhoneBrandTitle";
			this.lcPhoneBrandTitle.Size = new System.Drawing.Size(33, 16);
			this.lcPhoneBrandTitle.TabIndex = 8;
			this.lcPhoneBrandTitle.Text = "Brand";
			this.tePhoneBrand.Location = new System.Drawing.Point(387, 2);
			this.tePhoneBrand.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.tePhoneBrand.Name = "tePhoneBrand";
			this.tePhoneBrand.Properties.AutoHeight = false;
			this.tePhoneBrand.Size = new System.Drawing.Size(114, 28);
			this.tePhoneBrand.TabIndex = 10;
			this.lcPhoneManufacturerTitle.Location = new System.Drawing.Point(289, 43);
			this.lcPhoneManufacturerTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPhoneManufacturerTitle.Name = "lcPhoneManufacturerTitle";
			this.lcPhoneManufacturerTitle.Size = new System.Drawing.Size(76, 16);
			this.lcPhoneManufacturerTitle.TabIndex = 13;
			this.lcPhoneManufacturerTitle.Text = "Manufacturer";
			this.tePhoneManufacturer.Location = new System.Drawing.Point(387, 37);
			this.tePhoneManufacturer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.tePhoneManufacturer.Name = "tePhoneManufacturer";
			this.tePhoneManufacturer.Properties.AutoHeight = false;
			this.tePhoneManufacturer.Size = new System.Drawing.Size(114, 28);
			this.tePhoneManufacturer.TabIndex = 14;
			this.lcPhoneModelTitle.Location = new System.Drawing.Point(289, 78);
			this.lcPhoneModelTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPhoneModelTitle.Name = "lcPhoneModelTitle";
			this.lcPhoneModelTitle.Size = new System.Drawing.Size(34, 16);
			this.lcPhoneModelTitle.TabIndex = 15;
			this.lcPhoneModelTitle.Text = "Model";
			this.tePhoneModel.Location = new System.Drawing.Point(387, 71);
			this.tePhoneModel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.tePhoneModel.Name = "tePhoneModel";
			this.tePhoneModel.Properties.AutoHeight = false;
			this.tePhoneModel.Size = new System.Drawing.Size(114, 28);
			this.tePhoneModel.TabIndex = 16;
			this.lcPhoneDeviceTitle.Location = new System.Drawing.Point(3, 9);
			this.lcPhoneDeviceTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPhoneDeviceTitle.Name = "lcPhoneDeviceTitle";
			this.lcPhoneDeviceTitle.Size = new System.Drawing.Size(37, 16);
			this.lcPhoneDeviceTitle.TabIndex = 18;
			this.lcPhoneDeviceTitle.Text = "Device";
			this.luePhoneModel.Location = new System.Drawing.Point(112, 2);
			this.luePhoneModel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.luePhoneModel.Name = "luePhoneModel";
			this.luePhoneModel.Properties.AllowFocused = false;
			this.luePhoneModel.Properties.AutoHeight = false;
			this.luePhoneModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.luePhoneModel.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[1]
			{
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PhoneName", "Name")
			});
			this.luePhoneModel.Properties.ShowHeader = false;
			this.luePhoneModel.Size = new System.Drawing.Size(171, 28);
			this.luePhoneModel.TabIndex = 17;
			this.lcPhoneCountryTitle.Location = new System.Drawing.Point(3, 43);
			this.lcPhoneCountryTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPhoneCountryTitle.Name = "lcPhoneCountryTitle";
			this.lcPhoneCountryTitle.Size = new System.Drawing.Size(44, 16);
			this.lcPhoneCountryTitle.TabIndex = 20;
			this.lcPhoneCountryTitle.Text = "Country";
			this.luePhoneCountry.Location = new System.Drawing.Point(112, 37);
			this.luePhoneCountry.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.luePhoneCountry.Name = "luePhoneCountry";
			this.luePhoneCountry.Properties.AllowFocused = false;
			this.luePhoneCountry.Properties.AutoHeight = false;
			this.luePhoneCountry.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.luePhoneCountry.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[1]
			{
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CountryName", "Name")
			});
			this.luePhoneCountry.Properties.ShowHeader = false;
			this.luePhoneCountry.Size = new System.Drawing.Size(171, 28);
			this.luePhoneCountry.TabIndex = 19;
			this.lcPhoneOperatorTitle.Location = new System.Drawing.Point(3, 78);
			this.lcPhoneOperatorTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPhoneOperatorTitle.Name = "lcPhoneOperatorTitle";
			this.lcPhoneOperatorTitle.Size = new System.Drawing.Size(51, 16);
			this.lcPhoneOperatorTitle.TabIndex = 22;
			this.lcPhoneOperatorTitle.Text = "Operator";
			this.luePhoneOperator.Location = new System.Drawing.Point(112, 71);
			this.luePhoneOperator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.luePhoneOperator.Name = "luePhoneOperator";
			this.luePhoneOperator.Properties.AllowFocused = false;
			this.luePhoneOperator.Properties.AutoHeight = false;
			this.luePhoneOperator.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[1]
			{
				new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
			});
			this.luePhoneOperator.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[1]
			{
				new DevExpress.XtraEditors.Controls.LookUpColumnInfo("OperatorName", "Name")
			});
			this.luePhoneOperator.Properties.ShowHeader = false;
			this.luePhoneOperator.Size = new System.Drawing.Size(171, 28);
			this.luePhoneOperator.TabIndex = 21;
			this.lcPhoneNumberTitle.Location = new System.Drawing.Point(3, 6);
			this.lcPhoneNumberTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPhoneNumberTitle.Name = "lcPhoneNumberTitle";
			this.lcPhoneNumberTitle.Size = new System.Drawing.Size(84, 16);
			this.lcPhoneNumberTitle.TabIndex = 23;
			this.lcPhoneNumberTitle.Text = "Phone Number";
			this.tePhoneNumber.Location = new System.Drawing.Point(112, 0);
			this.tePhoneNumber.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.tePhoneNumber.Name = "tePhoneNumber";
			this.tePhoneNumber.Properties.AutoHeight = false;
			this.tePhoneNumber.Properties.Mask.EditMask = "\\d*";
			this.tePhoneNumber.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
			this.tePhoneNumber.Properties.MaxLength = 11;
			this.tePhoneNumber.Size = new System.Drawing.Size(171, 28);
			this.tePhoneNumber.TabIndex = 24;
			this.pPhoneNum.BackColor = System.Drawing.Color.Transparent;
			this.pPhoneNum.Controls.Add(this.sbGenerateRandomPhoneNumber);
			this.pPhoneNum.Controls.Add(this.lcPhoneNumberTitle);
			this.pPhoneNum.Controls.Add(this.tePhoneNumber);
			this.pPhoneNum.Location = new System.Drawing.Point(0, 114);
			this.pPhoneNum.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.pPhoneNum.Name = "pPhoneNum";
			this.pPhoneNum.Size = new System.Drawing.Size(378, 28);
			this.pPhoneNum.TabIndex = 26;
			this.sbGenerateRandomPhoneNumber.Location = new System.Drawing.Point(289, 0);
			this.sbGenerateRandomPhoneNumber.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbGenerateRandomPhoneNumber.Name = "sbGenerateRandomPhoneNumber";
			this.sbGenerateRandomPhoneNumber.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbGenerateRandomPhoneNumber.Size = new System.Drawing.Size(86, 28);
			this.sbGenerateRandomPhoneNumber.TabIndex = 12;
			this.sbGenerateRandomPhoneNumber.Text = "Random";
			this.sbGenerateRandomPhoneNumber.Click += new System.EventHandler(sbRandomPhone_Click);
			this.sbApply.Location = new System.Drawing.Point(387, 114);
			this.sbApply.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbApply.Name = "sbApply";
			this.sbApply.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbApply.Size = new System.Drawing.Size(114, 28);
			this.sbApply.TabIndex = 12;
			this.sbApply.Text = "Apply";
			this.sbApply.Click += new System.EventHandler(sbPhoneApply_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.pPhoneNum);
			base.Controls.Add(this.lcPhoneOperatorTitle);
			base.Controls.Add(this.luePhoneOperator);
			base.Controls.Add(this.lcPhoneCountryTitle);
			base.Controls.Add(this.luePhoneCountry);
			base.Controls.Add(this.lcPhoneDeviceTitle);
			base.Controls.Add(this.luePhoneModel);
			base.Controls.Add(this.lcPhoneModelTitle);
			base.Controls.Add(this.tePhoneModel);
			base.Controls.Add(this.lcPhoneManufacturerTitle);
			base.Controls.Add(this.tePhoneManufacturer);
			base.Controls.Add(this.lcPhoneBrandTitle);
			base.Controls.Add(this.tePhoneBrand);
			base.Controls.Add(this.sbApply);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "AnyVMPhoneControl";
			base.Size = new System.Drawing.Size(505, 162);
			((System.ComponentModel.ISupportInitialize)this.tePhoneBrand.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.tePhoneManufacturer.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.tePhoneModel.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.luePhoneModel.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.luePhoneCountry.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.luePhoneOperator.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.tePhoneNumber.Properties).EndInit();
			this.pPhoneNum.ResumeLayout(false);
			this.pPhoneNum.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LabelControl lcPhoneBrandTitle;

		private TextEdit tePhoneBrand;

		private CustomSimpleButton sbApply;

		private LabelControl lcPhoneManufacturerTitle;

		private TextEdit tePhoneManufacturer;

		private LabelControl lcPhoneModelTitle;

		private TextEdit tePhoneModel;

		private LabelControl lcPhoneDeviceTitle;

		private LookUpEdit luePhoneModel;

		private LabelControl lcPhoneCountryTitle;

		private LookUpEdit luePhoneCountry;

		private LabelControl lcPhoneOperatorTitle;

		private LookUpEdit luePhoneOperator;

		private LabelControl lcPhoneNumberTitle;

		private TextEdit tePhoneNumber;

		private CustomSimpleButton sbGenerateRandomPhoneNumber;

		private Panel pPhoneNum;
	}
}
