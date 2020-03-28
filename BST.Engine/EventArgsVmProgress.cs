namespace Engine
{
	public class EventArgsVmProgress : EventArgsProgress
	{
		public string VmName { get; }

		public EventArgsVmProgress(string vmName, int percent)
			: base(percent)
		{
			VmName = vmName;
		}
	}
}
