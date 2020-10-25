using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x64Hyper
{
	internal class BlueStacks4x64HyperVM : BlueStacksVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks4x64HyperVMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks4x64HyperVMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks4x64HyperVMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks4x64HyperVMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks4x64HyperVMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks4x64HyperVMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks4x64HyperVMDevice(this));

		public BlueStacks4x64HyperVM(string name)
			: base(name)
		{
		}
	}
}
