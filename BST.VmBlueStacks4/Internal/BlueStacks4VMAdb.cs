using System;
using System.Diagnostics;
using System.Threading;
using Helpers;
using Helpers.Adb;
using NLog;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4VMAdb : IAnyVMAdb
	{
		private readonly BlueStacks4VM vm;

		private string hostname = "127.0.0.1";

		private int port;

		private bool specificBusybox;

		private string su = "/system/xbin/bstk/su 0";

		private Logger log = LogManager.GetCurrentClassLogger();

		public string Hostname => hostname;

		public int Port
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

		public bool IsSpecificBusybox => specificBusybox;

		public BlueStacks4VMAdb(BlueStacks4VM vm)
		{
			this.vm = vm;
			specificBusybox = (AnyVMMain.Instance as BlueStacks4Main).Oem == "_bgp64";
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

		public void ConnectAdb()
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
			return new BlueStacks4VMHttpEx(Method.GET, PortType.BstAndroidPort, vm.Name, "checkADBStatus").Send().Contains("\"result\":\"ok\"");
		}

		private bool ConnectHttpAdb()
		{
			return new BlueStacks4VMHttpEx(Method.GET, PortType.BstAndroidPort, vm.Name, "connectHost", "d=permanent").Send().Contains("\"result\":\"ok\"");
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
