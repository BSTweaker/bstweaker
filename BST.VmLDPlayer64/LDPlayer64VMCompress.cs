using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LDPlayer64VMCompress : LDPlayerVMBaseCompress
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer64VMInfoPath(vm.Name);

		protected override IAnyVMAdb Adb => new LDPlayer64VMAdb(vm);

		public LDPlayer64VMCompress(LDPlayerVMBase vm)
			: base(vm)
		{
		}
	}
}
