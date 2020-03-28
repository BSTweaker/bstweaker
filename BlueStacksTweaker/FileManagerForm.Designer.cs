using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using CustomControls;
using CustomControls.Helpers;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using Engine;

namespace BlueStacksTweaker
{
	partial class FileManagerForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlueStacksTweaker.FileManagerForm));
			this.fileManagerControl1 = new CustomControls.FileManagerControl();
			this.barManager1 = new DevExpress.XtraBars.BarManager();
			this.bar3 = new DevExpress.XtraBars.Bar();
			this.barItemLog = new DevExpress.XtraBars.BarStaticItem();
			this.barItemSite = new DevExpress.XtraBars.BarEditItem();
			this.repoItemHyperSite = new CustomControls.CustomRepositoryItemHyperLinkEdit();
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			((System.ComponentModel.ISupportInitialize)this.barManager1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemHyperSite).BeginInit();
			base.SuspendLayout();
			this.fileManagerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.fileManagerControl1.Location = new System.Drawing.Point(3, 2);
			this.fileManagerControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.fileManagerControl1.Name = "fileManagerControl1";
			this.fileManagerControl1.Size = new System.Drawing.Size(994, 491);
			this.fileManagerControl1.TabIndex = 0;
			this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[1] { this.bar3 });
			this.barManager1.DockControls.Add(this.barDockControlTop);
			this.barManager1.DockControls.Add(this.barDockControlBottom);
			this.barManager1.DockControls.Add(this.barDockControlLeft);
			this.barManager1.DockControls.Add(this.barDockControlRight);
			this.barManager1.Form = this;
			this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[2] { this.barItemLog, this.barItemSite });
			this.barManager1.MaxItemId = 3;
			this.barManager1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[1] { this.repoItemHyperSite });
			this.barManager1.StatusBar = this.bar3;
			this.bar3.BarName = "Строка состояния";
			this.bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
			this.bar3.DockCol = 0;
			this.bar3.DockRow = 0;
			this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
			this.bar3.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[2]
			{
				new DevExpress.XtraBars.LinkPersistInfo(this.barItemLog),
				new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.Width, this.barItemSite, "", false, true, true, 134)
			});
			this.bar3.OptionsBar.AllowQuickCustomization = false;
			this.bar3.OptionsBar.DrawDragBorder = false;
			this.bar3.OptionsBar.UseWholeRow = true;
			this.bar3.Text = "Строка состояния";
			this.barItemLog.AutoSize = DevExpress.XtraBars.BarStaticItemSize.Spring;
			this.barItemLog.Border = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.barItemLog.Id = 0;
			this.barItemLog.ItemAppearance.Normal.Options.UseTextOptions = true;
			this.barItemLog.ItemAppearance.Normal.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
			this.barItemLog.Name = "barItemLog";
			this.barItemSite.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
			this.barItemSite.ContentHorizontalAlignment = DevExpress.XtraBars.BarItemContentAlignment.Far;
			this.barItemSite.Edit = this.repoItemHyperSite;
			this.barItemSite.EditValue = "www.bstweaker.tk";
			this.barItemSite.Id = 2;
			this.barItemSite.Name = "barItemSite";
			this.barItemSite.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(barItemSite_ItemClick);
			this.repoItemHyperSite.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.repoItemHyperSite.Appearance.Options.UseBackColor = true;
			this.repoItemHyperSite.Appearance.Options.UseFont = true;
			this.repoItemHyperSite.Appearance.Options.UseTextOptions = true;
			this.repoItemHyperSite.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.repoItemHyperSite.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.repoItemHyperSite.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.repoItemHyperSite.Name = "repoItemHyperSite";
			this.barDockControlTop.CausesValidation = false;
			this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControlTop.Location = new System.Drawing.Point(3, 2);
			this.barDockControlTop.Manager = this.barManager1;
			this.barDockControlTop.Size = new System.Drawing.Size(994, 0);
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(3, 493);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Size = new System.Drawing.Size(994, 25);
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(3, 2);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 491);
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(997, 2);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Size = new System.Drawing.Size(0, 491);
			base.Appearance.Options.UseFont = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(1000, 520);
			base.Controls.Add(this.fileManagerControl1);
			base.Controls.Add(this.barDockControlLeft);
			base.Controls.Add(this.barDockControlRight);
			base.Controls.Add(this.barDockControlBottom);
			base.Controls.Add(this.barDockControlTop);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			base.Name = "FileManagerForm";
			base.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Text = "File Manager";
			((System.ComponentModel.ISupportInitialize)this.barManager1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.repoItemHyperSite).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private FileManagerControl fileManagerControl1;

		private BarManager barManager1;

		private Bar bar3;

		private BarStaticItem barItemLog;

		private BarDockControl barDockControlTop;

		private BarDockControl barDockControlBottom;

		private BarDockControl barDockControlLeft;

		private BarDockControl barDockControlRight;

		private BarEditItem barItemSite;

		private CustomRepositoryItemHyperLinkEdit repoItemHyperSite;
	}
}
