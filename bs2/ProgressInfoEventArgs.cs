using System;

namespace bs2
{
	public class ProgressInfoEventArgs : EventArgs
	{
		public long TransferredBytes { get; private set; }

		public long Length { get; private set; }

		public string FileName { get; set; }

		public int Percent
		{
			get
			{
				int num = (int)((Length > 0) ? (TransferredBytes * 100 / Length) : 0);
				if (num < 0)
				{
					num = 0;
				}
				if (num > 100)
				{
					num = 100;
				}
				return num;
			}
		}

		public string TransferredBytesFromTotalBytes
		{
			get
			{
				return string.Format("{0:#,0}B/{1:#,0}B ", TransferredBytes, Length);
			}
		}

		public ProgressInfoEventArgs(string filename, long transferredBytes, long length)
		{
			FileName = filename;
			TransferredBytes = transferredBytes;
			Length = length;
		}
	}
}
