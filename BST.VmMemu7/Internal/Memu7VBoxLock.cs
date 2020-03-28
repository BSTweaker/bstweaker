using MemuHyperv;

namespace VmMemu7.Internal
{
	public class Memu7VBoxLock : Memu7VBoxBase
	{
		public Memu7VBoxLock(string name)
		{
			InternalOpenMachine(name, LockType.LockType_VM);
		}
	}
}
