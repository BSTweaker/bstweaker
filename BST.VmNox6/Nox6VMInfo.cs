using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMInfo : IAnyVMInfo
	{
		private string name;

		public string Title => name;

		public Nox6VMInfo(string name)
		{
			this.name = name;
		}
	}
}
