using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LDPlayer3VM : LDPlayerVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new LDPlayer3VMInfo(base.Name));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new LDPlayer3VMInfoPath(base.Name));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new LDPlayer3VMInfoProcess(base.Name));

		public override IAnyVMRun Run => run ?? (run = new LDPlayer3VMRun(base.Name));

		public override IAnyVMAdb Adb => adb ?? (adb = new LDPlayer3VMAdb(base.Name));

		public override IAnyVMCompress Compress => compress ?? (compress = new LDPlayer3VMCompress(base.Name));

		public override IAnyVMDevice Device => device ?? (device = new LDPlayer3VMDevice(base.Name));

		public LDPlayer3VM(string name)
			: base(name)
		{
		}
	}
}
