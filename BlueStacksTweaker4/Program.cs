using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace BlueStacksTweaker4
{
	internal static class Program
	{
		private static bool onlyInstance;

		private static Mutex mtx = new Mutex(true, "BSTweaker2", out onlyInstance);

		[STAThread]
		private static void Main()
		{
			if (onlyInstance)
			{
				if (!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bs.dll")))
				{
					MessageBox.Show("Please unpack all files from archive! (bs.dll not found)");
					Environment.Exit(1);
					Application.Exit();
				}
				if (!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bs2.dll")))
				{
					MessageBox.Show("Please unpack all files from archive! (bs2.dll not found)");
					Environment.Exit(1);
					Application.Exit();
				}
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new MainForm());
				GC.KeepAlive(mtx);
			}
			else
			{
				MessageBox.Show("Application has already running", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
	}
}
