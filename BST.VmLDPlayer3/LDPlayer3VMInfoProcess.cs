using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LDPlayer3VMInfoProcess : LDPlayerVMBaseInfoProcess
	{
		protected override IAnyVMInfoPath InfoPath => new LDPlayer3VMInfoPath(name);

		public LDPlayer3VMInfoProcess(string name)
			: base(name)
		{
		}
	}
}
