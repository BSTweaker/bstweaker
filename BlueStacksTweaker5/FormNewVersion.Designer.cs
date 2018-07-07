using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BlueStacksTweaker5.Properties;

namespace BlueStacksTweaker5
{
	partial class FormNewVersion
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
			this.labelNewVersion = new System.Windows.Forms.Label();
			this.buttonClose = new System.Windows.Forms.Button();
			this.buttonGoTo = new System.Windows.Forms.Button();
			base.SuspendLayout();
			this.labelNewVersion.AutoSize = true;
			this.labelNewVersion.Location = new System.Drawing.Point(88, 33);
			this.labelNewVersion.Name = "labelNewVersion";
			this.labelNewVersion.Size = new System.Drawing.Size(96, 13);
			this.labelNewVersion.TabIndex = 0;
			this.labelNewVersion.Text = "New version found";
			this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.buttonClose.Image = BlueStacksTweaker5.Properties.Resources.Cancel;
			this.buttonClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.buttonClose.Location = new System.Drawing.Point(197, 91);
			this.buttonClose.Name = "buttonClose";
			this.buttonClose.Size = new System.Drawing.Size(75, 50);
			this.buttonClose.TabIndex = 1;
			this.buttonClose.Text = "Close";
			this.buttonClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.buttonClose.UseVisualStyleBackColor = true;
			this.buttonGoTo.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.buttonGoTo.Image = BlueStacksTweaker5.Properties.Resources.Up;
			this.buttonGoTo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.buttonGoTo.Location = new System.Drawing.Point(12, 91);
			this.buttonGoTo.Name = "buttonGoTo";
			this.buttonGoTo.Size = new System.Drawing.Size(75, 50);
			this.buttonGoTo.TabIndex = 1;
			this.buttonGoTo.Text = "Go To";
			this.buttonGoTo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.buttonGoTo.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(284, 162);
			base.Controls.Add(this.buttonGoTo);
			base.Controls.Add(this.buttonClose);
			base.Controls.Add(this.labelNewVersion);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FormNewVersion";
			base.ShowIcon = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "BSTweaker. New version";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		public Label labelNewVersion;

		public Button buttonClose;

		public Button buttonGoTo;
	}
}
