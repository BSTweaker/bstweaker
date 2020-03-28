using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;

namespace CustomControls
{
	partial class BSHelpersControl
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
			this.lcPremiumTitle = new DevExpress.XtraEditors.LabelControl();
			this.lcPromoTitle = new DevExpress.XtraEditors.LabelControl();
			this.sbPremiumUnPatch = new CustomControls.CustomSimpleButton();
			this.sbPromoUnPatch = new CustomControls.CustomSimpleButton();
			this.sbPremiumPatch = new CustomControls.CustomSimpleButton();
			this.sbPromoPatch = new CustomControls.CustomSimpleButton();
			base.SuspendLayout();
			this.lcPremiumTitle.Location = new System.Drawing.Point(3, 4);
			this.lcPremiumTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPremiumTitle.Name = "lcPremiumTitle";
			this.lcPremiumTitle.Size = new System.Drawing.Size(51, 16);
			this.lcPremiumTitle.TabIndex = 0;
			this.lcPremiumTitle.Text = "Premium";
			this.lcPromoTitle.Location = new System.Drawing.Point(3, 38);
			this.lcPromoTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.lcPromoTitle.Name = "lcPromoTitle";
			this.lcPromoTitle.Size = new System.Drawing.Size(37, 16);
			this.lcPromoTitle.TabIndex = 0;
			this.lcPromoTitle.Text = "Promo";
			this.sbPremiumUnPatch.DotColor = System.Drawing.Color.Red;
			this.sbPremiumUnPatch.DotColor2 = System.Drawing.Color.Red;
			this.sbPremiumUnPatch.Location = new System.Drawing.Point(233, 0);
			this.sbPremiumUnPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbPremiumUnPatch.Name = "sbPremiumUnPatch";
			this.sbPremiumUnPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbPremiumUnPatch.Size = new System.Drawing.Size(87, 28);
			this.sbPremiumUnPatch.TabIndex = 2;
			this.sbPremiumUnPatch.Text = "UnPatch";
			this.sbPremiumUnPatch.Click += new System.EventHandler(sbPremiumUnPatch_Click);
			this.sbPromoUnPatch.DotColor = System.Drawing.Color.Red;
			this.sbPromoUnPatch.DotColor2 = System.Drawing.Color.Red;
			this.sbPromoUnPatch.Location = new System.Drawing.Point(233, 32);
			this.sbPromoUnPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbPromoUnPatch.Name = "sbPromoUnPatch";
			this.sbPromoUnPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbPromoUnPatch.Size = new System.Drawing.Size(87, 28);
			this.sbPromoUnPatch.TabIndex = 2;
			this.sbPromoUnPatch.Text = "UnPatch";
			this.sbPromoUnPatch.Click += new System.EventHandler(sbPromoUnPatch_Click);
			this.sbPremiumPatch.DotColor = System.Drawing.Color.Red;
			this.sbPremiumPatch.DotColor2 = System.Drawing.Color.Red;
			this.sbPremiumPatch.Location = new System.Drawing.Point(140, 0);
			this.sbPremiumPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbPremiumPatch.Name = "sbPremiumPatch";
			this.sbPremiumPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbPremiumPatch.Size = new System.Drawing.Size(87, 28);
			this.sbPremiumPatch.TabIndex = 1;
			this.sbPremiumPatch.Text = "Patch";
			this.sbPremiumPatch.Click += new System.EventHandler(sbPremiumPatch_Click);
			this.sbPromoPatch.DotColor = System.Drawing.Color.Red;
			this.sbPromoPatch.DotColor2 = System.Drawing.Color.Red;
			this.sbPromoPatch.Location = new System.Drawing.Point(140, 32);
			this.sbPromoPatch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.sbPromoPatch.Name = "sbPromoPatch";
			this.sbPromoPatch.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
			this.sbPromoPatch.Size = new System.Drawing.Size(87, 28);
			this.sbPromoPatch.TabIndex = 1;
			this.sbPromoPatch.Text = "Patch";
			this.sbPromoPatch.Click += new System.EventHandler(sbPromoPatch_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.sbPremiumUnPatch);
			base.Controls.Add(this.sbPromoUnPatch);
			base.Controls.Add(this.sbPremiumPatch);
			base.Controls.Add(this.lcPromoTitle);
			base.Controls.Add(this.sbPromoPatch);
			base.Controls.Add(this.lcPremiumTitle);
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "BSHelpersControl";
			base.Size = new System.Drawing.Size(344, 64);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private LabelControl lcPremiumTitle;

		private CustomSimpleButton sbPromoPatch;

		private CustomSimpleButton sbPromoUnPatch;

		private LabelControl lcPromoTitle;

		private CustomSimpleButton sbPremiumPatch;

		private CustomSimpleButton sbPremiumUnPatch;
	}
}
