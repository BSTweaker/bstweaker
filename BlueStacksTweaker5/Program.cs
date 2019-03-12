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
			if (!onlyInstance)
			{
				Thread.Sleep(1000);
			}
			if (onlyInstance)
			{
				string[] array = new string[2] { "bs", "bs2" };
				string[] array2 = new string[6] { "Microsoft.Threading.Tasks", "Microsoft.Threading.Tasks.Extensions", "Microsoft.Threading.Tasks.Extensions.Desktop", "System.IO", "System.Runtime", "System.Threading.Tasks" };
				string[] array3 = array;
				foreach (string text in array3)
				{
					if (!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DLLs", text + ".dll")) && !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text + ".dll")))
					{
						MessageBox.Show("Please unpack all files from archive! (" + text + ".dll not found)");
						Environment.Exit(1);
						Application.Exit();
					}
				}
				array3 = array2;
				foreach (string text2 in array3)
				{
					if (!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DLLs", text2 + ".dll")) && !File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text2 + ".dll")))
					{
						MessageBox.Show("Please unpack all files from archive! (" + text2 + ".dll not found)");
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
