using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Helpers;
using CustomControls.Properties;
using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Engine;
using Engine.Sub;
using VirtualMachines;

namespace CustomControls
{
	public partial class AnyVMControl : AnyVMBaseControl
	{
		private AnyVMActions anyVMActions;

		private AnyVMMainDevice anyVMMainDevice;

		public GridHotTrackHelper _GridHotTrackHelper;

		public Color ReadOnlyColor;

		private Image imageActionStart;

		private Image imageActionStop;

		private int rowHandle = -1;

		public AnyVMControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			anyVMActions = MainEngine.Instance.AnyVMActions;
			anyVMMainDevice = MainEngine.Instance.AnyVMMainDevice;
			if (anyVMActions != null && anyVMCollection != null)
			{
				gridControl1.DataSource = anyVMCollection.AnyVmsList;
				anyVMCollection.IsCheckedChanged += AnyVMCollection_IsCheckedChanged;
				anyVMCollection.ProgressChanged += AnyVMCollection_ProgressChanged;
				repoItemCeAction.Click += RepoItemCheckEditAction_Click;
				repoItemPrimary.Click += RepoItemCheckEditPrimary_Click;
				repoItemCeIsChecked.Click += RepoItemCeIsChecked_Click;
				gridView1.MouseDown += GridView1_MouseDown;
				gridView1.MouseMove += GridView1_MouseMove;
				gridView1.CustomDrawCell += GridView1_CustomDrawCell;
				gridView1.CustomRowCellEdit += GridView1_CustomRowCellEdit;
				gridView1.PopupMenuShowing += GridView1_PopupMenuShowing;
				Skin skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
				ReadOnlyColor = skin.Colors["ReadOnly"];
				repoItemCeAction.ImageOptions.ImageUnchecked = Resources.start_24x24.ChangeColor(ThemeSource.Instance.MyHighlightColor);
				repoItemCeAction.ImageOptions.ImageChecked = Resources.stop_24x24.ChangeColor(ThemeSource.Instance.MyHighlightColor);
				repoItemCeIsConnected.ImageOptions.ImageUnchecked = Resources.link_disconnected_16x16.ChangeColor(255, 0, 0);
				repoItemCeIsConnected.ImageOptions.ImageChecked = Resources.link_connected_16x16.ChangeColor(0, 255, 0);
				_GridHotTrackHelper = new GridHotTrackHelper(gridView1, Color.FromArgb(60, ThemeSource.Instance.MyHighlightColor), GridHotTrackMode.Row);
				imageActionStop = Resources.stop_24x24.ChangeColor(255, 0, 0);
				imageActionStart = Resources.start_24x24.ChangeColor(0, 255, 0);
				bool flag = Engine.Settings.Instance.Emulator == Emulator.Memu7 || Engine.Settings.Instance.Emulator == Emulator.Nox6;
				bool flag2 = flag || Engine.Settings.Instance.Emulator == Emulator.LDPlayer3 || Engine.Settings.Instance.Emulator == Emulator.BlueStacks4_lollipop;
				bool flag3 = flag || Engine.Settings.Instance.Emulator == Emulator.LDPlayer4 || Engine.Settings.Instance.Emulator == Emulator.BlueStacks4 || Engine.Settings.Instance.Emulator == Emulator.BlueStacks4_msi2;
				bool flag4 = Engine.Settings.Instance.Emulator == Emulator.BlueStacks4_64 || Engine.Settings.Instance.Emulator == Emulator.BlueStacks4_64_hyperv || Engine.Settings.Instance.Emulator == Emulator.Memu7 || Engine.Settings.Instance.Emulator == Emulator.LDPlayer64;
				bbiCreateVm44.Visibility = ((!flag) ? BarItemVisibility.Never : BarItemVisibility.Always);
				bbiCreateVm51.Visibility = ((!flag2) ? BarItemVisibility.Never : BarItemVisibility.Always);
				bbiCreateVm71.Visibility = ((!flag3) ? BarItemVisibility.Never : BarItemVisibility.Always);
				bbiCreateVm76.Visibility = ((!flag4) ? BarItemVisibility.Never : BarItemVisibility.Always);
				gridView1.BestFitColumns();
			}
		}

		private void GridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
		{
			bbiReloadVms.Enabled = !anyVMCollection.AnyVmsList.Any((AnyVMDataSet vm) => vm.IsBusy);
			bool flag = Engine.Settings.Instance.Emulator < Emulator.Memu7;
			bbiStopAll.Visibility = ((!flag) ? BarItemVisibility.Never : BarItemVisibility.Always);
			bbiForceKill.Visibility = ((!flag) ? BarItemVisibility.Never : BarItemVisibility.Always);
			popupMenu1.ShowPopup(PointToScreen(new Point(e.Point.X, e.Point.Y)));
		}

		private void GridView1_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
		{
			if (e.Column.FieldName == "Progress")
			{
				e.RepositoryItem = ((Convert.ToInt32(e.CellValue) == 100) ? repoItemProgressEmpty : repoItemProgressBar);
			}
		}

		private void GridView1_MouseMove(object sender, MouseEventArgs e)
		{
			GridView obj = sender as GridView;
			GridHitInfo gridHitInfo = obj.CalcHitInfo(e.Location);
			if (gridHitInfo.InRowCell && gridHitInfo.Column.FieldName == "IsRunning")
			{
				rowHandle = gridHitInfo.RowHandle;
			}
			else
			{
				rowHandle = -1;
			}
			obj.Invalidate();
		}

		private void GridView1_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
		{
			if (Convert.ToBoolean((sender as GridView).GetRowCellValue(e.RowHandle, "IsBusy")))
			{
				e.Appearance.BackColor = ReadOnlyColor;
			}
			else if (e.RowHandle == rowHandle && e.Column.FieldName == "IsRunning")
			{
				Image image = (Convert.ToBoolean(e.CellValue) ? imageActionStop : imageActionStart);
				e.DefaultDraw();
				int num = e.Bounds.X + 1 + (e.Bounds.Width / 2 - image.Width / 2);
				int num2 = e.Bounds.Y + (e.Bounds.Height / 2 - image.Height / 2);
				e.Cache.DrawImage(image, num, num2, image.Width, image.Height);
			}
		}

		private void RepoItemCheckEditAction_Click(object sender, EventArgs e)
		{
			string name = (string)gridView1.GetFocusedRowCellValue("VmName");
			if ((bool)gridView1.GetFocusedRowCellValue("IsRunning"))
			{
				Task.Factory.StartNew(() => anyVMActions.StopVM(name));
			}
			else
			{
				Task.Factory.StartNew(() => anyVMActions.StartVM(name));
			}
		}

		private void RepoItemCheckEditPrimary_Click(object sender, EventArgs e)
		{
			string isPrimary = (string)gridView1.GetFocusedRowCellValue("VmName");
			anyVMCollection.SetIsPrimary(isPrimary);
		}

		private void RepoItemCeIsChecked_Click(object sender, EventArgs e)
		{
			string name = (string)gridView1.GetFocusedRowCellValue("VmName");
			bool flag = (bool)gridView1.GetFocusedRowCellValue("IsChecked");
			anyVMCollection.SetIsChecked(name, !flag);
		}

		private void GridView1_MouseDown(object sender, MouseEventArgs e)
		{
			GridView gridView = sender as GridView;
			GridHitInfo gridHitInfo = gridView.CalcHitInfo(e.Location);
			if (!gridHitInfo.InRowCell || !(gridHitInfo.Column.RealColumnEdit is RepositoryItemCheckEdit))
			{
				return;
			}
			gridView.FocusedColumn = gridHitInfo.Column;
			gridView.FocusedRowHandle = gridHitInfo.RowHandle;
			gridView.ShowEditor();
			if (gridView.ActiveEditor is CheckEdit checkEdit)
			{
				checkEdit.Toggle();
				gridView.CloseEditor();
				if (gridHitInfo.Column.FieldName == "IsRunning")
				{
					RepoItemCheckEditAction_Click(sender, e);
				}
				if (gridHitInfo.Column.FieldName == "IsPrimary")
				{
					RepoItemCheckEditPrimary_Click(sender, e);
				}
				if (gridHitInfo.Column.FieldName == "IsChecked")
				{
					RepoItemCeIsChecked_Click(sender, e);
				}
				DXMouseEventArgs.GetMouseArgs(e).Handled = true;
			}
		}

		protected override void ButtonState_Update(object sender, EventArgs e)
		{
			this.InvokeEx(() =>
			{
				gridView1.RefreshData();
			});
		}

		private void AnyVMCollection_IsCheckedChanged(object sender, EventArgsBool e)
		{
			this.InvokeEx(() =>
			{
				gridView1.RefreshData();
			});
		}

		private void AnyVMCollection_ProgressChanged(object sender, EventArgsInt e)
		{
			this.InvokeEx(() =>
			{
				if ((e.Value == 0 || e.Value == 100) && colProgress.Visible)
				{
					colProgress.VisibleIndex = -1;
					colProgress.Visible = false;
				}
				else if (e.Value > 0 && e.Value < 100 && !colProgress.Visible)
				{
					colProgress.VisibleIndex = 3;
					colProgress.Visible = true;
				}
				gridView1.RefreshData();
			});
		}

		private void bbiReloadVms_ItemClick(object sender, ItemClickEventArgs e)
		{
			anyVMCollection.LoadDataAsync();
		}

		private void bbiFullStop_ItemClick(object sender, ItemClickEventArgs e)
		{
		}

		private void bbiForceKill_ItemClick(object sender, ItemClickEventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				anyVMActions.ForceKill();
			});
		}

		private void bbiStopAll_ItemClick(object sender, ItemClickEventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				IEnumerable<string> enumerable = anyVMCollection.AnyVmsList.Where((AnyVMDataSet vmds) => vmds.IsRunning).Select((AnyVMDataSet vmds) => vmds.VmName);
				if (enumerable.Count() > 0)
				{
					anyVMActions.MultiStopVM(enumerable);
				}
			});
		}

		private void bbiCreateVm44_ItemClick(object sender, ItemClickEventArgs e)
		{
			anyVMMainDevice.CreateVM("44", "");
			anyVMCollection.LoadDataAsync();
		}

		private void bbiCreateVm51_ItemClick(object sender, ItemClickEventArgs e)
		{
			anyVMMainDevice.CreateVM("51", "");
			anyVMCollection.LoadDataAsync();
		}

		private void bbiCreateVm71_ItemClick(object sender, ItemClickEventArgs e)
		{
			anyVMMainDevice.CreateVM("71", "");
			anyVMCollection.LoadDataAsync();
		}

		private void bbiCreateVm76_ItemClick(object sender, ItemClickEventArgs e)
		{
			anyVMMainDevice.CreateVM("71", "x64");
			anyVMCollection.LoadDataAsync();
		}
	}
}
