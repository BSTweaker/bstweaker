using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using Helpers;
using Helpers.Adb;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseAdb : IAnyVMAdb
	{
		protected readonly LDPlayerVMBase vm;

		private string hostname = "127.0.0.1";

		private int port;

		private string su = "";

		protected bool specificBusybox;

		private int index;

		private Logger log = LogManager.GetCurrentClassLogger();

		public string Hostname => hostname;

		public int Port
		{
			get
			{
				if (port == 0)
				{
					string path = Path.Combine(CurrentVmDir, "leidian.vbox");
					if (File.Exists(path))
					{
						try
						{
							string input = File.ReadAllText(path);
							string pattern = "hostport=\"(\\d{4})\".*?guestport=\"5555\"";
							Match match = Regex.Match(input, pattern);
							if (match.Success)
							{
								if (int.TryParse(match.Groups[1].Value, out var result))
								{
									port = result;
								}
							}
							else
							{
								port = 5555 + index * 2;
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

		public bool IsSpecificBusybox => specificBusybox;

		protected abstract string PathToLd { get; }

		protected abstract string CurrentVmDir { get; }

		public LDPlayerVMBaseAdb(LDPlayerVMBase vm)
		{
			this.vm = vm;
			Match match = Regex.Match(vm.Name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}

		public bool RunAsRoot(string cmd, out string answer, bool needLog = true)
		{
			if (IsSpecificBusybox)
			{
				cmd = cmd.Replace("busybox ", "");
			}
			return new AdbTcp(Hostname, Port).SendMessage(Su + " " + cmd, out answer, needLog);
		}

		public virtual bool RunAsNoRoot(string cmd, out string answer, bool needLog = true)
		{
			if (IsSpecificBusybox)
			{
				cmd = cmd.Replace("busybox ", "");
			}
			return new AdbTcp(Hostname, Port).SendMessage(cmd ?? "", out answer, needLog);
		}

		public virtual void ConnectAdb()
		{
			EnableAdbInSettings();
			new AdbTcp(Hostname, Port).Connect();
		}

		private void EnableAdbInSettings()
		{
			if ((vm.Device as LDPlayerVMBaseDevice).GetAdbDebug() < 1 && RunAdbd())
			{
				(vm.Device as LDPlayerVMBaseDevice).SetAdbDebug(1);
			}
		}

		private bool RunAdbd()
		{
			LD lD = new LD(vm.Name);
			lD.Run("setprop ctl.restart adbd");
			return lD.Run("ps | grep adb").Contains("adbd");
		}

		public AdbState GetState()
		{
			return new AdbTcp(Hostname, Port).GetState();
		}

		public void OpenShell()
		{
			try
			{
				Match match = Regex.Match(vm.Name, "-(\\d{1,3})");
				int num = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
				ProcessStartInfo startInfo = new ProcessStartInfo("cmd", string.Format("/k \"{0}\" -s {1}", PathToLd, num))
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
				NativeMethods.SetWindowText(p.MainWindowHandle, vm.Name + " shell");
				log.Debug("Adb.Shell");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
