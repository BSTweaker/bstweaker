using Newtonsoft.Json;

namespace VmBlueStacksBase
{
	public class Attachments
	{
		[JsonProperty(PropertyName = "0")]
		public Attachment Port_0 { get; set; }

		[JsonProperty(PropertyName = "1")]
		public Attachment Port_1 { get; set; }

		[JsonProperty(PropertyName = "2")]
		public Attachment Port_2 { get; set; }

		[JsonProperty(PropertyName = "3")]
		public Attachment Port_3 { get; set; }
	}
}
