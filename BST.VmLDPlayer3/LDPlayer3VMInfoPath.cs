using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LDPlayer3VMInfoPath : LDPlayerVMBaseInfoPath
	{
		protected override string VmsDir => ((LDPlayer3VMMainInfoPath)AnyVMMain.Instance.InfoPath).VMsDir;

		public LDPlayer3VMInfoPath(string name)
			: base(name)
		{
		}
	}
}
