using VirtualMachines;

namespace Engine
{
	public class AnyVMMainInfoPath
	{
		private IAnyVMMainInfoPath infoPath;

		public IAnyVMMainInfoPath InfoPath
		{
			get
			{
				return infoPath;
			}
			set
			{
				infoPath = value;
			}
		}

		public AnyVMMainInfoPath(IAnyVMMainInfoPath infoPath)
		{
			this.infoPath = infoPath;
		}
	}
}
