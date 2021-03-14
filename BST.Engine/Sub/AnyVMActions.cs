using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using VmBlueStacksBase;

namespace Engine.Sub
{
	public class AnyVMActions
	{
		private readonly AnyVMCollection anyVMCollection;

		private int delayBetweenStart = 5000;

		private bool syncBatchOperation;

		private Logger log = LogManager.GetCurrentClassLogger();

		public bool SyncBatchOperation
		{
			get
			{
				return syncBatchOperation;
			}
			set
			{
				if (value != syncBatchOperation)
				{
					syncBatchOperation = value;
					OnSyncBatchOperationPropertyChanged(this, new EventArgsBool(value));
				}
			}
		}

		public event EventHandler<EventArgsBool> SyncBatchOperationPropertyChanged;

		private void OnSyncBatchOperationPropertyChanged(object sender, EventArgsBool e)
		{
			this.SyncBatchOperationPropertyChanged?.Invoke(sender, e);
		}

		public AnyVMActions(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
		}

		private bool DoFunc(Func<bool> func, string name, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			flag = func();
			log.Info(string.Format("VM.{0}:{1}:{2}", comment, name, flag));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool StartVM(string name)
		{
			return DoFunc(anyVMCollection.GetRun(name).StartVM, name, "Start");
		}

		public bool StopVM(string name)
		{
			return DoFunc(anyVMCollection.GetRun(name).StopVM, name, "Stop");
		}

		public void MultiStartVM(IEnumerable<string> names)
		{
			BatchOperation(Task.Factory.StartNew(() =>
			{
				foreach (string name in names)
				{
					StartVM(name);
					if (names.Count() > 0 && name != names.Last())
					{
						Thread.Sleep(delayBetweenStart);
					}
				}
			}));
		}

		public void MultiStopVM(IEnumerable<string> names)
		{
			BatchOperation(Task.Factory.StartNew(() =>
			{
				foreach (string name in names)
				{
					StopVM(name);
				}
			}));
		}

		private async void BatchOperation(Task task)
		{
			if (!SyncBatchOperation)
			{
				SyncBatchOperation = true;
				await task;
				SyncBatchOperation = false;
			}
		}

		public void OpenShell(string name)
		{
			if (anyVMCollection.GetIsConnected(name))
			{
				anyVMCollection.GetAdb(name).OpenShell();
				log.Info("Adb.Shell:{0}", name);
			}
		}

		public void RunAsNoRoot(string name, string cmd)
		{
			if (anyVMCollection.GetIsConnected(name))
			{
				anyVMCollection.GetAdb(name).RunAsNoRoot(cmd, out var answer, false);
				log.Info("Adb.Shell:{0}:{1}", name, answer);
			}
		}

		public void RunAsRoot(string name, string cmd)
		{
			if (anyVMCollection.GetIsConnected(name))
			{
				anyVMCollection.GetAdb(name).RunAsRoot(cmd, out var answer, false);
				log.Info("Adb.Shell:{0}:{1}", name, answer);
			}
		}

		public void ForceKill()
		{
			if (!(anyVMCollection.GetMainDevice() is BlueStacksVMBaseMainDevice blueStacksVMBaseMainDevice))
			{
				return;
			}
			IEnumerable<string> names = anyVMCollection.AnyVmsList.Where((AnyVMDataSet vm) => vm.IsRunning).Select((AnyVMDataSet vm) => vm.VmName);
			MultiStopVM(names);
			for (int num = 0; num < 60; num++)
			{
				if (!anyVMCollection.AnyVmsList.Any((AnyVMDataSet vm) => vm.IsRunning))
				{
					break;
				}
				Thread.Sleep(1000);
				if (num % 6 == 0)
				{
					log.Info("Waiting {0}/10", num / 6 + 1);
					anyVMCollection.AnyVmsList.Where((AnyVMDataSet vm) => vm.IsRunning).Select((AnyVMDataSet vm) => vm.VmName).ToList()
						.ForEach((string name) =>
						{
							StopVM(name);
						});
				}
			}
			blueStacksVMBaseMainDevice.ForceKill();
			log.Info("Force Kill.End");
			anyVMCollection.SetIsBusy(false);
		}

		public void SendRequest(string name, string input)
		{
			if (!name.StartsWith(BlueStacksVMBaseMain.DefaultName, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			try
			{
				if (!string.IsNullOrEmpty(input.Trim()))
				{
					ParseHttp(input, out var method, out var port, out var args, out var data);
					string argument = new BlueStacksVMBaseHttpEx(method, port, name, args, data).Send();
					log.Info("Request:{0}:{1}", name, argument);
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		private void ParseHttp(string input, out Method method, out PortType port, out string args, out string data)
		{
			input = input.Trim();
			port = PortType.BstAdbPort;
			if (Regex.IsMatch(input, "\\[GET\\]"))
			{
				method = Method.GET;
			}
			else
			{
				method = Method.POST;
			}
			Match match = Regex.Match(input, "\\[(\\d{1})\\]");
			if (match.Success)
			{
				int num = Convert.ToInt32(match.Groups[1].Value);
				if (num >= 0 && num < Enum.GetNames(typeof(PortType)).Length)
				{
					port = (PortType)num;
				}
			}
			input = Regex.Replace(input, "\\[.*]", "");
			if (input.Contains("?"))
			{
				args = input.Split('?')[0];
				data = input.Split('?')[1];
			}
			else
			{
				args = input;
				data = null;
			}
		}
	}
}
