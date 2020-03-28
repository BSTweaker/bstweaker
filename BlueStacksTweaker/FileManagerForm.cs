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
	public partial class FileManagerForm : XtraForm, ILanguage
	{
		public FileManagerForm()
		{
			InitializeComponent();
			LanguageHelper.Instance.Refresh(this);
			new LogSimpleHelper(barItemLog);
			barManager1.HighlightedLinkChanged += (object o, HighlightedLinkChangedEventArgs e) =>
			{
				repoItemHyperSite.Appearance.ForeColor = (((e.Link as BarEditItemLink)?.Edit.Name == "repoItemHyperSite") ? CommonColors.GetSystemColor(CommonColors.HighlightText) : EditorsSkins.GetSkin(base.LookAndFeel.ActiveLookAndFeel).Colors.GetColor(EditorsSkins.SkinHyperlinkTextColor));
			};
			Color myBackColor = ThemeSource.Instance.MyBackColor;
			if (base.Controls.Find("filePanelControl1", true).FirstOrDefault() is FilePanelControl filePanelControl)
			{
				filePanelControl.gridView1.Appearance.Row.BackColor = myBackColor;
				filePanelControl.gridView1.Appearance.Empty.BackColor = myBackColor;
			}
			if (base.Controls.Find("filePanelControl2", true).FirstOrDefault() is FilePanelControl filePanelControl2)
			{
				filePanelControl2.gridView1.Appearance.Row.BackColor = myBackColor;
				filePanelControl2.gridView1.Appearance.Empty.BackColor = myBackColor;
			}
			base.KeyPreview = true;
			base.FormClosing += FileManagerForm_FormClosing;
		}

		private void FileManagerForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			(base.Controls.Find("fileManagerControl1", true).FirstOrDefault() as FileManagerControl)?.OnClose();
		}

		public void UpdateLanguage(ResXResourceSet set)
		{
			this.LanguageTranslator(set);
		}

		private void barItemSite_ItemClick(object sender, ItemClickEventArgs e)
		{
			new CheckUpdate().OpenSite();
		}
	}
}
