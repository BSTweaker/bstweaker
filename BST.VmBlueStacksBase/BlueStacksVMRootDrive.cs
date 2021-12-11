using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public class BlueStacksVMRootDrive
	{
		public static IBlueStacksVMRootDrive GetRootDrive(string name, IAnyVMInfoPath infoPath, BlueStacksVMBaseInfo info)
		{
			if (AnyVMMain.Instance.GetType().Name.ToUpper().Contains("HYPER"))
			{
				if (!name.StartsWith("Android"))
				{
					return new BlueStacks5VMRootDriveHyperV(name, infoPath);
				}
				return new BlueStacksVMBaseRootDriveHyperV(name, infoPath);
			}
			return new BlueStacksVMBaseRootDriveVBox(name, infoPath, info);
		}
	}
}
