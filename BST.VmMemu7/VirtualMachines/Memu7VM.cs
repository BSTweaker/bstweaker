using VmMemu7.Internal;

namespace VirtualMachines
{
	public class Memu7VM : AnyVM
	{
		public override IAnyVMInfo Info => info ?? (info = new Memu7VMInfo(this));

		public override IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = new Memu7VMInfoPath(this));

		public override IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = new Memu7VMInfoProcess(this));

		public override IAnyVMRun Run => run ?? (run = new Memu7VMRun(this));

		public override IAnyVMAdb Adb => adb ?? (adb = new Memu7VMAdb(this));

		public override IAnyVMCompress Compress => compress ?? (compress = new Memu7VMCompress(this));

		public override IAnyVMDevice Device => device ?? (device = new Memu7VMDevice(this));

		public override IAnyVMDeviceExtend DeviceExtend => deviceExtend ?? (deviceExtend = (IAnyVMDeviceExtend)Device);

		public Memu7VM(string name)
			: base(name)
		{
		}
	}
}
