using System.IO;
using System.Text.RegularExpressions;
using VirtualMachines;

namespace VmMemu7.Internal
{
	internal class Memu7VMInfoPath : IAnyVMInfoPath
	{
		private string currentVmDataDir;

		private Memu7VM vm;

		public string CurrentVmDataDir => currentVmDataDir ?? (currentVmDataDir = Path.Combine(((Memu7VMMainInfoPath)AnyVMMain.Instance.InfoPath).MemuHypervVMsDir, vm.Name));

		public string CurrentVmSystemDrive
		{
			get
			{
				string path = Path.Combine(CurrentVmDataDir, vm.Name + ".memu");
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
				string path = Path.Combine(CurrentVmDataDir, vm.Name + ".memu");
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
			this.vm = vm;
		}
	}
}
