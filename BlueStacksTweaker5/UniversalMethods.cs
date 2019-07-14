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
			if (!Global.Instance.WorkerCheckUpdate.IsBusy)
			{
				Global.Instance.WorkerCheckUpdate = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Instance.WorkerCheckUpdate.DoWork += MethodDoWork;
				Global.Instance.WorkerCheckUpdate.RunWorkerCompleted += MethodRunWorkerCompleted;
				Global.Instance.WorkerCheckUpdate.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerUniversal(DoWorkEventHandler MethodDoWork, object ArgumentForRunWorker = null)
		{
			if (!Global.Instance.Worker.IsBusy)
			{
				Global.Instance.Worker = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Instance.Worker.DoWork += MethodDoWork;
				Global.Instance.Worker.RunWorkerCompleted += workerEnd;
				Global.Instance.WorkerBusy = true;
				Global.Instance.Worker.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		public static void workerEnd(object sender, RunWorkerCompletedEventArgs e)
		{
			Global.Instance.WorkerBusy = false;
		}
	}
}
