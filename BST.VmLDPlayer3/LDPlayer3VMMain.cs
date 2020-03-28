using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	public class LDPlayer3VMMain : LDPlayerVMBaseMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new LDPlayer3VMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new LDPlayer3VMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new LDPlayer3VMMainDevice());

		public override IAnyVM CreateVM(string name)
		{
			return new LDPlayer3VM(name);
		}

		public override void InitAsm()
		{
		}
	}
}
