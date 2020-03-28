namespace VmMemu7.Internal.Pipe
{
	public class MemuPipeCPipe : MemuPipeBase
	{
		public MemuPipeCPipe(string name)
			: base("MEmuCPipe-" + MemuPipeBase.fId(name), true, true)
		{
		}
	}
}
