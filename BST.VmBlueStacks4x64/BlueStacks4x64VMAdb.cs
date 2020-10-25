using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x64
{
	internal class BlueStacks4x64VMAdb : BlueStacksVMBaseAdb
	{
		public override bool IsSpecificBusybox => true;

		public BlueStacks4x64VMAdb(BlueStacksVMBase vm)
			: base(vm)
		{
		}
	}
}
