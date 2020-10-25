using VirtualMachines;

namespace VmBlueStacksBase
{
	public class BlueStacksVMRootDrive
	{
		public static IBlueStacksVMRootDrive GetRootDrive(string name, IAnyVMInfoPath infoPath)
		{
			if (AnyVMMain.Instance.GetType().Name.ToUpper().Contains("HYPER"))
			{
				return new BlueStacksVMBaseRootDriveHyperV(name, infoPath);
			}
			return new BlueStacksVMBaseRootDriveVBox(name, infoPath);
		}
	}
}
