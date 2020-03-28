using VirtualBox;

namespace VmNox6
{
	public class Nox6VBoxLock : Nox6VBoxBase
	{
		public Nox6VBoxLock(string name)
		{
			InternalOpenMachine(name, LockType.LockType_VM);
		}
	}
}
