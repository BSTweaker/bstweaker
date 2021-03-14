using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LDPlayer3VMCompress : LDPlayerVMBaseCompress
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer3VMInfoPath(vm.Name);

		protected override IAnyVMAdb Adb => new LDPlayer3VMAdb(vm);

		public LDPlayer3VMCompress(LDPlayerVMBase vm)
			: base(vm)
		{
		}
	}
}
