namespace VmBlueStacksBase
{
	public class Attachment
	{
		public string Type { get; set; }

		public string Path { get; set; }

		public bool ReadOnly { get; set; }

		public string CachingMode { get; set; }

		public bool ShouldSerializeReadOnly()
		{
			return ReadOnly;
		}
	}
}
