using NLog;
using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LDPlayer64VMAdb : LDPlayerVMBaseAdb
	{
		private Logger log = LogManager.GetCurrentClassLogger();

		private string currentVmDir;

		protected override string PathToLd => ((LDPlayer64VMMainInfoPath)AnyVMMain.Instance.InfoPath).LDExe;

		protected override string CurrentVmDir => currentVmDir ?? (currentVmDir = new LDPlayer64VM(vm.Name).InfoPath.CurrentVmDataDir);

		public LDPlayer64VMAdb(LDPlayerVMBase vm)
			: base(vm)
		{
			specificBusybox = true;
		}
	}
}
