using System.Collections.Generic;
using System.Linq;
using NLog;

namespace VirtualMachines
{
	public abstract class AnyVMMain
	{
		private static AnyVMMain _instance;

		private readonly object _syncObject = new object();

		private static object _sLock = new object();

		private static Logger logS = LogManager.GetCurrentClassLogger();

		protected IAnyVMMainInfo anyVMMainInfo;

		protected IAnyVMMainInfoPath anyVMMainInfoPath;

		protected IAnyVMMainDevice anyVMMainDevice;

		protected Logger log = LogManager.GetCurrentClassLogger();

		public static AnyVMMain Instance => _instance;

		public abstract IAnyVMMainInfoPath InfoPath { get; }

		public abstract IAnyVMMainInfo Info { get; }

		public abstract IAnyVMMainDevice Device { get; }

		public static void SetEmulator(AnyVMMain anyVMMain)
		{
			_instance = anyVMMain;
		}

		public abstract IAnyVM CreateVM(string name);

		public abstract List<string> GetList();

		public abstract void InitAsm();

		public List<IAnyVM> GetListVM()
		{
			return GetList().Select((string name) => CreateVM(name)).Cast<IAnyVM>().ToList();
		}
	}
}
