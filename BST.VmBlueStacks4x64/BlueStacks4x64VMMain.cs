using System.IO;
using Helpers;
using VirtualMachines;
using VmBlueStacksBase;

namespace VmBlueStacks4x64
{
	public class BlueStacks4x64VMMain : BlueStacksVMBaseMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new BlueStacks4x64VMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new BlueStacks4x64VMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new BlueStacks4x64VMMainDevice());

		public BlueStacks4x64VMMain(string oem)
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
			return new BlueStacks4x64VM(name);
		}
	}
}
