using VirtualMachines;
using VmBlueStacksBase;

namespace VmBlueStacks4x64Hyper
{
	public class BlueStacks4x64HyperVMMain : BlueStacksVMBaseMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new BlueStacks4x64HyperVMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new BlueStacks4x64HyperVMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new BlueStacks4x64HyperVMMainDevice());

		public BlueStacks4x64HyperVMMain(string oem)
			: base(oem)
		{
		}

		public override void InitAsm()
		{
		}

		public override IAnyVM CreateVM(string name)
		{
			return new BlueStacks4x64HyperVM(name);
		}
	}
}
