using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x86Lollipop
{
	internal class BlueStacks4x86LollipopVMAdb : BlueStacksVMBaseAdb
	{
		public override bool IsSpecificBusybox => false;

		public BlueStacks4x86LollipopVMAdb(BlueStacksVMBase vm)
			: base(vm)
		{
		}
	}
}
