using Helpers.Adb;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5Arabica
{
	internal class BlueStacks5ArabicaVMAdb : BlueStacksVMBaseAdb
	{
		public override bool IsSpecificBusybox => false;

		public override int Port
		{
			get
			{
				if (port == 0)
				{
					(AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("bst.instance." + vm.Name + ".adb_port", out var value);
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
		}

		public override void ConnectAdb()
		{
			new AdbTcp(base.Hostname, Port).Connect();
		}
	}
}
