using System;
using System.Collections.Generic;
using System.Linq;
using VirtualMachines;
using VmBlueStacksBase;

namespace VmBlueStacks5x64Hyper
{
	public class BlueStacks5x64HyperVMMain : BlueStacksVMBaseMain
	{
		private class TitleComparer : IComparer<string>
		{
			public int Compare(string x, string y)
			{
				return (new BlueStacks5x64HyperVM(x).Info as BlueStacks5x64HyperVMInfo).DisplayName.CompareTo((new BlueStacks5x64HyperVM(y).Info as BlueStacks5x64HyperVMInfo).DisplayName);
			}
		}

		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new BlueStacks5x64HyperVMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new BlueStacks5x64HyperVMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new BlueStacks5x64HyperVMMainDevice());

		public BlueStacks5x64HyperVMMain(string oem)
			: base(oem)
		{
			BlueStacksVMBaseMain.DefaultName = "Nougat64";
		}

		public override void InitAsm()
		{
		}

		public override IAnyVM CreateVM(string name)
		{
			return new BlueStacks5x64HyperVM(name);
		}

		public override List<string> GetList()
		{
			if (!(Device as BlueStacksVMBaseMainDevice).IsAdbEnabled())
			{
				(Device as BlueStacksVMBaseMainDevice).SetAdbEnabled();
			}
			List<string> list = new List<string>();
			try
			{
				list = (AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).GetVmList().Where((string n) => n.StartsWith(BlueStacksVMBaseMain.DefaultName)).ToList();
				list.Sort(new TitleComparer());
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return list;
		}
	}
}
