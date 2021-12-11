namespace VmBlueStacksBase
{
	public interface IHcsSystem
	{
		string Owner { get; set; }

		SchemaVersion SchemaVersion { get; set; }

		bool ShouldTerminateOnLastHandleClosed { get; set; }

		VirtualMachine VirtualMachine { get; set; }
	}
}
