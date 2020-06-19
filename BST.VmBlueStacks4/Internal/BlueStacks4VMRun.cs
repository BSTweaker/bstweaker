using System;
using System.Diagnostics;
using NLog;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4VMRun : IAnyVMRun
	{
		private readonly BlueStacks4VM vm;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacks4VMRun(BlueStacks4VM vm)
		{
			this.vm = vm;
		}

		public bool StartVM()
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

		public bool StopVM()
		{
			bool flag = new BlueStacks4VMHttpEx(Method.GET, PortType.PartnerServerPort, vm.Name, "stopInstance").Send().Contains("{\"success\":true}");
			log.Debug("Stop vm {0} {1}", vm.Name, flag);
			return flag;
		}

		public bool RestartVm(int waitingTime)
		{
			throw new NotImplementedException();
		}
	}
}
