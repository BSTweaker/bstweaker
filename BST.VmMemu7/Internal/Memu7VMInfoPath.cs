using System;
using System.IO;
using System.Text.RegularExpressions;
using NLog;
using VirtualMachines;

namespace VmMemu7.Internal
{
	internal class Memu7VMInfoPath : IAnyVMInfoPath
	{
		private string _currentVmDataDir;

		private string _currentVmConfigFile;

		private Memu7VM _vm;

		private readonly Logger _log = LogManager.GetCurrentClassLogger();

		public string CurrentVmDataDir
		{
			get
			{
				if (_currentVmDataDir == null && CurrentVmConfigFile != null && File.Exists(CurrentVmConfigFile))
				{
					_currentVmDataDir = Path.GetDirectoryName(CurrentVmConfigFile);
				}
				return _currentVmDataDir;
			}
		}

		public string CurrentVmConfigFile => _currentVmConfigFile ?? (_currentVmConfigFile = GetConfigPath);

		private string GetConfigPath
		{
			get
			{
				Memu7VBoxNoLock memu7VBoxNoLock = new Memu7VBoxNoLock(_vm.Name);
				try
				{
					return memu7VBoxNoLock.Machine?.SettingsFilePath;
				}
				catch (Exception value)
				{
					_log.Error(value);
				}
				return null;
			}
		}

		public string CurrentVmSystemDrive
		{
			get
			{
				string path = Path.Combine(CurrentVmDataDir, _vm.Name + ".memu");
				string path2 = "";
				if (File.Exists(path))
				{
					string pattern = "location=\"(.*?disk1.vmdk)\"";
					Match match = Regex.Match(File.ReadAllText(path), pattern);
					if (match.Success)
					{
						path2 = match.Groups[1].Value ?? "";
					}
				}
				return Path.Combine(CurrentVmDataDir, path2);
			}
		}

		public string CurrentVmDataDrive
		{
			get
			{
				string path = Path.Combine(CurrentVmDataDir, _vm.Name + ".memu");
				string path2 = "";
				if (File.Exists(path))
				{
					string pattern = "location=\"(.*?disk2.vmdk)\"";
					Match match = Regex.Match(File.ReadAllText(path), pattern);
					if (match.Success)
					{
						path2 = match.Groups[1].Value ?? "";
					}
				}
				return Path.Combine(CurrentVmDataDir, path2);
			}
		}

		public Memu7VMInfoPath(Memu7VM vm)
		{
			_vm = vm;
		}
	}
}
