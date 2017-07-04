using System;
using System.Diagnostics;

namespace bs
{
	public class Cmd
	{
		private ProcessStartInfo psi;

		public Cmd(string workingDirectory, string fileName, string arguments)
		{
			psi = new ProcessStartInfo
			{
				WorkingDirectory = workingDirectory,
				FileName = fileName,
				Arguments = arguments,
				CreateNoWindow = false,
				RedirectStandardOutput = false,
				RedirectStandardError = false,
				UseShellExecute = true,
				WindowStyle = ProcessWindowStyle.Normal
			};
		}

		public Cmd(string fileName, string arguments)
		{
			psi = new ProcessStartInfo
			{
				WorkingDirectory = Info.InstallDir,
				FileName = fileName,
				Arguments = arguments,
				CreateNoWindow = false,
				RedirectStandardOutput = false,
				RedirectStandardError = false,
				UseShellExecute = true,
				WindowStyle = ProcessWindowStyle.Normal
			};
		}

		public Cmd(string fileName, string arguments, ProcessWindowStyle processWindowStyle)
		{
			psi = new ProcessStartInfo
			{
				WorkingDirectory = Info.InstallDir,
				FileName = fileName,
				Arguments = arguments,
				CreateNoWindow = false,
				RedirectStandardOutput = false,
				RedirectStandardError = false,
				UseShellExecute = true,
				WindowStyle = processWindowStyle
			};
		}

		public Cmd(string fileName)
		{
			psi = new ProcessStartInfo
			{
				WorkingDirectory = Info.InstallDir,
				FileName = fileName,
				CreateNoWindow = false,
				RedirectStandardOutput = false,
				RedirectStandardError = false,
				UseShellExecute = true,
				WindowStyle = ProcessWindowStyle.Normal
			};
		}

		public bool Run()
		{
			bool result = true;
			try
			{
				Process.Start(psi);
				new Log(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), true, LogLevel.L_4).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e).Write();
				result = false;
			}
			return result;
		}

		public static bool KillProcess(string ProcessName)
		{
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				try
				{
					if (!string.IsNullOrEmpty(process.ProcessName) && process.ProcessName.Contains(ProcessName))
					{
						if (process.Id == Process.GetCurrentProcess().Id)
						{
							new Log(S.ACTION.NO_NEED_KILL, process.ProcessName, true, LogLevel.L_0).Write();
							continue;
						}
						new Log(S.ACTION.TRY_TO_KILL, process.ProcessName, true, LogLevel.L_0).Write();
						process.Kill();
						process.WaitForExit(1000);
						new Log(S.ACTION.KILL, process.ProcessName, true, LogLevel.L_0).Write();
					}
				}
				catch (Exception e)
				{
					new LogCatch(S.ACTION.KILL, process, e).Write();
					return false;
				}
			}
			new Log(S.ACTION.KILL, true, LogLevel.L_4).Write();
			return true;
		}

		public static string ProcessStartWithRedirectStandardOutput(string FileName, string Arguments)
		{
			string result = string.Empty;
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = FileName;
					process.StartInfo.Arguments = Arguments;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.RedirectStandardError = true;
					process.StartInfo.UseShellExecute = false;
					process.Start();
					result = process.StandardOutput.ReadToEnd().Trim();
				}
			}
			catch (Exception e)
			{
				new LogCatch("Start", e).Write();
			}
			return result;
		}
	}
}
