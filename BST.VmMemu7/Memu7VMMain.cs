using System;
using System.Collections.Generic;
using System.IO;
using Helpers;
using VirtualMachines;
using VmMemu7.Internal;

namespace VmMemu7
{
	public class Memu7VMMain : AnyVMMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new Memu7VMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new Memu7VMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new Memu7VMMainDevice());

		public override void InitAsm()
		{
			string fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "MemuTypeLib.dll");
			Asm.InitializeAssembly("Interop.MemuHyperv", fileName);
		}

		public override List<string> GetList()
		{
			List<string> list = new List<string>();
			try
			{
				foreach (string machine in new Memu7VBox().GetMachines())
				{
					list.Add(machine);
				}
				list.Sort();
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return list;
		}

		public override IAnyVM CreateVM(string name)
		{
			return new Memu7VM(name);
		}
	}
}
