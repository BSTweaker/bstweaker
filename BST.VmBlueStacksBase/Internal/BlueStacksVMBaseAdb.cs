using System;
using System.Diagnostics;
using System.Threading;
using Helpers;
using Helpers.Adb;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseAdb : IAnyVMAdb
	{
		protected readonly BlueStacksVMBase vm;

		private string hostname = "127.0.0.1";

		protected int port;

		private string su = "/system/xbin/bstk/su 0";

		private Logger log = LogManager.GetCurrentClassLogger();

		public abstract bool IsSpecificBusybox { get; }

		public string Hostname => hostname;

		public virtual int Port
		{
			get
			{
				if (port == 0 && RegistryManager.Instance.Guest.TryGetValue(vm.Name, out var value))
				{
					port = value.BstAdbPort;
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

		public BlueStacksVMBaseAdb(BlueStacksVMBase vm)
		{
			this.vm = vm;
		}

		public bool RunAsRoot(string cmd, out string answer, bool needLog = true)
		{
			if (IsSpecificBusybox)
			{
				cmd = cmd.Replace("busybox ", "");
			}
			return new AdbTcp(Hostname, Port).SendMessage(Su + " " + cmd, out answer, needLog);
		}

		public bool RunAsNoRoot(string cmd, out string answer, bool needLog = true)
		{
			if (IsSpecificBusybox)
			{
				cmd = cmd.Replace("busybox ", "");
			}
			return new AdbTcp(Hostname, Port).SendMessage(cmd ?? "", out answer, needLog);
		}

		public virtual void ConnectAdb()
		{
			ConnectHttpAdb();
			new AdbTcp(Hostname, Port).Connect();
		}

		public AdbState GetState()
		{
			return new AdbTcp(Hostname, Port).GetState();
		}

		private bool GetHttpAdbState()
		{
			return new BlueStacksVMBaseHttpEx(Method.GET, PortType.BstAndroidPort, vm.Name, "checkADBStatus").Send().Contains("\"result\":\"ok\"");
		}

		private bool ConnectHttpAdb()
		{
			return new BlueStacksVMBaseHttpEx(Method.GET, PortType.BstAndroidPort, vm.Name, "connectHost", "d=permanent").Send().Contains("\"result\":\"ok\"");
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
				NativeMethods.SetWindowText(p.MainWindowHandle, "Terminal session: " + vm.Name);
				log.Debug("Adb.Shell");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
