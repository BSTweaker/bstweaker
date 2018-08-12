using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker5
{
	partial class FormProgress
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlueStacksTweaker5.FormProgress));
			this.labelTranferFile = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.buttonFCCancelCopy = new System.Windows.Forms.Button();
			this.customProgressBarTotal = new BlueStacksTweaker5.CustomProgressBar();
			this.customProgressBarTransfer = new BlueStacksTweaker5.CustomProgressBar();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.labelTranferFile.AutoSize = true;
			this.labelTranferFile.Location = new System.Drawing.Point(3, 10);
			this.labelTranferFile.Name = "labelTranferFile";
			this.labelTranferFile.Size = new System.Drawing.Size(25, 13);
			this.labelTranferFile.TabIndex = 1;
			this.labelTranferFile.Text = "Info";
			this.panel1.Controls.Add(this.labelTranferFile);
			this.panel1.Location = new System.Drawing.Point(15, 52);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(364, 33);
			this.panel1.TabIndex = 2;
			this.buttonFCCancelCopy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.buttonFCCancelCopy.Location = new System.Drawing.Point(304, 135);
			this.buttonFCCancelCopy.Name = "buttonFCCancelCopy";
			this.buttonFCCancelCopy.Size = new System.Drawing.Size(75, 23);
			this.buttonFCCancelCopy.TabIndex = 3;
			this.buttonFCCancelCopy.Text = "Cancel";
			this.buttonFCCancelCopy.UseVisualStyleBackColor = true;
			this.buttonFCCancelCopy.Click += new System.EventHandler(buttonFCCancelCopy_Click);
			this.customProgressBarTotal.CustomText = null;
			this.customProgressBarTotal.DisplayStyle = BlueStacksTweaker5.ProgressBarDisplayText.Percentage;
			this.customProgressBarTotal.Location = new System.Drawing.Point(14, 12);
			this.customProgressBarTotal.Name = "customProgressBarTotal";
			this.customProgressBarTotal.Size = new System.Drawing.Size(365, 23);
			this.customProgressBarTotal.TabIndex = 4;
			this.customProgressBarTransfer.CustomText = null;
			this.customProgressBarTransfer.DisplayStyle = BlueStacksTweaker5.ProgressBarDisplayText.Percentage;
			this.customProgressBarTransfer.Location = new System.Drawing.Point(14, 91);
			this.customProgressBarTransfer.Name = "customProgressBarTransfer";
			this.customProgressBarTransfer.Size = new System.Drawing.Size(365, 23);
			this.customProgressBarTransfer.TabIndex = 0;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.buttonFCCancelCopy;
			base.ClientSize = new System.Drawing.Size(385, 174);
			base.ControlBox = false;
			base.Controls.Add(this.customProgressBarTotal);
			base.Controls.Add(this.buttonFCCancelCopy);
			base.Controls.Add(this.customProgressBarTransfer);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "FormProgress";
			base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		internal CustomProgressBar customProgressBarTransfer;

		private Panel panel1;

		internal Label labelTranferFile;

		internal Button buttonFCCancelCopy;

		internal CustomProgressBar customProgressBarTotal;
	}
}
