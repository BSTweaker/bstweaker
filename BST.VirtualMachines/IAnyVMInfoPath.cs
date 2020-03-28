namespace VirtualMachines
{
	public interface IAnyVMInfoPath
	{
		string CurrentVmDataDir { get; }

		string CurrentVmSystemDrive { get; }

		string CurrentVmDataDrive { get; }
	}
}
