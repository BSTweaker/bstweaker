using System;
using System.Collections.Generic;
using System.Linq;
using Engine.Sub;
using NLog;
using VirtualMachines;

namespace Engine
{
	public class AnyVMMainDevice
	{
		private IAnyVMMainDevice device;

		private AnyVMCollection anyVMCollection;

		private Logger log = LogManager.GetCurrentClassLogger();

		public AnyVMMainDevice(IAnyVMMainDevice device, AnyVMCollection anyVMCollection)
		{
			this.device = device;
			this.anyVMCollection = anyVMCollection;
		}

		private bool DoFunc<T>(Func<T, bool> func, T args, string comment) where T : class
		{
			if (anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsBusy))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(true);
			bool flag = false;
			flag = func(args);
			log.Info(string.Format("VM.{0}:{1}", comment, flag));
			anyVMCollection.SetIsBusy(false);
			return flag;
		}

		private bool DoFunc(Func<string, bool> func, string name, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			flag = func(name);
			log.Info(string.Format("VM.{0}:{1}:{2}", comment, name, flag));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool CreateVM(string ver, string arch)
		{
			int.TryParse(ver, out var result);
			VmCreateParam args = new VmCreateParam
			{
				AndroidVersion = result,
				Arch = arch
			};
			return DoFunc(device.CreateVM, args, "Create");
		}

		public bool DeleteVM(string name)
		{
			return DoFunc(device.DeleteVM, name, "Delete");
		}

		public void MultiDeleteVM(IEnumerable<string> names)
		{
			foreach (string name in names)
			{
				DeleteVM(name);
			}
		}
	}
}
