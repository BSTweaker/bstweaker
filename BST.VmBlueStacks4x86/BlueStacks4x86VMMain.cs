using System.IO;
using Helpers;
using VirtualMachines;
using VmBlueStacksBase;

namespace VmBlueStacks4x86
{
	public class BlueStacks4x86VMMain : BlueStacksVMBaseMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new BlueStacks4x86VMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new BlueStacks4x86VMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new BlueStacks4x86VMMainDevice());

		public BlueStacks4x86VMMain(string oem)
			: base(oem)
		{
		}

		public override void InitAsm()
		{
			string fileName = Path.Combine(AnyVMMain.Instance.InfoPath.ProgramDir, "BstkTypeLib.dll");
			Asm.InitializeAssembly("BstkTypeLib", fileName);
		}

		public override IAnyVM CreateVM(string name)
		{
			return new BlueStacks4x86VM(name);
		}
	}
}
