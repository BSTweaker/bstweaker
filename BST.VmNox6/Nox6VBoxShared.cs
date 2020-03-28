using VirtualBox;

namespace VmNox6
{
	public class Nox6VBoxShared : Nox6VBoxBase
	{
		public Nox6VBoxShared(string name)
		{
			InternalOpenMachine(name, LockType.LockType_Shared);
		}
	}
}
