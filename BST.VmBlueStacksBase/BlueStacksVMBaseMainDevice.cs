using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Helpers;
using NLog;
using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public abstract class BlueStacksVMBaseMainDevice : IAnyVMMainDevice
	{
		private Dictionary<DevicePropertyKey, DevicePropertyState> dict;

		private Dictionary<string, string> _bluestacksConf;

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

		private bool IsProcessRunning => Process.GetProcessesByName(Path.GetFileNameWithoutExtension(BlueStacksVMBaseMainInfoPath.Agent)).Count() > 0;

		public bool CreateVM(VmCreateParam vmCreateParam)
		{
			string text = string.Format("{0}_{1}", BlueStacksVMBaseMain.DefaultName, GetVmIdToCreate());
			return VmManager("createinstance", "fresh", text, BlueStacksVMBaseMain.DefaultName, "{}");
		}

		private bool VmManager(string command, params string[] args)
		{
			bool result = false;
			string text = string.Join(" ", args);
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "HD-VmManager.exe"), command + " " + text);
				processStartInfo.SetDefault();
				Process process = Process.Start(processStartInfo);
				process.WaitForExit();
				result = process.ExitCode == 0;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}

		private static int GetVmIdToCreate()
		{
			int i;
			for (i = RegistryManager.Instance.VmId; Directory.Exists(Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, string.Format("{0}_{1}", BlueStacksVMBaseMain.DefaultName, i))); i++)
			{
			}
			RegistryManager.Instance.VmId = i + 1;
			return i;
		}

		public bool DeleteVM(string name)
		{
			if (name == BlueStacksVMBaseMain.DefaultName)
			{
				return false;
			}
			return VmManager("deleteinstance", name);
		}

		public void CloseMultiManager()
		{
			ProcessEx.CloseWindowNative("HD-MultiInstanceManager");
		}

		public void ForceKill()
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd");
				processStartInfo.SetDefault();
				processStartInfo.Arguments = "/c sc stop BlueStacksDrv" + RegistryManager.Oem;
				Process.Start(processStartInfo);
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

		public bool TryGetValueBlueStacksConf(string key, out string value)
		{
			value = string.Empty;
			UpdateBlueStacksConf();
			if (_bluestacksConf.TryGetValue(key, out var value2))
			{
				value = value2;
				return true;
			}
			return false;
		}

		public void SetBlueStacksConf(string key, string value)
		{
			try
			{
				_bluestacksConf[key] = value;
				string path = Path.Combine((AnyVMMain.Instance.InfoPath as BlueStacksVMBaseMainInfoPath).UserDefinedDir, "bluestacks.conf");
				string[] value2 = _bluestacksConf.Select((KeyValuePair<string, string> pair) => pair.Key + "=\"" + pair.Value + "\"").ToArray();
				File.WriteAllText(path, string.Join("\n", value2), new UTF8Encoding(false));
			}
			catch (Exception exception)
			{
				log.Error(exception, "bluestacks.conf");
			}
		}

		public IEnumerable<string> GetVmList()
		{
			(AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).CloseMultiManager();
			UpdateBlueStacksConf();
			return _bluestacksConf.Keys.Select((string c) =>
			{
				Match match = Regex.Match(c, "bst\\.instance\\.(" + BlueStacksVMBaseMain.DefaultName + "(32|64)[_0-9]*)\\.adb_port");
				return (!match.Success) ? null : match.Groups[1].Value;
			}).Where((string c) => c != null);
		}

		private void UpdateBlueStacksConf()
		{
			_bluestacksConf = new Dictionary<string, string>();
			try
			{
				string[] array = File.ReadAllLines(Path.Combine((AnyVMMain.Instance.InfoPath as BlueStacksVMBaseMainInfoPath).UserDefinedDir, "bluestacks.conf"));
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text) && text.Contains("="))
					{
						string[] array2 = text.Split('=');
						_bluestacksConf[array2[0]] = array2[1].Trim('"');
					}
				}
			}
			catch (Exception exception)
			{
				log.Error(exception, "bluestacks.conf");
			}
		}

		public bool IsAdbEnabled()
		{
			(AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("bst.enable_adb_access", out var value);
			int.TryParse(value, out var result);
			return result == 1;
		}

		public void SetAdbEnabled()
		{
			(AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).SetBlueStacksConf("bst.enable_adb_access", "1");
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
				ProcessStartInfo startInfo = new ProcessStartInfo(Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, BlueStacksVMBaseMainInfoPath.Agent))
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
