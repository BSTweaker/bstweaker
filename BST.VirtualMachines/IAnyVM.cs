namespace VirtualMachines
{
	public interface IAnyVM
	{
		string Name { get; }

		IAnyVMInfo Info { get; }

		IAnyVMInfoPath InfoPath { get; }

		IAnyVMInfoProcess InfoProcess { get; }

		IAnyVMRun Run { get; }

		IAnyVMAdb Adb { get; }

		IAnyVMCompress Compress { get; }

		IAnyVMDevice Device { get; }

		IAnyVMDeviceExtend DeviceExtend { get; }
	}
}
