using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x64
{
	internal class BlueStacks4x64VMInfo : BlueStacksVMBaseInfo
	{
		public override int Bitness => 64;

		public BlueStacks4x64VMInfo(BlueStacksVMBase vm)
			: base(vm)
		{
		}
	}
}
