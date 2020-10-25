using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseInfo : IAnyVMInfo
	{
		private readonly BlueStacksVMBase vm;

		private string title;

		public string Title
		{
			get
			{
				if (title == null)
				{
					if (RegistryManager.Instance.Guest.TryGetValue(vm.Name, out var value))
					{
						title = value.DisplayName;
					}
					else
					{
						title = vm.Name;
					}
				}
				return title;
			}
		}

		public BlueStacksVMBaseInfo(BlueStacksVMBase vm)
		{
			this.vm = vm;
		}
	}
}
