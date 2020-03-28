using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	public class AnyVMBaseControl : XtraUserControl, INotifyPropertyChanged
	{
		protected AnyVMCollection anyVMCollection;

		protected bool isAdbButtonsEnabled;

		protected bool isStopButtonsEnabled;

		protected readonly object _syncObject = new object();

		protected readonly Logger log = LogManager.GetCurrentClassLogger();

		public bool IsAdbButtonsEnabled
		{
			get
			{
				return isAdbButtonsEnabled;
			}
			protected set
			{
				lock (_syncObject)
				{
					if (value != isAdbButtonsEnabled)
					{
						isAdbButtonsEnabled = value;
						OnPropertyChanged("IsAdbButtonsEnabled");
					}
				}
			}
		}

		public bool IsStopButtonsEnabled
		{
			get
			{
				return isStopButtonsEnabled;
			}
			protected set
			{
				lock (_syncObject)
				{
					if (value != isStopButtonsEnabled)
					{
						isStopButtonsEnabled = value;
						OnPropertyChanged("IsStopButtonsEnabled");
					}
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged([CallerMemberName] string name = null)
		{
			if (this.PropertyChanged != null)
			{
				this.InvokeEx(() =>
				{
					this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
				});
			}
		}

		public AnyVMBaseControl()
		{
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				anyVMCollection = MainEngine.Instance.AnyVMCollection;
				if (anyVMCollection != null)
				{
					anyVMCollection.IsPrimaryChanged += ButtonState_Update;
					anyVMCollection.IsConnectedChanged += ButtonState_Update;
					anyVMCollection.IsRunningChanged += ButtonState_Update;
					anyVMCollection.IsBusyChanged += ButtonState_Update;
					base.Load += OnLoad;
				}
			}
		}

		protected virtual void OnLoad(object sender, EventArgs e)
		{
		}

		protected virtual void ButtonState_Update(object sender, EventArgs e)
		{
			IsAdbButtonsEnabled = anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsPrimary && !vmds.IsBusy && vmds.IsRunning && vmds.IsConnected);
			IsStopButtonsEnabled = anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsPrimary && !vmds.IsBusy && !vmds.IsRunning);
		}
	}
}
