using System;
using System.Diagnostics;
using System.IO;
using VirtualMachines;
using VmBlueStacksBase;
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
				string text = (((AnyVMMain.Instance as BlueStacksVMBaseMain).Oem == "_arabica") ? "--vmname " : "--instance ");
				ProcessStartInfo startInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "HD-Player.exe"), text + " " + vm.Name);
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
			bool num = (AnyVMMain.Instance as BlueStacksVMBaseMain).Oem == "_arabica";
			BlueStacksPipeArabica blueStacksPipeArabica = new BlueStacksPipeArabica(num ? "" : ("bst_plr_" + vm.Name));
			byte[] command = ((!num) ? new byte[12]
			{
				208, 7, 0, 0, 12, 0, 0, 0, 0, 100,
				63, 182
			} : new byte[8] { 8, 0, 0, 0, 100, 0, 0, 0 });
			bool flag = blueStacksPipeArabica.SendCommand(command);
			log.Debug("Stop vm {0} {1}", vm.Name, flag);
			return flag;
		}
	}
}
