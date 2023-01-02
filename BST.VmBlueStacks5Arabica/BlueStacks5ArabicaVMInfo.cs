using System;
using System.Text.RegularExpressions;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMInfo : BlueStacksVMBaseInfo
	{
		private string _displayName;

		public override int Bitness => _bitness;

		public override string Title
		{
			get
			{
				if (_title == null)
				{
					if ((AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("bst.instance." + vm.Name + ".display_name", out var value))
					{
						_title = value + " " + (vm.Name.Contains("Nougat") ? ("N " + Bitness.ToString()) : (vm.Name.Contains("Pie") ? "Pie" : "(R)")) + ((vm.Name == "Nougat" + Bitness.ToString() || vm.Name == "Pie" + Bitness.ToString() || vm.Name == "Rvc" + Bitness.ToString()) ? " *" : "");
					}
					else
					{
						_title = vm.Name;
					}
				}
				return _title;
			}
		}

		public string DisplayName
		{
			get
			{
				if (_displayName == null)
				{
					if ((AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("bst.instance." + vm.Name + ".display_name", out var value))
					{
						_displayName = value;
					}
					else
					{
						_displayName = vm.Name;
					}
				}
				return _displayName;
			}
		}

		public BlueStacks5ArabicaVMInfo(BlueStacksVMBase vm)
			: base(vm)
		{
			Match match = Regex.Match(vm.Name, "(?<=Nougat|Pie|Rvc)(\\d+)");
			_bitness = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 32);
		}
	}
}
