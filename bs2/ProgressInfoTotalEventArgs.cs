using System;

namespace bs2
{
	public class ProgressInfoTotalEventArgs : EventArgs
	{
		public int CurrentFileCounter { get; private set; }

		public int TotalFilesCount { get; private set; }

		public int PercentTotal
		{
			get
			{
				int num = ((TotalFilesCount > 0) ? (CurrentFileCounter * 100 / TotalFilesCount) : 0);
				if (num <= 100)
				{
					return num;
				}
				return 100;
			}
		}

		public ProgressInfoTotalEventArgs(int currentFileCounter, int totalFilesCount)
		{
			CurrentFileCounter = currentFileCounter;
			TotalFilesCount = totalFilesCount;
		}
	}
}
