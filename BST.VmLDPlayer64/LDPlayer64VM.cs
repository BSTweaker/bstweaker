using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LDPlayer64VM : LDPlayerVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new LDPlayer64VMInfo(base.Name));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new LDPlayer64VMInfoPath(base.Name));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new LDPlayer64VMInfoProcess(base.Name));

		public override IAnyVMRun Run => run ?? (run = new LDPlayer64VMRun(base.Name));

		public override IAnyVMAdb Adb => adb ?? (adb = new LDPlayer64VMAdb(base.Name));

		public override IAnyVMCompress Compress => compress ?? (compress = new LDPlayer64VMCompress(base.Name));

		public override IAnyVMDevice Device => device ?? (device = new LDPlayer64VMDevice(base.Name));

		public LDPlayer64VM(string name)
			: base(name)
		{
		}
	}
}
