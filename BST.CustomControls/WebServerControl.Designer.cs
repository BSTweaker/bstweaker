using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;

namespace CustomControls
{
	partial class WebServerControl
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
			this.hyperlcWebServer = new DevExpress.XtraEditors.HyperlinkLabelControl();
			this.sbWebServerStart = new CustomControls.CustomSimpleButton();
			base.SuspendLayout();
			this.hyperlcWebServer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.hyperlcWebServer.Appearance.Options.UseTextOptions = true;
			this.hyperlcWebServer.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
			this.hyperlcWebServer.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
			this.hyperlcWebServer.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
			this.hyperlcWebServer.Location = new System.Drawing.Point(0, 30);
			this.hyperlcWebServer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.hyperlcWebServer.Name = "hyperlcWebServer";
			this.hyperlcWebServer.Size = new System.Drawing.Size(209, 25);
			this.hyperlcWebServer.TabIndex = 2;
			this.hyperlcWebServer.Text = "http://localhost:8888/api/Android/";
			this.hyperlcWebServer.HyperlinkClick += new DevExpress.Utils.HyperlinkClickEventHandler(hyperlcWebServer_HyperlinkClick_1);
			this.sbWebServerStart.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.sbWebServerStart.Location = new System.Drawing.Point(0, 0);
			this.sbWebServerStart.Margin = new System.Windows.Forms.Padding(0);
			this.sbWebServerStart.Name = "sbWebServerStart";
			this.sbWebServerStart.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbWebServerStart.Size = new System.Drawing.Size(209, 28);
			this.sbWebServerStart.TabIndex = 0;
			this.sbWebServerStart.Text = "Start HTTP Server ";
			this.sbWebServerStart.Click += new System.EventHandler(sbStartWebServer);
			base.Appearance.BackColor = System.Drawing.Color.Transparent;
			base.Appearance.Options.UseBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.hyperlcWebServer);
			base.Controls.Add(this.sbWebServerStart);
			base.Margin = new System.Windows.Forms.Padding(0);
			base.Name = "WebServerControl";
			base.Size = new System.Drawing.Size(209, 54);
			base.ResumeLayout(false);
		}

		private HyperlinkLabelControl hyperlcWebServer;

		private CustomSimpleButton sbWebServerStart;
	}
}
