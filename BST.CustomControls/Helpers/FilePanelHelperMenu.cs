using System.Drawing;
using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Grid;

namespace CustomControls.Helpers
{
	internal class FilePanelHelperMenu
	{
		private FilePanelControl panel;

		public FilePanelHelperMenu(FilePanelControl panel)
		{
			this.panel = panel;
			panel.gridView1.PopupMenuShowing += gridView1_PopupMenuShowing;
			panel.bbiCreateFolder.ItemClick += bbiCreateFolder_ItemClick;
			panel.bbiCreateFile.ItemClick += bbiCreateFile_ItemClick;
			panel.bbiOpen.ItemClick += bbiOpen_ItemClick;
			panel.bbiRename.ItemClick += bbiRename_ItemClick;
			panel.bbiDelete.ItemClick += bbiDelete_ItemClick;
			panel.bbiChangeOwner.ItemClick += BbiChangeOwner_ItemClick;
			panel.bbiChangePermissions.ItemClick += BbiChangePermissions_ItemClick;
		}

		private void BbiChangePermissions_ItemClick(object sender, ItemClickEventArgs e)
		{
			panel.bbiChangePermissions_ItemClick(sender, e);
		}

		private void BbiChangeOwner_ItemClick(object sender, ItemClickEventArgs e)
		{
			panel.bbiChangeOwner_ItemClick(sender, e);
		}

		private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
		{
			if (e.HitInfo.InColumnPanel)
			{
				e.Allow = false;
				return;
			}
			BarItemVisibility visibility = ((panel.FmCollection.VmName == "Windows") ? BarItemVisibility.Never : BarItemVisibility.Always);
			panel.bbiChangeOwner.Visibility = visibility;
			panel.bbiChangePermissions.Visibility = visibility;
			panel.popupMenu1.ShowPopup(panel.PointToScreen(new Point(e.Point.X, e.Point.Y)));
		}

		private void bbiCreateFolder_ItemClick(object sender, ItemClickEventArgs e)
		{
			panel.CreateFileFolder(false);
		}

		private void bbiCreateFile_ItemClick(object sender, ItemClickEventArgs e)
		{
			panel.CreateFileFolder(true);
		}

		private void bbiOpen_ItemClick(object sender, ItemClickEventArgs e)
		{
			panel.sbFMOpen_Click(sender, e);
		}

		private void bbiRename_ItemClick(object sender, ItemClickEventArgs e)
		{
			panel.sbFMRename_Click(sender, e);
		}

		private void bbiDelete_ItemClick(object sender, ItemClickEventArgs e)
		{
			panel.sbFMDelete_Click(sender, e);
		}
	}
}
