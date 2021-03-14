using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	internal class LDPlayer4VMCompress : LDPlayerVMBaseCompress
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer4VMInfoPath(vm.Name);

		protected override IAnyVMAdb Adb => new LDPlayer4VMAdb(vm);

		public LDPlayer4VMCompress(LDPlayerVMBase vm)
			: base(vm)
		{
		}
	}
}
