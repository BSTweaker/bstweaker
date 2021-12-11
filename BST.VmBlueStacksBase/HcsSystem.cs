namespace VmBlueStacksBase
{
	public class HcsSystem : IHcsSystem
	{
		public string Owner { get; set; }

		public SchemaVersion SchemaVersion { get; set; }

		public VirtualMachine VirtualMachine { get; set; }

		public bool ShouldTerminateOnLastHandleClosed { get; set; }
	}
}
