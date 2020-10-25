using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBase : AnyVM
	{
		public BlueStacksVMBase(string name)
			: base(name)
		{
			log.Debug("VM {0} ready", name);
		}
	}
}
