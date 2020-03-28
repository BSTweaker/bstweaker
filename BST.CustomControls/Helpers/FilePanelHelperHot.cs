using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace CustomControls.Helpers
{
	internal class FilePanelHelperHot
	{
		private FilePanelControl panel;

		private FilePanelHelperGrid grid;

		public FilePanelHelperHot(FilePanelControl panel, FilePanelHelperGrid grid)
		{
			this.panel = panel;
			this.grid = grid;
			if (panel.Parent.Parent.Parent.Parent is XtraForm xtraForm)
			{
				xtraForm.KeyDown += FilePanelControl_KeyDown;
				xtraForm.KeyUp += FilePanelControl_KeyUp;
			}
		}

		private void FilePanelControl_KeyUp(object sender, KeyEventArgs e)
		{
		}

		private void FilePanelControl_KeyDown(object sender, KeyEventArgs e)
		{
			if (panel.gridControl1.Focused && e.KeyCode == Keys.Back)
			{
				grid.SetFocusOnRow(0);
				grid.GetSingleFocusedCell(out var _, out var name, out var _, out var _);
				if (name == "..")
				{
					panel.sbFMOpen_Click(sender, e);
				}
			}
		}
	}
}
