using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	internal class LDPlayer4VMInfoPath : LDPlayerVMBaseInfoPath
	{
		protected override string VmsDir => ((LDPlayer4VMMainInfoPath)AnyVMMain.Instance.InfoPath).VMsDir;

		public LDPlayer4VMInfoPath(string name)
			: base(name)
		{
		}
	}
}
