using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMInfo : BlueStacksVMBaseInfo
	{
		public override string Title
		{
			get
			{
				if (_title == null)
				{
					if ((AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("bst.instance." + vm.Name + ".display_name", out var value))
					{
						_title = value;
					}
					else
					{
						_title = vm.Name;
					}
				}
				return _title;
			}
		}

		public BlueStacks5ArabicaVMInfo(BlueStacksVMBase vm)
			: base(vm)
		{
		}
	}
}
