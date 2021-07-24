using System;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;
using NLog;

namespace Helpers
{
	public static class ProcessEx
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		public static Random Rnd = new Random();

		public static Process GetProcessByParam(string fileName, string pattern)
		{
			Process result = null;
			foreach (ManagementObject instance in new ManagementClass("Win32_Process").GetInstances())
			{
				if (instance["Name"].ToString().Equals(fileName, StringComparison.OrdinalIgnoreCase))
				{
					string text = (string)instance["CommandLine"];
					if (!string.IsNullOrEmpty(text) && Regex.Match(text, pattern).Success)
					{
						int.TryParse(instance["Handle"].ToString(), out var result2);
						result = Process.GetProcessById(result2);
						break;
					}
				}
			}
			return result;
		}

		public static bool KillProcess(string processName)
		{
			Process.GetProcesses().Where((Process p) => !string.IsNullOrEmpty(p.ProcessName) && p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase) && p.Id != Process.GetCurrentProcess().Id).ToList()
				.ForEach((Process p) =>
				{
					p.Kill();
				});
			return true;
		}

		public static bool KillProcesses(string processName)
		{
			Process.GetProcesses().Where((Process p) => !string.IsNullOrEmpty(p.ProcessName) && p.ProcessName.StartsWith(processName, StringComparison.OrdinalIgnoreCase) && p.Id != Process.GetCurrentProcess().Id).ToList()
				.ForEach((Process p) =>
				{
					p.Kill();
				});
			return true;
		}

		public static bool KillProcess(int pid)
		{
			if (pid == 0)
			{
				return false;
			}
			Process[] array = Process.GetProcesses().Where((Process p) => p.Id == pid && p.Id != Process.GetCurrentProcess().Id).ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				KillProcess(array[num]);
			}
			return true;
		}

		private static bool KillProcess(Process process)
		{
			try
			{
				process.Kill();
				process.WaitForExit();
			}
			catch (Exception argument)
			{
				log.Error("Kill", process, argument);
				return false;
			}
			return process.HasExited;
		}

		public static void CloseWindowNative(string processName)
		{
			Process process = Process.GetProcesses().Where((Process p) => !string.IsNullOrEmpty(p.ProcessName) && p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase) && p.Id != Process.GetCurrentProcess().Id).FirstOrDefault();
			try
			{
				if (process != null)
				{
					_ = process.MainWindowHandle;
					NativeMethods.CloseWindow(process.MainWindowHandle);
				}
			}
			catch
			{
			}
		}

		public static void KillProcessWithChild(string processName)
		{
			Process process = Process.GetProcesses().Where((Process p) => !string.IsNullOrEmpty(p.ProcessName) && p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase) && p.Id != Process.GetCurrentProcess().Id).FirstOrDefault();
			if (process != null)
			{
				KillChildProcesses(process.Id, process.ProcessName);
			}
		}

		private static void KillChildProcesses(int parentPid, string parentName = "")
		{
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select ProcessId, Name from Win32_Process where ParentProcessId=" + parentPid.ToString()))
			{
				using (ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get())
				{
					foreach (ManagementObject item in managementObjectCollection)
					{
						int parentPid2 = Convert.ToInt32(item["ProcessID"]);
						string parentName2 = item["Name"].ToString();
						KillChildProcesses(parentPid2, parentName2);
					}
				}
			}
			try
			{
				if (Process.GetProcesses().Any((Process x) => x.Id == parentPid))
				{
					log.Debug(string.Format("Try to Kill process:{0}:{1}", parentPid, parentName));
					KillProcess(parentPid);
				}
			}
			catch (ArgumentException)
			{
			}
		}
	}
}
