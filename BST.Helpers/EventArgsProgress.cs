using System;

namespace Helpers
{
	public class EventArgsProgress : EventArgs
	{
		private int percent;

		public int Percent
		{
			get
			{
				return percent;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				else if (value > 100)
				{
					value = 100;
				}
				percent = value;
			}
		}

		public EventArgsProgress(int percent)
		{
			Percent = percent;
		}
	}
}
