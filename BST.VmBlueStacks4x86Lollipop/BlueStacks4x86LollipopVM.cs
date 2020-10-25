using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x86Lollipop
{
	internal class BlueStacks4x86LollipopVM : BlueStacksVMBase
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks4x86LollipopVMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks4x86LollipopVMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks4x86LollipopVMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks4x86LollipopVMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks4x86LollipopVMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks4x86LollipopVMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks4x86LollipopVMDevice(this));

		public BlueStacks4x86LollipopVM(string name)
			: base(name)
		{
		}
	}
}
