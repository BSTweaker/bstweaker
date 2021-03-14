using System;
using System.Diagnostics;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseRun : IAnyVMRun
	{
		protected readonly BlueStacksVMBase vm;

		protected readonly Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacksVMBaseRun(BlueStacksVMBase vm)
		{
			this.vm = vm;
		}

		public virtual bool StartVM()
		{
			bool flag = false;
			try
			{
				ProcessStartInfo startInfo = new ProcessStartInfo(RegistryManager.Instance.PartnerExePath, "-vmname " + vm.Name);
				using (Process process = new Process
				{
					StartInfo = startInfo
				})
				{
					flag = process.Start();
				}
				log.Debug("Start vm {0} {1}", vm.Name, flag);
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return flag;
		}

		public virtual bool StopVM()
		{
			bool flag = new BlueStacksVMBaseHttpEx(Method.GET, PortType.PartnerServerPort, vm.Name, "stopInstance").Send().Contains("{\"success\":true}");
			log.Debug("Stop vm {0} {1}", vm.Name, flag);
			return flag;
		}

		public bool RestartVm(int waitingTime)
		{
			throw new NotImplementedException();
		}
	}
}
