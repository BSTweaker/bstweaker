using System;
using System.IO;
using System.Text.RegularExpressions;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	public class BlueStacks4VMInfoPath : IAnyVMInfoPath
	{
		private string currentVmDataDir;

		private readonly string name;

		private int index;

		public int Index => index;

		public string CurrentVmDataDir => currentVmDataDir ?? (currentVmDataDir = Path.Combine(RegistryManager.Instance.DataDir, name));

		public string CurrentVmSystemDrive => new BstkVBoxNoLock(name).Machine.GetMedium("SATA", 0, 0).Location;

		public string CurrentVmDataDrive => new BstkVBoxNoLock(name).Machine.GetMedium("SATA", 1, 0).Location;

		public BlueStacks4VMInfoPath(string name)
		{
			this.name = name;
			Match match = Regex.Match(name, "_(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}
	}
}
