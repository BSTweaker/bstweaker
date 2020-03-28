using System.IO;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMInfoPath : IAnyVMInfoPath
	{
		private string name;

		private string currentVmDataDir;

		private Nox6VMMainInfoPath mainPath;

		public string CurrentVmDataDir => currentVmDataDir ?? (currentVmDataDir = Path.Combine(mainPath.BignoxVMsDir, name));

		public string CurrentVmSystemDrive => new Nox6VBoxNoLock(name).Machine.GetMedium("SATA", 0, 0).Location;

		public string CurrentVmDataDrive => new Nox6VBoxNoLock(name).Machine.GetMedium("SATA", 1, 0).Location;

		public Nox6VMInfoPath(string name)
		{
			this.name = name;
			mainPath = (Nox6VMMainInfoPath)AnyVMMain.Instance.InfoPath;
		}
	}
}
