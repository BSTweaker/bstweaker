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
		private bool IsProcessRunning => Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Memu7VMMainInfoPath.MemuConsole)).Count() > 0;

		public MemuPipeConsole()
			: base("MEmuConsole", false, false)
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
				ProcessStartInfo startInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, Memu7VMMainInfoPath.MemuConsole))
				{
					CreateNoWindow = false,
					RedirectStandardOutput = false,
					RedirectStandardError = false,
					UseShellExecute = true,
					WindowStyle = ProcessWindowStyle.Normal
				};
				Process p = Process.Start(startInfo);
				SpinWait.SpinUntil(() => p.MainWindowHandle != IntPtr.Zero, 10000);
				Thread.Sleep(100);
				NativeMethods.ShowWindowAsync(p.MainWindowHandle, 7);
				log.Debug("Console.Start");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
