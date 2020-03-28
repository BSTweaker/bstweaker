using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Helpers;
using VirtualMachines;

namespace VmNox6
{
	public class Nox6VMMain : AnyVMMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new Nox6VMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new Nox6VMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new Nox6VMMainDevice());

		public override void InitAsm()
		{
			string fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "NoxTypeLib.dll");
			Asm.InitializeAssembly("Interop.VirtualBox", fileName);
		}

		public override List<string> GetList()
		{
			List<string> list = new List<string>();
			try
			{
				foreach (string item in new NoxC().Run("list").Split('\r', '\n').Where((string i) => !string.IsNullOrEmpty(i) && i.Contains(",")))
				{
					string text = item.Split(',')[0];
					if (!string.IsNullOrEmpty(text) && text.StartsWith("Nox", StringComparison.OrdinalIgnoreCase))
					{
						list.Add(text);
					}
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
			return new Nox6VM(name);
		}
	}
}
