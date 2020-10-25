using System;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseRun : IAnyVMRun
	{
		private string name;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public LDPlayerVMBaseRun(string name)
		{
			this.name = name;
		}

		public bool RestartVm(int timeOut)
		{
			throw new NotImplementedException();
		}

		public bool StartVM()
		{
			bool flag = string.IsNullOrEmpty(new LDPlayerC(name).Run("launch"));
			log.Debug(flag);
			return flag;
		}

		public bool StopVM()
		{
			bool flag = string.IsNullOrEmpty(new LDPlayerC(name).Run("quit"));
			log.Debug(flag);
			return flag;
		}
	}
}
