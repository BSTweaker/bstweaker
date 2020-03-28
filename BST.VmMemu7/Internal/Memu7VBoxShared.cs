using MemuHyperv;

namespace VmMemu7.Internal
{
	public class Memu7VBoxShared : Memu7VBoxBase
	{
		public Memu7VBoxShared(string name)
		{
			InternalOpenMachine(name, LockType.LockType_Shared);
		}
	}
}
