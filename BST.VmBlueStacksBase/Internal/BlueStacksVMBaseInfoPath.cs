using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BstkTypeLib;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseInfoPath : IAnyVMInfoPath
	{
		private string currentVmDataDir;

		private readonly BlueStacksVMBase vm;

		private int index;

		public int Index => index;

		public string CurrentVmDataDir => currentVmDataDir ?? (currentVmDataDir = Path.Combine(RegistryManager.Instance.DataDir, vm.Name));

		public string CurrentVmSystemDrive
		{
			get
			{
				IMedium medium = new BstkVBoxNoLock(vm.Name).Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 0)?.Medium;
				if (medium != null)
				{
					return medium.Location;
				}
				return string.Empty;
			}
		}

		public string CurrentVmDataDrive
		{
			get
			{
				IMedium medium = new BstkVBoxNoLock(vm.Name).Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 1)?.Medium;
				if (medium != null)
				{
					return medium.Location;
				}
				return string.Empty;
			}
		}

		public BlueStacksVMBaseInfoPath(BlueStacksVMBase vm)
		{
			this.vm = vm;
			Match match = Regex.Match(vm.Name, "_(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}
	}
}
