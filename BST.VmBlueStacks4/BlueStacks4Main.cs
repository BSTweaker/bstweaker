using System;
using System.Collections.Generic;
using System.IO;
using FileEx;
using Helpers;
using VirtualMachines;
using VmBlueStacks4.Internal;

namespace VmBlueStacks4
{
	public class BlueStacks4Main : AnyVMMain
	{
		public string Oem { get; }

		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new BlueStacks4MainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new BlueStacks4MainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new BlueStacks4MainDevice());

		public BlueStacks4Main(string oem)
		{
			Oem = oem;
			RegistryManager.Oem = oem;
			FileExW.TryToDelete("BstkTypeLib.dll");
		}

		public override void InitAsm()
		{
			string fileName = Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "BstkTypeLib.dll");
			Asm.InitializeAssembly("BstkTypeLib", fileName);
		}

		public override List<string> GetList()
		{
			List<string> list = new List<string>();
			try
			{
				RegistryManager.ResetInit();
				string[] vmList = RegistryManager.Instance.VmList;
				foreach (string item in vmList)
				{
					list.Add(item);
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
			return new BlueStacks4VM(name);
		}
	}
}
