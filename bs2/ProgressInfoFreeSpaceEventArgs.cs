using System;

namespace bs2
{
	public class ProgressInfoFreeSpaceEventArgs : EventArgs
	{
		public long TotalSpace { get; private set; }

		public long FreeSpace { get; private set; }

		public int Percent
		{
			get
			{
				int num = (int)((TotalSpace > 0) ? (FreeSpace * 100 / TotalSpace) : 0);
				if (num <= 100)
				{
					return num;
				}
				return 100;
			}
		}

		public ProgressInfoFreeSpaceEventArgs(long freeSpace, long totalSpace)
		{
			FreeSpace = freeSpace;
			TotalSpace = totalSpace;
		}
	}
}
