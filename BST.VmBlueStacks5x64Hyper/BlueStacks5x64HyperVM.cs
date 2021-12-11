using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5x64Hyper
{
	internal class BlueStacks5x64HyperVM : BlueStacksVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks5x64HyperVMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks5x64HyperVMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks5x64HyperVMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks5x64HyperVMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks5x64HyperVMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks5x64HyperVMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks5x64HyperVMDevice(this));

		public BlueStacks5x64HyperVM(string name)
			: base(name)
		{
		}
	}
}
