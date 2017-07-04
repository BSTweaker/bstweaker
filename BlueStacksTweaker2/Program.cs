using System;
using System.Threading;
using System.Windows.Forms;

namespace BlueStacksTweaker2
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
