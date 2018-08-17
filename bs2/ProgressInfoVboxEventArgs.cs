using System;

namespace bs2
{
	public class ProgressInfoVboxEventArgs : EventArgs
	{
		public int Percent { get; private set; }

		public ProgressInfoVboxEventArgs(int percent)
		{
			Percent = percent;
		}
	}
}
