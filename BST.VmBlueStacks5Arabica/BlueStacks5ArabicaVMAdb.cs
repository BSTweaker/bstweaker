using Helpers.Adb;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMAdb : BlueStacksVMBaseAdb
	{
		private readonly bool _isSpecificBusybox;

		public override bool IsSpecificBusybox => _isSpecificBusybox;

		public override int Port
		{
			get
			{
				if (port == 0)
				{
					(AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("bst.instance." + vm.Name + ".status.adb_port", out var value);
					if (int.TryParse(value, out var result) && result > 0)
					{
						port = result;
					}
				}
				return port;
			}
		}

		public BlueStacks5ArabicaVMAdb(BlueStacksVMBase vm)
			: base(vm)
		{
			_isSpecificBusybox = (vm.Info as BlueStacksVMBaseInfo).Bitness == 64 && !vm.Name.StartsWith("Pie") && !vm.Name.StartsWith("Rvc");
		}

		public override void ConnectAdb()
		{
			port = 0;
			new AdbTcp(base.Hostname, Port).Connect();
		}
	}
}
