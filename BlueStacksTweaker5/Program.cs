using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace BlueStacksTweaker5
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
				string[] array = new string[9] { "bs", "bs2", "Ionic.Zip", "Microsoft.Threading.Tasks", "Microsoft.Threading.Tasks.Extensions", "Microsoft.Threading.Tasks.Extensions.Desktop", "System.IO", "System.Runtime", "System.Threading.Tasks" };
				foreach (string text in array)
				{
					if (!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DLLs", text + ".dll")) && !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text + ".dll")))
					{
						MessageBox.Show("Please unpack all files from archive! (" + text + ".dll not found)");
						Environment.Exit(1);
						Application.Exit();
					}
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
