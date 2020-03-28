using BstkTypeLib;

namespace VmBlueStacks4.Internal
{
	public class BstkVBoxShared : BstkVBoxBase
	{
		public BstkVBoxShared(string name)
		{
			InternalOpenMachine(name, (LockType)1);
		}
	}
}
