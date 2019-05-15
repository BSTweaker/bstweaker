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
				WorkingDirectory = RegistryManager.Instance.InstallDir,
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
				WorkingDirectory = RegistryManager.Instance.InstallDir,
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
				WorkingDirectory = RegistryManager.Instance.InstallDir,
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
				Logs.L_4(S.Action.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), true);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.RUN, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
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
							Logs.L_00(S.Action.NoNeedKill, process.ProcessName, true);
							continue;
						}
						Logs.L_00(S.Action.TryToKill, process.ProcessName, true);
						process.Kill();
						process.WaitForExit(1000);
						Logs.L_4(S.Action.Kill, process.ProcessName, true);
					}
				}
				catch (Exception e)
				{
					Logs.E(S.Catch.Kill, process, e);
					return false;
				}
			}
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
				Logs.E("Start", e);
			}
			return result;
		}
	}
}
