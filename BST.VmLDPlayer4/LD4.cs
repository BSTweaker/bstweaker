using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	internal class LD4 : LDBase
	{
		protected override string InfoPath => ((LDPlayer4VMMainInfoPath)AnyVMMain.Instance.InfoPath).LDExe;

		public LD4(string name)
			: base(name)
		{
		}
	}
}
