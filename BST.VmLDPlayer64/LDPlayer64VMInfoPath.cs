using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LDPlayer64VMInfoPath : LDPlayerVMBaseInfoPath
	{
		protected override string VmsDir => ((LDPlayer64VMMainInfoPath)AnyVMMain.Instance.InfoPath).VMsDir;

		public LDPlayer64VMInfoPath(string name)
			: base(name)
		{
		}
	}
}
