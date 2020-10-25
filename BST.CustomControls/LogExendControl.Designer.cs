using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	partial class LogExendControl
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
			this.lbLog = new DevExpress.XtraEditors.ListBoxControl();
			this.teFilter = new DevExpress.XtraEditors.TextEdit();
			this.teHttpRequest = new DevExpress.XtraEditors.TextEdit();
			this.lcHttpRequest = new DevExpress.XtraEditors.LabelControl();
			this.sbSendHttpRequest = new CustomControls.CustomSimpleButton();
			this.sbOpenTerminal = new CustomControls.CustomSimpleButton();
			this.sbOpenLocalSettingsFolder = new CustomControls.CustomSimpleButton();
			this.sbOpenLogFile = new CustomControls.CustomSimpleButton();
			((System.ComponentModel.ISupportInitialize)this.lbLog).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.teFilter.Properties).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.teHttpRequest.Properties).BeginInit();
			base.SuspendLayout();
			this.lbLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lbLog.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
			this.lbLog.Appearance.Options.UseFont = true;
			this.lbLog.Location = new System.Drawing.Point(3, 3);
			this.lbLog.Name = "lbLog";
			this.lbLog.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			this.lbLog.Size = new System.Drawing.Size(419, 42);
			this.lbLog.TabIndex = 0;
			this.teFilter.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.teFilter.Location = new System.Drawing.Point(310, 84);
			this.teFilter.Name = "teFilter";
			this.teFilter.Properties.AutoHeight = false;
			this.teFilter.Properties.NullValuePrompt = "filter";
			this.teFilter.Size = new System.Drawing.Size(111, 26);
			this.teFilter.TabIndex = 1;
			this.teHttpRequest.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.teHttpRequest.Location = new System.Drawing.Point(54, 52);
			this.teHttpRequest.Name = "teHttpRequest";
			this.teHttpRequest.Properties.AutoHeight = false;
			this.teHttpRequest.Size = new System.Drawing.Size(284, 26);
			this.teHttpRequest.TabIndex = 5;
			this.teHttpRequest.ToolTip = "Direct request";
			this.lcHttpRequest.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.lcHttpRequest.Location = new System.Drawing.Point(5, 58);
			this.lcHttpRequest.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcHttpRequest.Name = "lcHttpRequest";
			this.lcHttpRequest.Size = new System.Drawing.Size(44, 13);
			this.lcHttpRequest.TabIndex = 6;
			this.lcHttpRequest.Text = "Request:";
			this.lcHttpRequest.ToolTip = "Direct request";
			this.sbSendHttpRequest.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.sbSendHttpRequest.Location = new System.Drawing.Point(343, 52);
			this.sbSendHttpRequest.Name = "sbSendHttpRequest";
			this.sbSendHttpRequest.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbSendHttpRequest.Size = new System.Drawing.Size(79, 26);
			this.sbSendHttpRequest.TabIndex = 7;
			this.sbSendHttpRequest.Text = "Send";
			this.sbSendHttpRequest.Click += new System.EventHandler(sbSendRequest_Click);
			this.sbOpenTerminal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbOpenTerminal.DotColor = System.Drawing.Color.Lime;
			this.sbOpenTerminal.Location = new System.Drawing.Point(226, 84);
			this.sbOpenTerminal.Name = "sbOpenTerminal";
			this.sbOpenTerminal.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbOpenTerminal.Size = new System.Drawing.Size(79, 26);
			this.sbOpenTerminal.TabIndex = 4;
			this.sbOpenTerminal.Text = "Terminal";
			this.sbOpenTerminal.Click += new System.EventHandler(sbOpenShell_Click);
			this.sbOpenLocalSettingsFolder.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbOpenLocalSettingsFolder.Location = new System.Drawing.Point(128, 84);
			this.sbOpenLocalSettingsFolder.Name = "sbOpenLocalSettingsFolder";
			this.sbOpenLocalSettingsFolder.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbOpenLocalSettingsFolder.Size = new System.Drawing.Size(93, 26);
			this.sbOpenLocalSettingsFolder.TabIndex = 3;
			this.sbOpenLocalSettingsFolder.Text = "Open folder";
			this.sbOpenLocalSettingsFolder.Click += new System.EventHandler(sbOpenLogFolder_Click);
			this.sbOpenLogFile.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.sbOpenLogFile.Location = new System.Drawing.Point(3, 84);
			this.sbOpenLogFile.Name = "sbOpenLogFile";
			this.sbOpenLogFile.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbOpenLogFile.Size = new System.Drawing.Size(120, 26);
			this.sbOpenLogFile.TabIndex = 2;
			this.sbOpenLogFile.Text = "Open debug log";
			this.sbOpenLogFile.Click += new System.EventHandler(sbOpenLogFile_Click);
			base.Appearance.BackColor = System.Drawing.Color.Transparent;
			base.Appearance.Options.UseBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbSendHttpRequest);
			base.Controls.Add(this.lcHttpRequest);
			base.Controls.Add(this.teHttpRequest);
			base.Controls.Add(this.sbOpenTerminal);
			base.Controls.Add(this.sbOpenLocalSettingsFolder);
			base.Controls.Add(this.sbOpenLogFile);
			base.Controls.Add(this.teFilter);
			base.Controls.Add(this.lbLog);
			base.Name = "LogExendControl";
			base.Size = new System.Drawing.Size(425, 114);
			((System.ComponentModel.ISupportInitialize)this.lbLog).EndInit();
			((System.ComponentModel.ISupportInitialize)this.teFilter.Properties).EndInit();
			((System.ComponentModel.ISupportInitialize)this.teHttpRequest.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private TextEdit teFilter;

		private CustomSimpleButton sbOpenLogFile;

		public ListBoxControl lbLog;

		private CustomSimpleButton sbOpenLocalSettingsFolder;

		private CustomSimpleButton sbOpenTerminal;

		private TextEdit teHttpRequest;

		private LabelControl lcHttpRequest;

		private CustomSimpleButton sbSendHttpRequest;
	}
}
