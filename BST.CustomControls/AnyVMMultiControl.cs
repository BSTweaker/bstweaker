using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CustomControls.Properties;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	public partial class AnyVMMultiControl : XtraUserControl, INotifyPropertyChanged
	{
		private Image imageActionStart;

		private Image imageActionStop;

		private Image imageDeleteVM;

		private Image imageActionStartHover;

		private Image imageActionStopHover;

		private AnyVMActions anyVMActions;

		private AnyVMMainDevice anyVMMainDevice;

		private AnyVMCollection anyVMCollection;

		private bool isAllChecked;

		private bool isRunningExist;

		private bool isNotRunningExist;

		private bool syncBatchOperation;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public bool IsAllChecked
		{
			get
			{
				return isAllChecked;
			}
			private set
			{
				if (value != isAllChecked)
				{
					isAllChecked = value;
					OnPropertyChanged("IsAllChecked");
				}
			}
		}

		public bool IsRunningExist
		{
			get
			{
				return isRunningExist;
			}
			private set
			{
				if (value != isRunningExist)
				{
					isRunningExist = value;
					OnPropertyChanged("IsRunningExist");
				}
			}
		}

		public bool IsNotRunningExist
		{
			get
			{
				return isNotRunningExist;
			}
			private set
			{
				if (value != isNotRunningExist)
				{
					isNotRunningExist = value;
					OnPropertyChanged("IsNotRunningExist");
				}
			}
		}

		public bool SyncBatchOperation
		{
			get
			{
				return !syncBatchOperation;
			}
			private set
			{
				if (value != syncBatchOperation)
				{
					syncBatchOperation = value;
					OnPropertyChanged("SyncBatchOperation");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPropertyChanged([CallerMemberName] string name = null)
		{
			if (this.PropertyChanged != null)
			{
				this.InvokeEx(() =>
				{
					this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
				});
			}
		}

		public AnyVMMultiControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		private void OnLoad(object sender, EventArgs e)
		{
			anyVMActions = MainEngine.Instance.AnyVMActions;
			anyVMMainDevice = MainEngine.Instance.AnyVMMainDevice;
			anyVMCollection = MainEngine.Instance.AnyVMCollection;
			if (anyVMActions != null && anyVMMainDevice != null && anyVMCollection != null)
			{
				anyVMActions.SyncBatchOperationPropertyChanged += AnyVMActions_SyncBatchOperationPropertyChanged;
				anyVMCollection.LoadingDataChanged += AnyVMCollection_LoadingDataChanged;
				anyVMCollection.IsCheckedChanged += AnyVMCollection_IsCheckedChanged;
				anyVMCollection.IsRunningChanged += AnyVMCollection_IsRunningChanged;
				ceSelectAll.DataBindings.Add("Checked", this, "IsAllChecked");
				sbDeleteVm.DataBindings.Add("Enabled", this, "SyncBatchOperation");
				sbStartVm.DataBindings.Add("Enabled", this, "SyncBatchOperation");
				sbStopVm.DataBindings.Add("Enabled", this, "SyncBatchOperation");
				sbDeleteVm.DataBindings.Add("Visible", this, "IsNotRunningExist");
				sbStartVm.DataBindings.Add("Visible", this, "IsNotRunningExist");
				sbStopVm.DataBindings.Add("Visible", this, "IsRunningExist");
				ceSelectAll.MouseDown += CeSelectAll_MouseDown;
				imageDeleteVM = Resources.trash_24x24.ChangeColor(255, 0, 0);
				imageActionStop = Resources.stop_24x24.ChangeColor(ThemeSource.Instance.MyHighlightColor);
				imageActionStart = Resources.start_24x24.ChangeColor(ThemeSource.Instance.MyHighlightColor);
				imageActionStopHover = Resources.stop_24x24.ChangeColor(255, 0, 0);
				imageActionStartHover = Resources.start_24x24.ChangeColor(0, 255, 0);
				sbStopVm.MouseEnter += SbStopVm_MouseEnter;
				sbStopVm.MouseLeave += SbStopVm_MouseLeave;
				sbStartVm.MouseEnter += SbStartVm_MouseEnter;
				sbStartVm.MouseLeave += SbStartVm_MouseLeave;
				sbDeleteVm.ImageOptions.Image = imageDeleteVM;
				sbStartVm.ImageOptions.Image = imageActionStart;
				sbStopVm.ImageOptions.Image = imageActionStop;
			}
		}

		private void AnyVMCollection_LoadingDataChanged(object sender, EventArgsBool e)
		{
			UpdateRunningCheckedChanged();
		}

		private void SbStartVm_MouseLeave(object sender, EventArgs e)
		{
			sbStartVm.ImageOptions.Image = imageActionStart;
		}

		private void SbStartVm_MouseEnter(object sender, EventArgs e)
		{
			sbStartVm.ImageOptions.Image = imageActionStartHover;
		}

		private void SbStopVm_MouseLeave(object sender, EventArgs e)
		{
			sbStopVm.ImageOptions.Image = imageActionStop;
		}

		private void SbStopVm_MouseEnter(object sender, EventArgs e)
		{
			sbStopVm.ImageOptions.Image = imageActionStopHover;
		}

		private void AnyVMActions_SyncBatchOperationPropertyChanged(object sender, EventArgsBool e)
		{
			SyncBatchOperation = e.Value;
		}

		private void CeSelectAll_MouseDown(object sender, MouseEventArgs e)
		{
			if (!(sender is CheckEdit checkEdit))
			{
				return;
			}
			bool value = !checkEdit.Checked;
			DXMouseEventArgs.GetMouseArgs(e).Handled = true;
			foreach (AnyVMDataSet anyVms in anyVMCollection.AnyVmsList)
			{
				anyVMCollection.SetIsChecked(anyVms.VmName, value);
			}
		}

		private void sbStartVm_Click(object sender, EventArgs e)
		{
			IEnumerable<string> names = anyVMCollection.AnyVmsList.Where((AnyVMDataSet vmds) => vmds.IsChecked && !vmds.IsRunning).Select((AnyVMDataSet vmds) => vmds.VmName);
			anyVMActions.MultiStartVM(names);
		}

		private void sbStopVm_Click(object sender, EventArgs e)
		{
			IEnumerable<string> enumerable = anyVMCollection.AnyVmsList.Where((AnyVMDataSet vmds) => vmds.IsChecked && vmds.IsRunning).Select((AnyVMDataSet vmds) => vmds.VmName);
			if (enumerable.Count() > 0)
			{
				anyVMActions.MultiStopVM(enumerable);
			}
		}

		private void AnyVMCollection_IsRunningChanged(object sender, EventArgsBool e)
		{
			UpdateRunningCheckedChanged();
		}

		private void AnyVMCollection_IsCheckedChanged(object sender, EventArgsBool e)
		{
			UpdateRunningCheckedChanged();
		}

		private void UpdateRunningCheckedChanged()
		{
			IsAllChecked = anyVMCollection.AnyVmsList.All((AnyVMDataSet vmds) => vmds.IsChecked);
			IsRunningExist = anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsChecked && vmds.IsRunning);
			IsNotRunningExist = anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsChecked && !vmds.IsRunning);
		}

		private void sbDeleteVm_Click(object sender, EventArgs e)
		{
			IEnumerable<string> names = anyVMCollection.AnyVmsList.Where((AnyVMDataSet vmds) => vmds.IsChecked && !vmds.IsRunning).Select((AnyVMDataSet vmds) => vmds.VmName);
			anyVMMainDevice.MultiDeleteVM(names);
			anyVMCollection.LoadDataAsync();
		}
	}
}
