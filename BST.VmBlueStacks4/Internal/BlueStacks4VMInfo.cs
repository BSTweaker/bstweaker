using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4VMInfo : IAnyVMInfo
	{
		private readonly BlueStacks4VM vm;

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

		public BlueStacks4VMInfo(BlueStacks4VM vm)
		{
			this.vm = vm;
		}
	}
}
