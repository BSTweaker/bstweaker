namespace VmMemu7.Internal.Pipe
{
	public class MemuPipeMemuExe : MemuPipeBase
	{
		public MemuPipeMemuExe(string name)
			: base("MEmu.exe" + name, false, true)
		{
		}
	}
}
