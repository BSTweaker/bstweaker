using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	public class LDPlayer64VMMain : LDPlayerVMBaseMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new LDPlayer64VMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new LDPlayer64VMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new LDPlayer64VMMainDevice());

		public override IAnyVM CreateVM(string name)
		{
			return new LDPlayer64VM(name);
		}

		public override void InitAsm()
		{
		}
	}
}
