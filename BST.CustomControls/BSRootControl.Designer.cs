using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;
using Engine.Sub;
using VirtualMachines;

namespace CustomControls
{
	partial class BSRootControl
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
			this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
			this.pRootAuto = new DevExpress.XtraEditors.PanelControl();
			this.sbRootAutoOff = new CustomControls.CustomSimpleButton();
			this.sbRootAutoOn = new CustomControls.CustomSimpleButton();
			this.pRootManual = new DevExpress.XtraEditors.PanelControl();
			this.lcRootHyperVAttention = new System.Windows.Forms.Label();
			this.sbRootUnlock = new CustomControls.CustomSimpleButton();
			this.sbRootUnPatch = new CustomControls.CustomSimpleButton();
			this.sbUpdateSuperSu = new CustomControls.CustomSimpleButton();
			this.sbInstallSuperSu = new CustomControls.CustomSimpleButton();
			this.sbRootPatch = new CustomControls.CustomSimpleButton();
			this.sbRootLock = new CustomControls.CustomSimpleButton();
			this.rgRootSelector = new DevExpress.XtraEditors.RadioGroup();
			this.tlpRoot.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pRootAuto).BeginInit();
			this.pRootAuto.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pRootManual).BeginInit();
			this.pRootManual.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.rgRootSelector.Properties).BeginInit();
			base.SuspendLayout();
			this.tlpRoot.BackColor = System.Drawing.Color.Transparent;
			this.tlpRoot.ColumnCount = 1;
			this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
			this.tlpRoot.Controls.Add(this.pRootAuto, 0, 2);
			this.tlpRoot.Controls.Add(this.pRootManual, 0, 1);
			this.tlpRoot.Controls.Add(this.rgRootSelector, 0, 0);
			this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpRoot.Location = new System.Drawing.Point(0, 0);
			this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
			this.tlpRoot.Name = "tlpRoot";
			this.tlpRoot.RowCount = 4;
			this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tlpRoot.Size = new System.Drawing.Size(366, 209);
			this.tlpRoot.TabIndex = 7;
			this.pRootAuto.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.pRootAuto.Appearance.Options.UseBackColor = true;
			this.pRootAuto.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.pRootAuto.Controls.Add(this.sbRootAutoOff);
			this.pRootAuto.Controls.Add(this.sbRootAutoOn);
			this.pRootAuto.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pRootAuto.Location = new System.Drawing.Point(0, 129);
			this.pRootAuto.Margin = new System.Windows.Forms.Padding(0);
			this.pRootAuto.Name = "pRootAuto";
			this.pRootAuto.Size = new System.Drawing.Size(366, 60);
			this.pRootAuto.TabIndex = 1;
			this.sbRootAutoOff.Location = new System.Drawing.Point(0, 26);
			this.sbRootAutoOff.Name = "sbRootAutoOff";
			this.sbRootAutoOff.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbRootAutoOff.Size = new System.Drawing.Size(75, 23);
			this.sbRootAutoOff.TabIndex = 1;
			this.sbRootAutoOff.Text = "Root Off";
			this.sbRootAutoOff.Click += new System.EventHandler(sbRootAutoOff_Click);
			this.sbRootAutoOn.Location = new System.Drawing.Point(0, 0);
			this.sbRootAutoOn.Name = "sbRootAutoOn";
			this.sbRootAutoOn.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbRootAutoOn.Size = new System.Drawing.Size(75, 23);
			this.sbRootAutoOn.TabIndex = 0;
			this.sbRootAutoOn.Text = "Root On";
			this.sbRootAutoOn.Click += new System.EventHandler(sbRootAutoOn_Click);
			this.pRootManual.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.pRootManual.Appearance.Options.UseBackColor = true;
			this.pRootManual.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.pRootManual.Controls.Add(this.lcRootHyperVAttention);
			this.pRootManual.Controls.Add(this.sbRootUnlock);
			this.pRootManual.Controls.Add(this.sbRootUnPatch);
			this.pRootManual.Controls.Add(this.sbUpdateSuperSu);
			this.pRootManual.Controls.Add(this.sbInstallSuperSu);
			this.pRootManual.Controls.Add(this.sbRootPatch);
			this.pRootManual.Controls.Add(this.sbRootLock);
			this.pRootManual.Location = new System.Drawing.Point(0, 28);
			this.pRootManual.Margin = new System.Windows.Forms.Padding(0);
			this.pRootManual.Name = "pRootManual";
			this.pRootManual.Size = new System.Drawing.Size(366, 101);
			this.pRootManual.TabIndex = 0;
			this.lcRootHyperVAttention.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.lcRootHyperVAttention.Location = new System.Drawing.Point(3, 53);
			this.lcRootHyperVAttention.Name = "lcRootHyperVAttention";
			this.lcRootHyperVAttention.Size = new System.Drawing.Size(360, 45);
			this.lcRootHyperVAttention.TabIndex = 6;
			this.lcRootHyperVAttention.Text = "You should use modified HD-Player.exe for additional instances";
			this.lcRootHyperVAttention.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lcRootHyperVAttention.Visible = false;
			this.sbRootUnlock.DotColor = System.Drawing.Color.Red;
			this.sbRootUnlock.Location = new System.Drawing.Point(0, 26);
			this.sbRootUnlock.Name = "sbRootUnlock";
			this.sbRootUnlock.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbRootUnlock.Size = new System.Drawing.Size(75, 23);
			this.sbRootUnlock.TabIndex = 1;
			this.sbRootUnlock.Text = "Unlock";
			this.sbRootUnlock.Click += new System.EventHandler(sbRootUnlock_Click);
			this.sbRootUnPatch.DotColor = System.Drawing.Color.Lime;
			this.sbRootUnPatch.Location = new System.Drawing.Point(80, 26);
			this.sbRootUnPatch.Name = "sbRootUnPatch";
			this.sbRootUnPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbRootUnPatch.Size = new System.Drawing.Size(75, 23);
			this.sbRootUnPatch.TabIndex = 3;
			this.sbRootUnPatch.Text = "UnPatch";
			this.sbRootUnPatch.Click += new System.EventHandler(sbUnPatch_Click);
			this.sbUpdateSuperSu.DotColor = System.Drawing.Color.Lime;
			this.sbUpdateSuperSu.Location = new System.Drawing.Point(159, 26);
			this.sbUpdateSuperSu.Name = "sbUpdateSuperSu";
			this.sbUpdateSuperSu.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbUpdateSuperSu.Size = new System.Drawing.Size(136, 23);
			this.sbUpdateSuperSu.TabIndex = 5;
			this.sbUpdateSuperSu.Text = "Update Su binary";
			this.sbUpdateSuperSu.Click += new System.EventHandler(sbUpdateSuperSu_Click);
			this.sbInstallSuperSu.DotColor = System.Drawing.Color.Lime;
			this.sbInstallSuperSu.Location = new System.Drawing.Point(159, 0);
			this.sbInstallSuperSu.Name = "sbInstallSuperSu";
			this.sbInstallSuperSu.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbInstallSuperSu.Size = new System.Drawing.Size(136, 23);
			this.sbInstallSuperSu.TabIndex = 4;
			this.sbInstallSuperSu.Text = "Install SuperSu";
			this.sbInstallSuperSu.Click += new System.EventHandler(sbInstallSuperSu_Click);
			this.sbRootPatch.DotColor = System.Drawing.Color.Lime;
			this.sbRootPatch.Location = new System.Drawing.Point(80, 0);
			this.sbRootPatch.Name = "sbRootPatch";
			this.sbRootPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbRootPatch.Size = new System.Drawing.Size(75, 23);
			this.sbRootPatch.TabIndex = 2;
			this.sbRootPatch.Text = "Patch";
			this.sbRootPatch.Click += new System.EventHandler(sbPatch_Click);
			this.sbRootLock.DotColor = System.Drawing.Color.Red;
			this.sbRootLock.Location = new System.Drawing.Point(0, 0);
			this.sbRootLock.Name = "sbRootLock";
			this.sbRootLock.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbRootLock.Size = new System.Drawing.Size(75, 23);
			this.sbRootLock.TabIndex = 0;
			this.sbRootLock.Text = "Lock";
			this.sbRootLock.Click += new System.EventHandler(sbRootLock_Click);
			this.rgRootSelector.Dock = System.Windows.Forms.DockStyle.Fill;
			this.rgRootSelector.EditValue = "Manually";
			this.rgRootSelector.Location = new System.Drawing.Point(0, 0);
			this.rgRootSelector.Margin = new System.Windows.Forms.Padding(0);
			this.rgRootSelector.Name = "rgRootSelector";
			this.rgRootSelector.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.rgRootSelector.Properties.Appearance.Options.UseBackColor = true;
			this.rgRootSelector.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.rgRootSelector.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[2]
			{
				new DevExpress.XtraEditors.Controls.RadioGroupItem("Auto", "Auto"),
				new DevExpress.XtraEditors.Controls.RadioGroupItem("Manually", "Manual")
			});
			this.rgRootSelector.Size = new System.Drawing.Size(366, 28);
			this.rgRootSelector.TabIndex = 1;
			base.Appearance.BackColor = System.Drawing.Color.Transparent;
			base.Appearance.Options.UseBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			base.Controls.Add(this.tlpRoot);
			base.Name = "BSRootControl";
			base.Size = new System.Drawing.Size(366, 209);
			this.tlpRoot.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pRootAuto).EndInit();
			this.pRootAuto.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pRootManual).EndInit();
			this.pRootManual.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.rgRootSelector.Properties).EndInit();
			base.ResumeLayout(false);
		}

		private PanelControl pRootManual;

		private PanelControl pRootAuto;

		private RadioGroup rgRootSelector;

		private TableLayoutPanel tlpRoot;

		private CustomSimpleButton sbRootLock;

		private CustomSimpleButton sbRootUnlock;

		private CustomSimpleButton sbRootAutoOff;

		private CustomSimpleButton sbRootAutoOn;

		private CustomSimpleButton sbRootUnPatch;

		private CustomSimpleButton sbRootPatch;

		private CustomSimpleButton sbUpdateSuperSu;

		private CustomSimpleButton sbInstallSuperSu;

		private Label lcRootHyperVAttention;
	}
}
