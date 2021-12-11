using Helpers.Adb;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5x64Hyper
{
	internal class BlueStacks5x64HyperVMAdb : BlueStacksVMBaseAdb
	{
		public override bool IsSpecificBusybox => true;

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

		public BlueStacks5x64HyperVMAdb(BlueStacksVMBase vm)
			: base(vm)
		{
		}

		public override void ConnectAdb()
		{
			port = 0;
			new AdbTcp(base.Hostname, Port).Connect();
		}
	}
}
