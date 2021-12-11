using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Helpers.Adb;
using NLog;
using VirtualMachines;

namespace Engine.Sub
{
	public class AnyVMMonitor
	{
		private readonly Timer _timer;

		private readonly AnyVMCollection anyVMCollection;

		private int _syncCheckIsRunning;

		private int _syncCheckIsConnected;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public AnyVMMonitor(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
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

		private void Timer_Callback(object state)
		{
			CheckIsRunningAsync();
			CheckIsConnectedAsync();
		}

		private async void CheckIsRunningAsync()
		{
			if (Interlocked.CompareExchange(ref _syncCheckIsRunning, 1, 0) == 1)
			{
				return;
			}
			ReadOnlyObservableCollection<AnyVMDataSet> anyVmsList = anyVMCollection.AnyVmsList;
			if (anyVmsList != null && anyVmsList.Count > 0)
			{
				await Task.Factory.StartNew(() =>
				{
					try
					{
						Parallel.ForEach(anyVMCollection.AnyVmsList, (AnyVMDataSet vmds) =>
						{
							anyVMCollection.SetIsRunning(vmds.VmName, vmds.InfoProcess.IsProcessRunning);
						});
					}
					catch (Exception value)
					{
						log.Error(value);
					}
				});
			}
			Interlocked.Exchange(ref _syncCheckIsRunning, 0);
		}

		private async void CheckIsConnectedAsync()
		{
			if (Interlocked.CompareExchange(ref _syncCheckIsConnected, 1, 0) == 1)
			{
				return;
			}
			ReadOnlyObservableCollection<AnyVMDataSet> anyVmsList = anyVMCollection.AnyVmsList;
			if (anyVmsList != null && anyVmsList.Count > 0)
			{
				await Task.Factory.StartNew(() =>
				{
					try
					{
						Parallel.ForEach(anyVMCollection.AnyVmsList, (AnyVMDataSet vmds) =>
						{
							bool flag = false;
							if (vmds.IsRunning)
							{
								Actions actions = new Actions(vmds.Adb);
								flag = vmds.Adb.GetState() == AdbState.device && actions.RunAsNoRoot("echo chk", out var answer, false);
								if (!flag && vmds.IsRunning)
								{
									vmds.Adb.ConnectAdb();
									flag = vmds.IsRunning && vmds.Adb.GetState() == AdbState.device && actions.RunAsNoRoot("echo chk", out answer, false);
								}
								actions = null;
							}
							anyVMCollection.SetIsConnected(vmds.VmName, flag);
						});
					}
					catch (Exception value)
					{
						log.Error(value);
					}
				});
			}
			Interlocked.Exchange(ref _syncCheckIsConnected, 0);
		}
	}
}
