using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMInfoProcess : BlueStacksVMBaseInfoProcess
	{
		public BlueStacks5ArabicaVMInfoProcess(BlueStacksVMBase vm)
			: base(vm)
		{
		}

		protected override string GetClientInstanceLockName(string vmName)
		{
			if (lockNameHeadless == null)
			{
				lockNameHeadless = "Local\\" + vm.InfoPath.CurrentVmDataDir.Replace("\\", "/") + "/" + vmName + ".bstk";
			}
			return lockNameHeadless;
		}
	}
}
