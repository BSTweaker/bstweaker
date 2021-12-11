using System;
using System.Diagnostics;
using System.IO;
using VirtualMachines;
using VmBlueStacksBase.Internal;
using VmBlueStacksBase.Pipe;

namespace VmBlueStacks5x64Hyper
{
	internal class BlueStacks5x64HyperVMRun : BlueStacksVMBaseRun
	{
		public BlueStacks5x64HyperVMRun(BlueStacksVMBase vm)
			: base(vm)
		{
		}

		public override bool StartVM()
		{
			bool flag = false;
			try
			{
				ProcessStartInfo startInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "HD-Player.exe"), "--instance " + vm.Name);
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
			BlueStacksPipeHyperNxt blueStacksPipeHyperNxt = new BlueStacksPipeHyperNxt("bst_plr_" + vm.Name);
			byte[] command = new byte[16]
			{
				208, 7, 0, 0, 16, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0
			};
			bool flag = blueStacksPipeHyperNxt.SendCommand(command);
			log.Debug("Stop vm {0} {1}", vm.Name, flag);
			return flag;
		}
	}
}
