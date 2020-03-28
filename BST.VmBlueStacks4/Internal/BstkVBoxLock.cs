using BstkTypeLib;

namespace VmBlueStacks4.Internal
{
	public class BstkVBoxLock : BstkVBoxBase
	{
		public BstkVBoxLock(string name)
		{
			InternalOpenMachine(name, (LockType)3);
		}
	}
}
