using System;
using System.Diagnostics;
using System.IO;
using NLog;

namespace Helpers
{
	internal class Cports
	{
		private static string path;

		private static Logger log;

		static Cports()
		{
			log = LogManager.GetCurrentClassLogger();
			if (NativeMethods.IsOs64Bit())
			{
				path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "cports_x64.exe");
			}
			else
			{
				path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "cports_x86.exe");
			}
		}

		public static void CloseByPort(string hostname, int port)
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(path, string.Format("/close * * {0} {1}", hostname, port));
				processStartInfo.SetDefault();
				using (Process process = Process.Start(processStartInfo))
				{
					process.WaitForExit();
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
