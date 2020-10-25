using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LDPlayer64VMCompress : LDPlayerVMBaseCompress
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer64VMInfoPath(name);

		protected override IAnyVMAdb Adb => new LDPlayer64VMAdb(name);

		public LDPlayer64VMCompress(string name)
			: base(name)
		{
		}
	}
}
