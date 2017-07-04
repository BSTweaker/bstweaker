using System;
using System.Diagnostics;

namespace bs
{
	public static class VirtualBox
	{
		private static bool Run(string Param)
		{
			return new Cmd(P.FILE.EXE.HD_DATA_MANAGER, Param, ProcessWindowStyle.Normal).Run();
		}

		public static void SetRam(int Size)
		{
			bool flag = true;
			try
			{
				flag = Run(string.Format("-setRam {0}", Size));
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.RUN, e).Write();
			}
			new Log(S.ACTION.RAM, Size, flag, LogLevel.L_5).Write();
		}
	}
}
