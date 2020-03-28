using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LDPlayer3VMCompress : LDPlayerVMBaseCompress
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer3VMInfoPath(name);

		protected override IAnyVMAdb Adb => new LDPlayer3VMAdb(name);

		public LDPlayer3VMCompress(string name)
			: base(name)
		{
		}
	}
}
