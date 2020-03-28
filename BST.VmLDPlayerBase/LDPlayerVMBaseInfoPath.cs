using System;
using System.IO;
using System.Text.RegularExpressions;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseInfoPath : IAnyVMInfoPath
	{
		private string name;

		private int index;

		private string currentVmDataDir;

		protected abstract string VmsDir { get; }

		public int Index => index;

		public string CurrentVmDataDir => currentVmDataDir ?? (currentVmDataDir = Path.Combine(VmsDir, "leidian" + Index.ToString()));

		public string CurrentVmSystemDrive => Path.Combine(CurrentVmDataDir, "system.vmdk");

		public string CurrentVmDataDrive => Path.Combine(CurrentVmDataDir, "data.vmdk");

		public LDPlayerVMBaseInfoPath(string name)
		{
			this.name = name;
			Match match = Regex.Match(name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}
	}
}
