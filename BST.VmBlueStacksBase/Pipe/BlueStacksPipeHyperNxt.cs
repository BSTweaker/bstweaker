using VirtualMachines;

namespace VmBlueStacksBase.Pipe
{
	public class BlueStacksPipeHyperNxt : BlueStacksPipeBase
	{
		public BlueStacksPipeHyperNxt(string name)
			: base(name + (AnyVMMain.Instance as BlueStacksVMBaseMain).Oem, false, false)
		{
		}
	}
}
