using VirtualMachines;

namespace Engine
{
	public class AnyVMMainInfo
	{
		private IAnyVMMainInfo info;

		public string Version => info.Version;

		public AnyVMMainInfo(IAnyVMMainInfo info)
		{
			this.info = info;
		}
	}
}
