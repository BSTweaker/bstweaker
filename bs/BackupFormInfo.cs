using System;

namespace bs
{
	public class BackupFormInfo
	{
		public DateTime Date { get; set; }

		public int Pp { get; set; }

		public string OrderName { get; set; }

		public int CountTotal { get; set; }

		public int iCountUsed { get; set; }

		public int NeedOpen { get; set; }

		public string sCountUsed
		{
			get
			{
				int num = ((CountTotal != 0) ? (iCountUsed * 100 / CountTotal) : 0);
				return iCountUsed + " (" + num + "%)";
			}
		}
	}
}
