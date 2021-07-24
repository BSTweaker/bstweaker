using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x64Hyper
{
	internal class BlueStacks4x64HyperVMInfo : BlueStacksVMBaseInfo
	{
		public override int Bitness => 64;

		public BlueStacks4x64HyperVMInfo(BlueStacksVMBase vm)
			: base(vm)
		{
		}
	}
}
