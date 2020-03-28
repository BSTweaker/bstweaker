using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Helpers;
using NLog;
using VirtualMachines;
using VmBlueStacks4.Internal;

namespace VmBlueStacks4
{
	public class BlueStacks4MainDevice : IAnyVMMainDevice
	{
		private Dictionary<DevicePropertyKey, DevicePropertyState> dict;

		private Logger log = LogManager.GetCurrentClassLogger();

		private static readonly object _syncObject = new object();

		private static Assembly assemblyMIM;

		private static Type typeMIM;

		private static MethodInfo methodInfoCreateNewInstance;

		private static MethodInfo MethodInfoCreateNewInstance
		{
			get
			{
				lock (_syncObject)
				{
					if (methodInfoCreateNewInstance == null)
					{
						methodInfoCreateNewInstance = TypeMIM?.GetMethod("BGCreateNewInstance_DoWork", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					}
					return methodInfoCreateNewInstance;
				}
			}
		}

		private static Type TypeMIM
		{
			get
			{
				lock (_syncObject)
				{
					if (typeMIM == null)
					{
						typeMIM = AssemblyMIM?.GetType("BlueStacks.MultiInstanceManager.MultiInstanceManager");
					}
					return typeMIM;
				}
			}
		}

		private static Assembly AssemblyMIM
		{
			get
			{
				lock (_syncObject)
				{
					if (assemblyMIM == null)
					{
						string text = Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "HD-MultiInstanceManager.exe");
						if (!File.Exists(text))
						{
							return null;
						}
						assemblyMIM = Assembly.LoadFrom(text);
					}
					return assemblyMIM;
				}
			}
		}

		private bool IsProcessRunning => Process.GetProcessesByName(Path.GetFileNameWithoutExtension(BlueStacks4MainInfoPath.Agent)).Count() > 0;

		public bool CreateVM(VmCreateParam vmCreateParam)
		{
			string name = string.Format("Android_{0}", GetVmIdToCreate());
			return VmManager("createinstance", name);
		}

		private bool VmManager(string arg, string name)
		{
			bool result = false;
			if (name != "Android")
			{
				try
				{
					ProcessStartInfo processStartInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "HD-VmManager.exe"), arg + " " + name);
					processStartInfo.SetDefault();
					Process process = Process.Start(processStartInfo);
					process.WaitForExit();
					result = process.ExitCode == 0;
				}
				catch (Exception value)
				{
					log.Error(value);
				}
			}
			return result;
		}

		private static int GetVmIdToCreate()
		{
			int i;
			for (i = RegistryManager.Instance.VmId; Directory.Exists(Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, string.Format("Android_{0}", i))); i++)
			{
			}
			RegistryManager.Instance.VmId = i + 1;
			return i;
		}

		public bool DeleteVM(string name)
		{
			return VmManager("deleteinstance", name);
		}

		public void ForceKill()
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd");
				processStartInfo.SetDefault();
				if (RegistryManager.Oem == "")
				{
					processStartInfo.Arguments = "/c sc stop BlueStacksDrv";
					Process.Start(processStartInfo);
				}
				if (RegistryManager.Oem == "_bgp64")
				{
					processStartInfo.Arguments = "/c sc stop BlueStacksDrv_bgp64";
					Process.Start(processStartInfo);
				}
				ProcessEx.KillProcesses("BstkSvc");
				ProcessEx.KillProcesses("HD-");
				ProcessEx.KillProcesses("BlueStacks");
				processStartInfo.Arguments = "/c taskkill /IM HD-*";
				Process.Start(processStartInfo);
				processStartInfo.Arguments = "/c taskkill /IM BlueStacks.*";
				Process.Start(processStartInfo);
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public Dictionary<DevicePropertyKey, DevicePropertyState> GetDeviceProperties()
		{
			if (dict == null)
			{
				dict = new Dictionary<DevicePropertyKey, DevicePropertyState>();
				dict.Add(DevicePropertyKey.imei, DevicePropertyState.on);
				dict.Add(DevicePropertyKey.androidid, DevicePropertyState.on);
			}
			return dict;
		}

		private bool Create(string name)
		{
			bool result = false;
			try
			{
				StartAgent();
				if (AssemblyMIM == null || TypeMIM == null)
				{
					return false;
				}
				MethodInfo methodInfo = TypeMIM?.GetMethod("BGCreateNewInstance_DoWork", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (methodInfo == null)
				{
					return false;
				}
				object obj = Activator.CreateInstance(TypeMIM, true);
				new List<string>();
				DoWorkEventArgs e = new DoWorkEventArgs(new List<object> { true, name, "" });
				object[] parameters = new object[2] { null, e };
				methodInfo.Invoke(obj, parameters);
				while (e.Result == null)
				{
					Thread.Sleep(1);
				}
				(e.Result as Dictionary<string, string>).TryGetValue("status", out var value);
				result = value == "success";
			}
			catch (Exception value2)
			{
				log.Error(value2);
			}
			return result;
		}

		private bool Delete(string name)
		{
			bool result = false;
			try
			{
				StartAgent();
				if (AssemblyMIM == null || TypeMIM == null || MethodInfoCreateNewInstance == null)
				{
					return false;
				}
				object obj = Activator.CreateInstance(TypeMIM, true);
				DoWorkEventArgs e = new DoWorkEventArgs(name);
				object[] parameters = new object[2] { null, e };
				MethodInfoCreateNewInstance.Invoke(obj, parameters);
				while (e.Result == null)
				{
					Thread.Sleep(1);
				}
				(e.Result as Dictionary<string, string>).TryGetValue("status", out var value);
				result = value == "success";
			}
			catch (Exception value2)
			{
				log.Error(value2);
			}
			return result;
		}

		private void StartAgent()
		{
			if (IsProcessRunning)
			{
				return;
			}
			try
			{
				ProcessStartInfo startInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, BlueStacks4MainInfoPath.Agent))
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
				log.Debug("Agent.Start");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
