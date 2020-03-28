using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Engine;
using FileEx;

namespace CustomControls.Helpers
{
	internal class FilePanelHelperGrid
	{
		private FilePanelControl panel;

		private GridControl gridControl1;

		private GridView gridView1;

		private GridHitInfo downHitInfo;

		internal List<string> ForFocusNames = new List<string>();

		internal int ForFocusId = int.MinValue;

		internal bool KeepFocus;

		public FilePanelHelperGrid(FilePanelControl panel)
		{
			this.panel = panel;
			gridControl1 = panel.gridControl1;
			gridView1 = panel.gridView1;
			gridControl1.DataSource = panel.FmCollection.AnyFilesList;
			panel.FmCollection.LoadingDataChanged += FmCollection_LoadingDataChanged;
			panel.FmCollection.RootDirectoryChanged += FmCollection_RootDirectoryChanged;
			panel.FmCollection.SelectedNameChanged += FmCollection_SelectedNameChanged;
			gridView1.CustomDrawCell += GridView1_CustomDrawCell;
			gridView1.DoubleClick += GridView1_DoubleClick;
			gridView1.MouseDown += GridView_MouseDown;
			gridView1.MouseMove += GridView_MouseMove;
			gridView1.MouseUp += GridView1_MouseUp;
			gridControl1.DragOver += GridControl1_DragOver;
			gridControl1.DragDrop += GridControl1_DragDrop;
			gridControl1.GotFocus += GridControl1_GotFocus;
		}

		private void GridControl1_GotFocus(object sender, EventArgs e)
		{
			panel.OnFocusedPanelChanged();
		}

		private void FmCollection_SelectedNameChanged(object sender, EventArgsParamsString e)
		{
			ForFocusNames = e.Value.ToList();
		}

		private void FmCollection_RootDirectoryChanged(object sender, EventArgs e)
		{
			panel.OnPropertyChanged("RootDirectory");
		}

		private void FmCollection_LoadingDataChanged(object sender, EventArgs e)
		{
			panel.IsEnabled = !panel.FmCollection.LoadingData;
			if (!panel.FmCollection.LoadingData)
			{
				if (ForFocusNames.Count() > 0)
				{
					SetFocusOnRows(ForFocusNames);
					ForFocusNames.Clear();
				}
				else if (ForFocusId != int.MinValue)
				{
					SetFocusOnRow(ForFocusId);
					ForFocusId = int.MinValue;
				}
			}
			if (KeepFocus)
			{
				gridControl1.Focus();
				KeepFocus = false;
			}
		}

		private void GridView1_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
		{
			if (e.Column.FieldName == "Length" && e.CellValue is long num && num == -1)
			{
				e.DisplayText = LanguageHelper.GetStaticText("Static.FMFolder");
			}
		}

		private void GridView1_DoubleClick(object sender, EventArgs e)
		{
			DXMouseEventArgs e2 = e as DXMouseEventArgs;
			GridHitInfo gridHitInfo = (sender as GridView).CalcHitInfo(e2.Location);
			if (gridHitInfo.InRow || gridHitInfo.InRowCell)
			{
				long length = Convert.ToInt64(gridView1.GetRowCellValue(gridHitInfo.RowHandle, "Length"));
				string path = gridView1.GetRowCellValue(gridHitInfo.RowHandle, "FullName").ToString();
				string name = gridView1.GetRowCellValue(gridHitInfo.RowHandle, "Name").ToString();
				panel.Open(path, name, length);
			}
		}

		private void GridView1_MouseUp(object sender, MouseEventArgs e)
		{
			downHitInfo = null;
		}

		private void GridView_MouseDown(object sender, MouseEventArgs e)
		{
			GridView obj = sender as GridView;
			downHitInfo = null;
			GridHitInfo gridHitInfo = obj.CalcHitInfo(new Point(e.X, e.Y));
			if (Control.ModifierKeys == Keys.None && e.Button == MouseButtons.Left && gridHitInfo.RowHandle >= 0)
			{
				downHitInfo = gridHitInfo;
			}
		}

		private void GridView_MouseMove(object sender, MouseEventArgs e)
		{
			GridView gridView = sender as GridView;
			if (e.Button != MouseButtons.Left || downHitInfo == null)
			{
				return;
			}
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(new Point(downHitInfo.HitPoint.X - dragSize.Width / 2, downHitInfo.HitPoint.Y - dragSize.Height / 2), dragSize);
			if (!rectangle.Contains(new Point(e.X, e.Y)))
			{
				GetSelectedCells(out var paths, out var _);
				IFileDirInfoEx[] data = paths.Select((string p) => panel.FmCollection.GenerateFileDirInfoEx(p)).ToArray();
				gridView.GridControl.DoDragDrop(data, DragDropEffects.Move);
				downHitInfo = null;
				DXMouseEventArgs.GetMouseArgs(e).Handled = true;
			}
		}

		private void GridControl1_DragOver(object sender, DragEventArgs e)
		{
			if (downHitInfo == null && e.Data.GetDataPresent(typeof(IFileDirInfoEx[])))
			{
				e.Effect = DragDropEffects.Move;
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}

		private void GridControl1_DragDrop(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(typeof(IFileDirInfoEx[])))
			{
				IFileDirInfoEx[] paths = (IFileDirInfoEx[])e.Data.GetData(typeof(IFileDirInfoEx[]));
				panel.FmCollection.Copy("in", paths);
			}
		}

		internal void SetFocusOnRows(List<string> names)
		{
			if (names.Count == 0)
			{
				return;
			}
			panel.SuspendLayout();
			gridView1.ClearSelection();
			names.Reverse();
			foreach (string name in names)
			{
				int num = gridView1.LocateByValue("Name", name);
				if (num != int.MinValue)
				{
					gridView1.SelectRow(num);
					gridView1.FocusedRowHandle = num;
				}
			}
			panel.ResumeLayout();
		}

		internal void SetFocusOnRow(int rowIndex)
		{
			if (gridView1.DataRowCount > 0 && rowIndex <= gridView1.DataRowCount)
			{
				if (rowIndex == gridView1.DataRowCount)
				{
					rowIndex--;
				}
				panel.SuspendLayout();
				gridView1.ClearSelection();
				gridView1.FocusedRowHandle = rowIndex;
				gridView1.SelectRow(rowIndex);
				panel.ResumeLayout();
			}
		}

		internal bool GetSelectedCells(out string[] paths, out int rowIndex)
		{
			int[] selectedRows = gridView1.GetSelectedRows();
			int count = ((selectedRows.Length != 0 && gridView1.GetRowCellValue(selectedRows[0], "Name").ToString() == "..") ? 1 : 0);
			paths = selectedRows.Skip(count).Select((int i) => gridView1.GetRowCellValue(i, "FullName").ToString()).ToArray();
			rowIndex = ((selectedRows.Length != 0) ? selectedRows[0] : int.MinValue);
			return paths.Length != 0;
		}

		internal bool GetSelectedCellsNames(out string[] names)
		{
			int[] selectedRows = gridView1.GetSelectedRows();
			names = selectedRows.Select((int i) => gridView1.GetRowCellValue(i, "Name").ToString()).ToArray();
			return names.Length != 0;
		}

		internal bool GetSingleFocusedCell(out string path, out string name, out long length, out int rowIndex)
		{
			object focusedRowCellValue = gridView1.GetFocusedRowCellValue("FullName");
			if (focusedRowCellValue != null)
			{
				path = focusedRowCellValue.ToString();
				name = gridView1.GetFocusedRowCellValue("Name").ToString();
				length = Convert.ToInt64(gridView1.GetFocusedRowCellValue("Length"));
				rowIndex = gridView1.FocusedRowHandle;
				return true;
			}
			path = null;
			name = null;
			length = -1L;
			rowIndex = int.MinValue;
			return false;
		}
	}
}
