using System.IO;
using Helpers;
using VirtualMachines;
using VmBlueStacksBase;

namespace VmBlueStacks4x86Lollipop
{
	public class BlueStacks4x86LollipopVMMain : BlueStacksVMBaseMain
	{
		public override IAnyVMMainInfoPath InfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new BlueStacks4x86LollipopVMMainInfoPath());

		public override IAnyVMMainInfo Info => anyVMMainInfo ?? (anyVMMainInfo = new BlueStacks4x86LollipopVMMainInfo());

		public override IAnyVMMainDevice Device => anyVMMainDevice ?? (anyVMMainDevice = new BlueStacks4x86LollipopVMMainDevice());

		public BlueStacks4x86LollipopVMMain(string oem)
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
			return new BlueStacks4x86LollipopVM(name);
		}
	}
}
