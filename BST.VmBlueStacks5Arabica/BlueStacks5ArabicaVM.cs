using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVM : BlueStacksVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks5ArabicaVMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks5ArabicaVMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks5ArabicaVMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks5ArabicaVMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks5ArabicaVMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks5ArabicaVMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks5ArabicaVMDevice(this));

		public BlueStacks5ArabicaVM(string name)
			: base(name)
		{
		}
	}
}
