namespace VmBlueStacksBase
{
	public class Devices
	{
		public object ComPorts { get; set; }

		public Scsi Scsi { get; set; }

		public object NetworkAdapters { get; set; }

		public object VideoMonitor { get; set; }

		public Plan9 Plan9 { get; set; }

		public object FlexibleIov { get; set; }

		public object Keyboard { get; set; }
	}
}
