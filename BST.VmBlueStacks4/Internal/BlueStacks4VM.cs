using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	public class BlueStacks4VM : AnyVM
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks4VMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks4VMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks4VMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks4VMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks4VMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks4VMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks4VMDevice(this));

		public BlueStacks4VM(string name)
			: base(name)
		{
			log.Debug("VM {0} ready", name);
		}
	}
}
