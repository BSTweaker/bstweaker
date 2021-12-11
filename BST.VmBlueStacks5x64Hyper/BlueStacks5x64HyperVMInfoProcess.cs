using VmBlueStacksBase.Internal;

namespace VmBlueStacks5x64Hyper
{
	internal class BlueStacks5x64HyperVMInfoProcess : BlueStacksVMBaseInfoProcess
	{
		public BlueStacks5x64HyperVMInfoProcess(BlueStacksVMBase vm)
			: base(vm)
		{
		}

		protected override string GetClientInstanceLockName(string vmName)
		{
			if (lockNameHeadless == null)
			{
				lockNameHeadless = string.Format("Global\\bst_plr_{0}{1}", vmName, RegistryManager.Oem);
			}
			return lockNameHeadless;
		}
	}
}
