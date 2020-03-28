using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VM : AnyVM
	{
		public override IAnyVMInfo Info => info ?? (info = new Nox6VMInfo(base.Name));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new Nox6VMInfoPath(base.Name));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new Nox6VMInfoProcess(base.Name));

		public override IAnyVMRun Run => run ?? (run = new Nox6VMRun(base.Name));

		public override IAnyVMAdb Adb => adb ?? (adb = new Nox6VMAdb(base.Name));

		public override IAnyVMCompress Compress => compress ?? (compress = new Nox6VMCompress(base.Name));

		public override IAnyVMDevice Device => device ?? (device = new Nox6VMDevice(base.Name));

		public Nox6VM(string name)
			: base(name)
		{
		}
	}
}
