using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Helpers;
using VirtualMachines;
using VmBlueStacksBase;

namespace VmBlueStacks5Arabica
{
	public class BlueStacks5ArabicaVMMain : BlueStacksVMBaseMain
	{
		private class TitleComparer : IComparer<string>
		{
			public int Compare(string x, string y)
			{
				return (new BlueStacks5ArabicaVM(x).Info as BlueStacks5ArabicaVMInfo).DisplayName.CompareTo((new BlueStacks5ArabicaVM(y).Info as BlueStacks5ArabicaVMInfo).DisplayName);
			}
		}

		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new BlueStacks5ArabicaVMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new BlueStacks5ArabicaVMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new BlueStacks5ArabicaVMMainDevice());

		public BlueStacks5ArabicaVMMain(string oem)
			: base(oem)
		{
			BlueStacksVMBaseMain.DefaultName = "Nougat";
		}

		public override void InitAsm()
		{
			string fileName = Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "BstkTypeLib.dll");
			Asm.InitializeAssembly("BstkTypeLib", fileName);
		}

		public override IAnyVM CreateVM(string name)
		{
			return new BlueStacks5ArabicaVM(name);
		}

		public override List<string> GetList()
		{
			if (!(Device as BlueStacks5ArabicaVMMainDevice).IsAdbEnabled())
			{
				(Device as BlueStacks5ArabicaVMMainDevice).SetAdbEnabled();
			}
			List<string> list = new List<string>();
			try
			{
				list = (AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).GetVmList().ToList();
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
