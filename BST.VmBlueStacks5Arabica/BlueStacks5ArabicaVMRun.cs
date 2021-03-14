using System;
using System.Diagnostics;
using System.IO;
using VirtualMachines;
using VmBlueStacksBase.Internal;
using VmBlueStacksBase.Pipe;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMRun : BlueStacksVMBaseRun
	{
		public BlueStacks5ArabicaVMRun(BlueStacksVMBase vm)
			: base(vm)
		{
		}

		public override bool StartVM()
		{
			bool flag = false;
			try
			{
				ProcessStartInfo startInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "HD-Player.exe"), "--vmname " + vm.Name);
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

		public override bool StopVM()
		{
			BlueStacksPipeArabica blueStacksPipeArabica = new BlueStacksPipeArabica(vm.Name);
			byte[] command = new byte[8] { 8, 0, 0, 0, 100, 0, 0, 0 };
			bool flag = blueStacksPipeArabica.SendCommand(command);
			log.Debug("Stop vm {0} {1}", vm.Name, flag);
			return flag;
		}
	}
}
