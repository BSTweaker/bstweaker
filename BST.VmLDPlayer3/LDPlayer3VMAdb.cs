using NLog;
using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LDPlayer3VMAdb : LDPlayerVMBaseAdb
	{
		private Logger log = LogManager.GetCurrentClassLogger();

		private string currentVmDir;

		protected override string PathToLd => ((LDPlayer3VMMainInfoPath)AnyVMMain.Instance.InfoPath).LDExe;

		protected override string CurrentVmDir => currentVmDir ?? (currentVmDir = new LDPlayer3VM(vm.Name).InfoPath.CurrentVmDataDir);

		public LDPlayer3VMAdb(LDPlayerVMBase vm)
			: base(vm)
		{
		}
	}
}
