using System;
using Helpers;
using NLog;
using VirtualMachines;

namespace Engine.Sub
{
	public class AnyVMCompress
	{
		private readonly AnyVMCollection anyVMCollection;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsVmProgress> ProgressChanged;

		private void OnProgressChanged(object sender, EventArgsVmProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public AnyVMCompress(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
		}

		public bool DriveZeroFill(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			try
			{
				if (anyVMCollection.GetIsConnected(name))
				{
					IAnyVMCompress compress = anyVMCollection.GetCompress(name);
					compress.ProgressChanged += (object o, Helpers.EventArgsProgress e) =>
					{
						OnProgressChanged(o, new EventArgsVmProgress(name, e.Percent));
					};
					compress.ZeroAdd();
					flag = true;
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Prepare:{0}:{1}", name, flag);
			OnProgressChanged(this, new EventArgsVmProgress(name, 100));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool DriveCompress(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			try
			{
				if (!anyVMCollection.GetInfoProcess(name).IsProcessRunning)
				{
					IAnyVMCompress compress = anyVMCollection.GetCompress(name);
					compress.ProgressChanged += (object o, Helpers.EventArgsProgress e) =>
					{
						OnProgressChanged(o, new EventArgsVmProgress(name, e.Percent));
					};
					compress.Compress();
					flag = true;
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Compress:{0}:{1}", name, flag);
			OnProgressChanged(this, new EventArgsVmProgress(name, 100));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}
	}
}
