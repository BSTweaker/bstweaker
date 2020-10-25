using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x86
{
	internal class BlueStacks4x86VMAdb : BlueStacksVMBaseAdb
	{
		public override bool IsSpecificBusybox => false;

		public BlueStacks4x86VMAdb(BlueStacksVMBase vm)
			: base(vm)
		{
		}
	}
}
