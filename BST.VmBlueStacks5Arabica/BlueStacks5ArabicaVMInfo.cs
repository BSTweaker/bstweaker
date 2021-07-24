using System;
using System.Text.RegularExpressions;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMInfo : BlueStacksVMBaseInfo
	{
		public override int Bitness => _bitness;

		public override string Title
		{
			get
			{
				if (_title == null)
				{
					if ((AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("bst.instance." + vm.Name + ".display_name", out var value))
					{
						_title = string.Format("{0} {1}bit", value, Bitness);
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
			Match match = Regex.Match(vm.Name, BlueStacksVMBaseMain.DefaultName + "(\\d+)");
			_bitness = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 32);
		}
	}
}
