using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	internal class LDPlayer4VM : LDPlayerVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new LDPlayer4VMInfo(base.Name));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new LDPlayer4VMInfoPath(base.Name));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new LDPlayer4VMInfoProcess(base.Name));

		public override IAnyVMRun Run => run ?? (run = new LDPlayer4VMRun(base.Name));

		public override IAnyVMAdb Adb => adb ?? (adb = new LDPlayer4VMAdb(base.Name));

		public override IAnyVMCompress Compress => compress ?? (compress = new LDPlayer4VMCompress(base.Name));

		public override IAnyVMDevice Device => device ?? (device = new LDPlayer4VMDevice(base.Name));

		public LDPlayer4VM(string name)
			: base(name)
		{
		}
	}
}
