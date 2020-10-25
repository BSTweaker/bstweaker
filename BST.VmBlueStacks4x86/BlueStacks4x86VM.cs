using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x86
{
	internal class BlueStacks4x86VM : BlueStacksVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks4x86VMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks4x86VMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks4x86VMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks4x86VMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks4x86VMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks4x86VMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks4x86VMDevice(this));

		public BlueStacks4x86VM(string name)
			: base(name)
		{
		}
	}
}
