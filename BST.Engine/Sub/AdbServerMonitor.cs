using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Helpers.Adb;
using NLog;

namespace Engine.Sub
{
	public class AdbServerMonitor : IDisposable
	{
		private readonly string pathToAdb;

		private AdbServerState adbServerState;

		private readonly Timer _timer;

		private int _syncCheckIsConnected;

		private int _syncRestartServer;

		private bool autoRestart = true;

		private AnyVMCollection anyVMCollection;

		private readonly object _syncObject = new object();

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public AdbServerState AdbServerState
		{
			get
			{
				return adbServerState;
			}
			set
			{
				lock (_syncObject)
				{
					if (value != adbServerState)
					{
						adbServerState = value;
						OnAdbServerStateChanged(this, new EventArgsAdbServerState(value));
					}
				}
			}
		}

		public bool AutoRestart
		{
			get
			{
				return autoRestart;
			}
			set
			{
				autoRestart = value;
			}
		}

		public event EventHandler<EventArgsAdbServerState> AdbServerStateChanged;

		private void OnAdbServerStateChanged(object sender, EventArgsAdbServerState e)
		{
			this.AdbServerStateChanged?.Invoke(sender, e);
		}

		public AdbServerMonitor(AnyVMCollection anyVMCollection, string pathToAdb)
		{
			this.anyVMCollection = anyVMCollection;
			this.pathToAdb = pathToAdb;
			_timer = new Timer(Timer_Callback, null, -1, -1);
		}

		public void StartMonitoring(int interval)
		{
			_timer.Change(0, interval);
		}

		public void StopMonitoring()
		{
			_timer.Change(-1, -1);
		}

		public void StartServer()
		{
			AdbServer.Instance.Start(pathToAdb);
		}

		public void StopServer()
		{
			AdbServer.Instance.Kill(pathToAdb);
		}

		public void RestartServer()
		{
			if (Interlocked.CompareExchange(ref _syncRestartServer, 1, 0) != 1)
			{
				AdbServerState = AdbServerState.Restarting;
				try
				{
					StopServer();
					StartServer();
				}
				catch (Exception value)
				{
					log.Error(value);
				}
				Interlocked.Exchange(ref _syncRestartServer, 0);
			}
		}

		private void Timer_Callback(object state)
		{
			CheckIsConnectedAsync();
		}

		private async void CheckIsConnectedAsync()
		{
			if (_syncRestartServer == 1 || Interlocked.CompareExchange(ref _syncCheckIsConnected, 1, 0) == 1)
			{
				return;
			}
			await Task.Factory.StartNew(() =>
			{
				try
				{
					bool flag = AdbServer.Instance.CheckConnect(pathToAdb);
					if (_syncRestartServer == 0)
					{
						AdbServerState = (flag ? AdbServerState.Connected : AdbServerState.Disconnected);
					}
				}
				catch (Exception value)
				{
					log.Error(value);
				}
			});
			if (AutoRestart && AdbServerState == AdbServerState.Disconnected && anyVMCollection.AnyVmsList.Any((AnyVMDataSet vm) => vm.IsRunning))
			{
				RestartServer();
			}
			Interlocked.Exchange(ref _syncCheckIsConnected, 0);
		}

		public void Dispose()
		{
			StopMonitoring();
			_timer.Dispose();
			AdbServer.Instance.Dispose();
		}
	}
}
