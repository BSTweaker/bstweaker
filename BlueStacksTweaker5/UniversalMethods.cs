using System;
using System.ComponentModel;
using System.Threading.Tasks;
using bs;

namespace BlueStacksTweaker5
{
	public static class UniversalMethods
	{
		private static object lockTask = new object();

		public static Task WorkerAsync(Action action)
		{
			return Task.Factory.StartNew(() =>
			{
				lock (lockTask)
				{
					Global.Instance.WorkerBusy = true;
					action();
					Global.Instance.WorkerBusy = false;
				}
			});
		}

		internal static void WorkerUpd(DoWorkEventHandler MethodDoWork, RunWorkerCompletedEventHandler MethodRunWorkerCompleted, object ArgumentForRunWorker)
		{
			if (!Global.WorkerCheckUpdate.IsBusy)
			{
				Global.WorkerCheckUpdate = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.WorkerCheckUpdate.DoWork += MethodDoWork;
				Global.WorkerCheckUpdate.RunWorkerCompleted += MethodRunWorkerCompleted;
				Global.WorkerCheckUpdate.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerUniversal(DoWorkEventHandler MethodDoWork, object ArgumentForRunWorker = null)
		{
			if (!Global.Worker.IsBusy)
			{
				Global.Worker = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Worker.DoWork += MethodDoWork;
				Global.Worker.RunWorkerCompleted += workerEnd;
				Global.Instance.WorkerBusy = true;
				Global.Worker.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerUniversal(DoWorkEventHandler MethodDoWork, RunWorkerCompletedEventHandler MethodRunWorkerCompleted, object ArgumentForRunWorker = null)
		{
			if (!Global.Worker.IsBusy)
			{
				Global.Worker = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Worker.DoWork += MethodDoWork;
				Global.Worker.RunWorkerCompleted += (RunWorkerCompletedEventHandler)Delegate.Combine(MethodRunWorkerCompleted, new RunWorkerCompletedEventHandler(workerEnd));
				Global.Instance.WorkerBusy = true;
				Global.Worker.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		public static void workerEnd(object sender, RunWorkerCompletedEventArgs e)
		{
			Global.Instance.WorkerBusy = false;
		}
	}
}
