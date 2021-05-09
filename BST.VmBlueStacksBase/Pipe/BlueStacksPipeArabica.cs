using VirtualMachines;

namespace VmBlueStacksBase.Pipe
{
	public class BlueStacksPipeArabica : BlueStacksPipeBase
	{
		public BlueStacksPipeArabica(string name)
			: base(name + (AnyVMMain.Instance as BlueStacksVMBaseMain).Oem, false, false)
		{
		}
	}
}
