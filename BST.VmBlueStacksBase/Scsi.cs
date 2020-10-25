using Newtonsoft.Json;

namespace VmBlueStacksBase
{
	public class Scsi
	{
		[JsonProperty(PropertyName = "Boot Disk Controller")]
		public BootDiskController BootDiskController { get; set; }
	}
}
