using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LDPlayer64VMInfoProcess : LDPlayerVMBaseInfoProcess
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer64VMInfoPath(name);

		public LDPlayer64VMInfoProcess(string name)
			: base(name)
		{
		}
	}
}
