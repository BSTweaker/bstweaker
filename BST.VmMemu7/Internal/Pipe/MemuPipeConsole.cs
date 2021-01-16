using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Helpers;
using VirtualMachines;

namespace VmMemu7.Internal.Pipe
{
	public class MemuPipeConsole : MemuPipeBase
	{
		private string _memuConsoleFileName = Path.GetFileNameWithoutExtension(Memu7VMMainInfoPath.MemuConsole);

		private static string _memuConsolePath = Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, Memu7VMMainInfoPath.MemuConsole);

		private static string PipeName
		{
			get
			{
				if (File.Exists(_memuConsolePath))
				{
					FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(_memuConsolePath);
					if (versionInfo.FileMajorPart * 10 + versionInfo.FileMinorPart >= 72)
					{
						return "MEmuConsole_MEmu";
					}
				}
				return "MEmuConsole";
			}
		}

		private bool IsProcessRunning => Process.GetProcessesByName(_memuConsoleFileName).Any((Process p) => p != null);

		public MemuPipeConsole()
			: base(PipeName, false, false)
		{
			if (!IsProcessRunning)
			{
				StartMemuConsole();
			}
		}

		private void StartMemuConsole()
		{
			if (IsProcessRunning)
			{
				return;
			}
			try
			{
				Process process = Process.Start(new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, Memu7VMMainInfoPath.MemuConsole))
				{
					CreateNoWindow = false,
					RedirectStandardOutput = false,
					RedirectStandardError = false,
					UseShellExecute = true,
					WindowStyle = ProcessWindowStyle.Normal
				});
				DateTime now = DateTime.Now;
				while ((DateTime.Now - now).TotalSeconds < 10.0 && process.MainWindowHandle == IntPtr.Zero)
				{
					Thread.Sleep(100);
				}
				Thread.Sleep(100);
				NativeMethods.ShowWindowAsync(process.MainWindowHandle, 7);
				log.Debug("Console.Start");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
