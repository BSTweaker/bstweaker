using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	public class BlueStacks4VM : AnyVM
	{
		public override IAnyVMInfo Info => info ?? (info = new BlueStacks4VMInfo(base.Name));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new BlueStacks4VMInfoPath(base.Name));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new BlueStacks4VMInfoProcess(base.Name));

		public override IAnyVMRun Run => run ?? (run = new BlueStacks4VMRun(base.Name));

		public override IAnyVMAdb Adb => adb ?? (adb = new BlueStacks4VMAdb(base.Name));

		public override IAnyVMCompress Compress => compress ?? (compress = new BlueStacks4VMCompress(base.Name));

		public override IAnyVMDevice Device => device ?? (device = new BlueStacks4VMDevice(base.Name));

		public BlueStacks4VM(string name)
			: base(name)
		{
			log.Debug("VM {0} ready", name);
		}
	}
}
