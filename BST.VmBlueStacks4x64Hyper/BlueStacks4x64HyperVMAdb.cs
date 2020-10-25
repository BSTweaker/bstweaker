using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x64Hyper
{
	internal class BlueStacks4x64HyperVMAdb : BlueStacksVMBaseAdb
	{
		public override bool IsSpecificBusybox => true;

		public BlueStacks4x64HyperVMAdb(BlueStacksVMBase vm)
			: base(vm)
		{
		}
	}
}
