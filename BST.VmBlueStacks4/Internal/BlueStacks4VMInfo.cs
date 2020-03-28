using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4VMInfo : IAnyVMInfo
	{
		private string name;

		private string title;

		public string Title
		{
			get
			{
				if (title == null)
				{
					if (RegistryManager.Instance.Guest.TryGetValue(name, out var value))
					{
						title = value.DisplayName;
					}
					else
					{
						title = name;
					}
				}
				return title;
			}
		}

		public BlueStacks4VMInfo(string name)
		{
			this.name = name;
		}
	}
}
