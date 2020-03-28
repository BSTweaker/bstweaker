using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace CustomControls.Helpers
{
	public class GridHotTrackHelper : IDisposable
	{
		private GridHotTrackMode mode;

		private GridView targetView;

		private Color hotTrackColor;

		private int hotTrackedRow = int.MinValue;

		private GridColumn hotTrackedColumn;

		public Color HotTrackColor
		{
			get
			{
				return hotTrackColor;
			}
			set
			{
				hotTrackColor = value;
			}
		}

		public GridHotTrackHelper(GridView targetView, Color hotTrackColor, GridHotTrackMode mode = GridHotTrackMode.Cell)
		{
			this.mode = mode;
			this.targetView = targetView;
			this.hotTrackColor = hotTrackColor;
			Subscribe();
		}

		protected void Subscribe()
		{
			targetView.MouseMove += TargetView_MouseMove;
			targetView.MouseLeave += TargetView_MouseLeave;
			targetView.ShownEditor += TargetView_ShownEditor;
			targetView.RowCellStyle += TargetView_RowCellStyle;
		}

		protected void Unsubscribe()
		{
			if (targetView != null)
			{
				SetHotTrack(int.MinValue);
				targetView.MouseMove -= TargetView_MouseMove;
				targetView.MouseLeave -= TargetView_MouseLeave;
				targetView.ShownEditor -= TargetView_ShownEditor;
				targetView.RowCellStyle -= TargetView_RowCellStyle;
			}
		}

		private void SetHotTrack(int rowHandle, GridColumn column = null)
		{
			if (hotTrackedRow != rowHandle || hotTrackedColumn != column)
			{
				RefreshAppearance(hotTrackedRow, hotTrackedColumn);
			}
			hotTrackedRow = rowHandle;
			hotTrackedColumn = column;
			RefreshAppearance(hotTrackedRow, hotTrackedColumn);
		}

		private void RefreshAppearance(int rowHandle, GridColumn column)
		{
			if (rowHandle != int.MinValue && targetView != null && targetView.GetViewInfo() is GridViewInfo gridViewInfo)
			{
				GridRowInfo gridRowInfo = gridViewInfo.GetGridRowInfo(rowHandle);
				if (gridRowInfo != null)
				{
					RefreshAppearance(gridViewInfo, gridRowInfo, column);
				}
				targetView.InvalidateRow(rowHandle);
			}
		}

		private void RefreshAppearance(GridViewInfo viewInfo, GridRowInfo rowInfo, GridColumn column)
		{
			if (column != null)
			{
				if (rowInfo is GridDataRowInfo gridDataRowInfo)
				{
					GridCellInfo gridCellInfo = gridDataRowInfo.Cells[column];
					if (gridCellInfo != null)
					{
						gridCellInfo.State = GridRowCellState.Dirty;
					}
				}
			}
			else
			{
				rowInfo.SetDataDirty();
			}
		}

		private void TargetView_MouseMove(object sender, MouseEventArgs e)
		{
			if (!targetView.IsEditing)
			{
				GridHitInfo gridHitInfo = targetView.CalcHitInfo(e.X, e.Y);
				SetHotTrack(gridHitInfo.RowHandle, (mode == GridHotTrackMode.Cell) ? gridHitInfo.Column : null);
			}
		}

		private void TargetView_MouseLeave(object sender, EventArgs e)
		{
			SetHotTrack(int.MinValue);
		}

		private void TargetView_ShownEditor(object sender, EventArgs e)
		{
			SetHotTrack(int.MinValue);
		}

		private void TargetView_RowCellStyle(object sender, RowCellStyleEventArgs e)
		{
			if (e.RowHandle != hotTrackedRow)
			{
				return;
			}
			if (mode == GridHotTrackMode.Cell)
			{
				if (hotTrackedColumn == e.Column && e.Column != null)
				{
					e.Appearance.BackColor = HotTrackColor;
				}
			}
			else
			{
				e.Appearance.BackColor = HotTrackColor;
			}
		}

		public void Dispose()
		{
			Unsubscribe();
			targetView = null;
		}
	}
}
