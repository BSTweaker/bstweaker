using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LD64 : LDBase
	{
		protected override string InfoPath => ((LDPlayer64VMMainInfoPath)AnyVMMain.Instance.InfoPath).LDExe;

		public LD64(string name)
			: base(name)
		{
		}
	}
}
