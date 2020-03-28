using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	internal class LDPlayer4VMInfoProcess : LDPlayerVMBaseInfoProcess
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer4VMInfoPath(name);

		public LDPlayer4VMInfoProcess(string name)
			: base(name)
		{
		}
	}
}
