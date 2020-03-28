namespace VirtualMachines
{
	public interface IAnyVMMainInfo
	{
		string Version { get; }

		bool IsVersionSupport { get; }
	}
}
