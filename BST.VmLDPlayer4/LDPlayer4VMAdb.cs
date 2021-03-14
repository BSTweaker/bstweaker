using NLog;
using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer4
{
	internal class LDPlayer4VMAdb : LDPlayerVMBaseAdb
	{
		private Logger log = LogManager.GetCurrentClassLogger();

		private string currentVmDir;

		protected override string PathToLd => ((LDPlayer4VMMainInfoPath)AnyVMMain.Instance.InfoPath).LDExe;

		protected override string CurrentVmDir => currentVmDir ?? (currentVmDir = new LDPlayer4VM(vm.Name).InfoPath.CurrentVmDataDir);

		public LDPlayer4VMAdb(LDPlayerVMBase vm)
			: base(vm)
		{
		}
	}
}
