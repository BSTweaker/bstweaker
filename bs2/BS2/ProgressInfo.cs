namespace BS2
{
	public class ProgressInfo
	{
		public long TransferredBytes { get; private set; }

		public long Length { get; private set; }

		public string FileName { get; set; }

		public int Percent
		{
			get
			{
				if (Length <= 0)
				{
					return 0;
				}
				return (int)(TransferredBytes * 100 / Length);
			}
		}

		public string TransferredBytesFromTotalBytes
		{
			get
			{
				return string.Format("{0:#,0}B/{1:#,0}B ", TransferredBytes, Length);
			}
		}

		public ProgressInfo(long transferredBytes, long length)
		{
			TransferredBytes = transferredBytes;
			Length = length;
		}
	}
}
