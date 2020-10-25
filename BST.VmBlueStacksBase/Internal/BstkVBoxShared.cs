using BstkTypeLib;

namespace VmBlueStacksBase.Internal
{
	public class BstkVBoxShared : BstkVBoxBase
	{
		public BstkVBoxShared(string name)
		{
			InternalOpenMachine(name, (LockType)1);
		}
	}
}
