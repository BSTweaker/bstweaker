using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LD3 : LDBase
	{
		protected override string InfoPath => ((LDPlayer3VMMainInfoPath)AnyVMMain.Instance.InfoPath).LDExe;

		public LD3(string name)
			: base(name)
		{
		}
	}
}
