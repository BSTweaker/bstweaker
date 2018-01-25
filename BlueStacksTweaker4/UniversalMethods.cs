using System.ComponentModel;
using bs;

namespace BlueStacksTweaker4
{
	public static class UniversalMethods
	{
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
				Global.Worker.RunWorkerCompleted += MethodRunWorkerCompleted;
				Global.Worker.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerUniversal(DoWorkEventHandler MethodDoWork, ProgressChangedEventHandler MethodProgressChanged, object ArgumentForRunWorker = null)
		{
			if (!Global.Worker.IsBusy)
			{
				Global.Worker = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Worker.DoWork += MethodDoWork;
				Global.Worker.ProgressChanged += MethodProgressChanged;
				Global.Worker.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerUniversal(DoWorkEventHandler MethodDoWork, ProgressChangedEventHandler MethodProgressChanged, RunWorkerCompletedEventHandler MethodRunWorkerCompleted, object ArgumentForRunWorker = null)
		{
			if (!Global.Worker.IsBusy)
			{
				Global.Worker = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Worker.DoWork += MethodDoWork;
				Global.Worker.ProgressChanged += MethodProgressChanged;
				Global.Worker.RunWorkerCompleted += MethodRunWorkerCompleted;
				Global.Worker.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerFC(DoWorkEventHandler MethodDoWork, object ArgumentForRunWorker = null)
		{
			if (!Global.WorkerFC.IsBusy)
			{
				Global.WorkerFC = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.WorkerFC.DoWork += MethodDoWork;
				Global.WorkerFC.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerFC(DoWorkEventHandler MethodDoWork, RunWorkerCompletedEventHandler MethodRunWorkerCompleted, object ArgumentForRunWorker = null)
		{
			if (!Global.WorkerFC.IsBusy)
			{
				Global.WorkerFC = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.WorkerFC.DoWork += MethodDoWork;
				Global.WorkerFC.RunWorkerCompleted += MethodRunWorkerCompleted;
				Global.WorkerFC.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerFC(DoWorkEventHandler MethodDoWork, ProgressChangedEventHandler MethodProgressChanged, RunWorkerCompletedEventHandler MethodRunWorkerCompleted, object ArgumentForRunWorker = null)
		{
			if (!Global.WorkerFC.IsBusy)
			{
				Global.WorkerFC = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.WorkerFC.DoWork += MethodDoWork;
				Global.WorkerFC.ProgressChanged += MethodProgressChanged;
				Global.WorkerFC.RunWorkerCompleted += MethodRunWorkerCompleted;
				Global.WorkerFC.RunWorkerAsync(ArgumentForRunWorker);
			}
		}

		internal static void WorkerCounter(DoWorkEventHandler MethodDoWork, ProgressChangedEventHandler MethodProgressChanged, RunWorkerCompletedEventHandler MethodRunWorkerCompleted, object ArgumentForRunWorker = null)
		{
			if (!Global.WorkerCounter.IsBusy)
			{
				Global.WorkerCounter = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.WorkerCounter.DoWork += MethodDoWork;
				Global.WorkerCounter.ProgressChanged += MethodProgressChanged;
				Global.WorkerCounter.RunWorkerCompleted += MethodRunWorkerCompleted;
				Global.WorkerCounter.RunWorkerAsync(ArgumentForRunWorker);
			}
		}
	}
}
