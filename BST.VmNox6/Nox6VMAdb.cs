using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using Helpers;
using Helpers.Adb;
using NLog;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMAdb : IAnyVMAdb
	{
		private string name;

		private string hostname = "127.0.0.1";

		private int port;

		private string su = "/system/xbin/su 0";

		protected string currentVmDir;

		private Logger log = LogManager.GetCurrentClassLogger();

		public string Hostname => hostname;

		public int Port
		{
			get
			{
				if (port == 0)
				{
					string path = Path.Combine(currentVmDir, name + ".vbox");
					if (File.Exists(path))
					{
						try
						{
							string input = File.ReadAllText(path);
							string pattern = "hostport=\"(\\d{5})\".*?guestport=\"5555\"";
							Match match = Regex.Match(input, pattern);
							if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
							{
								port = result;
							}
						}
						catch (Exception value)
						{
							log.Error(value);
						}
					}
				}
				return port;
			}
		}

		public string Su
		{
			get
			{
				return su;
			}
			set
			{
				su = value;
			}
		}

		public bool IsSpecificBusybox => false;

		public Nox6VMAdb(string name)
		{
			this.name = name;
			currentVmDir = new Nox6VM(name).InfoPath.CurrentVmDataDir;
		}

		public bool RunAsRoot(string cmd, out string answer, bool needLog = true)
		{
			return new AdbTcp(Hostname, Port).SendMessage(Su + " " + cmd, out answer, needLog);
		}

		public bool RunAsNoRoot(string cmd, out string answer, bool needLog = true)
		{
			return new AdbTcp(Hostname, Port).SendMessage(cmd ?? "", out answer, needLog);
		}

		public void ConnectAdb()
		{
			new AdbTcp(Hostname, Port).Connect();
		}

		public AdbState GetState()
		{
			return new AdbTcp(Hostname, Port).GetState();
		}

		public void OpenShell()
		{
			try
			{
				ProcessStartInfo startInfo = new ProcessStartInfo("cmd", string.Format("/k \"{0}\" -e -s {1}:{2} shell", AnyVMMain.Instance.InfoPath.AdbExe, Hostname, Port))
				{
					CreateNoWindow = false,
					RedirectStandardOutput = false,
					RedirectStandardError = false,
					UseShellExecute = true,
					WindowStyle = ProcessWindowStyle.Normal
				};
				Process p = Process.Start(startInfo);
				SpinWait.SpinUntil(() => p.MainWindowHandle != IntPtr.Zero, 1000);
				Thread.Sleep(100);
				NativeMethods.SetWindowText(p.MainWindowHandle, "Terminal session: " + name);
				log.Debug("Adb.Shell");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
