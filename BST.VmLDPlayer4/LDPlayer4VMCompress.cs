using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	internal class LDPlayer4VMCompress : LDPlayerVMBaseCompress
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer4VMInfoPath(name);

		protected override IAnyVMAdb Adb => new LDPlayer4VMAdb(name);

		public LDPlayer4VMCompress(string name)
			: base(name)
		{
		}
	}
}
