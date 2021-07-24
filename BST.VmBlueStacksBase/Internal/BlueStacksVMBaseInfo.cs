using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseInfo : IAnyVMInfo
	{
		protected readonly BlueStacksVMBase vm;

		protected string _title;

		protected int _bitness = 32;

		public virtual int Bitness { get; }

		public virtual string Title
		{
			get
			{
				if (_title == null)
				{
					if (RegistryManager.Instance.Guest.TryGetValue(vm.Name, out var value))
					{
						_title = value.DisplayName;
					}
					else
					{
						_title = vm.Name;
					}
				}
				return _title;
			}
		}

		public BlueStacksVMBaseInfo(BlueStacksVMBase vm)
		{
			this.vm = vm;
		}
	}
}
