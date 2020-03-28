using System.Collections.Generic;
using NLog;

namespace VirtualMachines
{
	public abstract class AnyVM : IAnyVM
	{
		protected IAnyVMInfo info;

		protected IAnyVMInfoPath infoPath;

		protected IAnyVMInfoProcess infoProcess;

		protected IAnyVMRun run;

		protected IAnyVMAdb adb;

		protected IAnyVMCompress compress;

		protected IAnyVMDevice device;

		protected IAnyVMDeviceExtend deviceExtend;

		protected Logger log = LogManager.GetCurrentClassLogger();

		public string Name { get; set; }

		public abstract IAnyVMInfo Info { get; }

		public abstract IAnyVMInfoPath InfoPath { get; }

		public abstract IAnyVMInfoProcess InfoProcess { get; }

		public abstract IAnyVMRun Run { get; }

		public abstract IAnyVMAdb Adb { get; }

		public abstract IAnyVMCompress Compress { get; }

		public abstract IAnyVMDevice Device { get; }

		public virtual IAnyVMDeviceExtend DeviceExtend { get; }

		private AnyVM()
		{
		}

		protected AnyVM(string name)
		{
			Name = name;
		}

		public override bool Equals(object obj)
		{
			if (obj is AnyVM anyVM)
			{
				return Name == anyVM.Name;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return 539060726 + EqualityComparer<string>.Default.GetHashCode(Name);
		}
	}
}
