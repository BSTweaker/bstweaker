using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Properties;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	public partial class AdbServerControl : XtraUserControl, INotifyPropertyChanged
	{
		private Image imageOn;

		private Image imageOff;

		private Image imageRestart;

		private AdbServerMonitor adbServerMonitor;

		private bool isServerRunning;

		private bool isServerRestarting;

		private string serverState;

		private readonly object _syncObject = new object();

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public string ServerState
		{
			get
			{
				return serverState;
			}
			private set
			{
				lock (_syncObject)
				{
					serverState = value;
					OnPropertyChanged("ServerState");
				}
			}
		}

		public bool IsServerRestarting
		{
			get
			{
				return !isServerRestarting;
			}
			private set
			{
				lock (_syncObject)
				{
					isServerRestarting = value;
					OnPropertyChanged("IsServerRestarting");
				}
			}
		}

		public bool IsServerRunning
		{
			get
			{
				return isServerRunning;
			}
			private set
			{
				lock (_syncObject)
				{
					isServerRunning = value;
					OnPropertyChanged("IsServerRunning");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPropertyChanged([CallerMemberName] string name = null)
		{
			this.InvokeEx(() =>
			{
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
			});
		}

		public AdbServerControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		private void OnLoad(object sender, EventArgs e)
		{
			adbServerMonitor = MainEngine.Instance.AdbServerMonitor;
			if (adbServerMonitor != null)
			{
				adbServerMonitor.AdbServerStateChanged += AdbServerMonitor_AdbServerStateChanged;
				sbAdbServerRestart.DataBindings.Add("Enabled", this, "IsServerRestarting");
				lcAdbServerState.DataBindings.Add("Tag", this, "ServerState");
				imageOn = Resources.link_connected_16x16.ChangeColor(0, 255, 0);
				imageOff = Resources.link_disconnected_16x16.ChangeColor(255, 0, 0);
				imageRestart = Resources.restart_24x24.ChangeColor(ThemeSource.Instance.MyHighlightColor);
				sbAdbServerRestart.ImageOptions.Image = imageRestart;
				lcAdbServerState.ImageOptions.Image = imageOff;
			}
		}

		private void AdbServerMonitor_AdbServerStateChanged(object sender, EventArgsAdbServerState e)
		{
			IsServerRunning = e.AdbServerState == AdbServerState.Connected;
			IsServerRestarting = e.AdbServerState == AdbServerState.Restarting;
			this.InvokeEx(() =>
			{
				lcAdbServerState.ImageOptions.Image = (IsServerRunning ? imageOn : imageOff);
			});
		}

		private void sbAdbServerRestart_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				adbServerMonitor.RestartServer();
			});
		}
	}
}
