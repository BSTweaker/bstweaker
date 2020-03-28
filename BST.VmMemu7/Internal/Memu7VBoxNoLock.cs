namespace VmMemu7.Internal
{
	public class Memu7VBoxNoLock : Memu7VBoxBase
	{
		public Memu7VBoxNoLock(string name)
		{
			SetMachine(name);
		}
	}
}
