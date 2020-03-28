using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	public class LDPlayer4VMMain : LDPlayerVMBaseMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new LDPlayer4VMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new LDPlayer4VMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new LDPlayer4VMMainDevice());

		public override IAnyVM CreateVM(string name)
		{
			return new LDPlayer4VM(name);
		}

		public override void InitAsm()
		{
		}
	}
}
