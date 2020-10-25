using BstkTypeLib;

namespace VmBlueStacksBase.Internal
{
	public class BstkVBoxLock : BstkVBoxBase
	{
		public BstkVBoxLock(string name)
		{
			InternalOpenMachine(name, (LockType)3);
		}
	}
}
