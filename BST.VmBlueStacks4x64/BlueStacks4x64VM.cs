using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x64
{
	internal class BlueStacks4x64VM : BlueStacksVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks4x64VMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks4x64VMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks4x64VMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks4x64VMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks4x64VMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks4x64VMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks4x64VMDevice(this));

		public BlueStacks4x64VM(string name)
			: base(name)
		{
		}
	}
}
