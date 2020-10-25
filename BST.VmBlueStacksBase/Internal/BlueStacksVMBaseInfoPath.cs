using System;
using System.IO;
using System.Text.RegularExpressions;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseInfoPath : IAnyVMInfoPath
	{
		private string currentVmDataDir;

		private readonly BlueStacksVMBase vm;

		private int index;

		public int Index => index;

		public string CurrentVmDataDir => currentVmDataDir ?? (currentVmDataDir = Path.Combine(RegistryManager.Instance.DataDir, vm.Name));

		public string CurrentVmSystemDrive => new BstkVBoxNoLock(vm.Name).Machine.GetMedium("SATA", 0, 0).Location;

		public string CurrentVmDataDrive => new BstkVBoxNoLock(vm.Name).Machine.GetMedium("SATA", 1, 0).Location;

		public BlueStacksVMBaseInfoPath(BlueStacksVMBase vm)
		{
			this.vm = vm;
			Match match = Regex.Match(vm.Name, "_(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}
	}
}
