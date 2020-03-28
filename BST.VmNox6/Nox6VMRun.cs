using System;
using NLog;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMRun : IAnyVMRun
	{
		private string name;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public Nox6VMRun(string name)
		{
			this.name = name;
		}

		public bool RestartVm(int timeOut)
		{
			throw new NotImplementedException();
		}

		public bool StartVM()
		{
			bool flag = string.IsNullOrEmpty(new NoxC(name).Run("launch"));
			log.Debug(flag);
			return flag;
		}

		public bool StopVM()
		{
			bool flag = string.IsNullOrEmpty(new NoxC(name).Run("quit"));
			log.Debug(flag);
			return flag;
		}
	}
}
