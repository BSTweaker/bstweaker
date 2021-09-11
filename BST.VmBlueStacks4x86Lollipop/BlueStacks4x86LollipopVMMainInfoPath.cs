using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x86Lollipop
{
	internal class BlueStacks4x86LollipopVMMainInfoPath : BlueStacksVMBaseMainInfoPath
	{
		public override string GetSharedFolderAndroid(SharedFolders key)
		{
			switch (key)
			{
			case SharedFolders.Documents:
				return "/mnt/sdcard/windows/Documents";
			case SharedFolders.Pictures:
				return "/mnt/sdcard/windows/Pictures";
			case SharedFolders.InputMapper:
				return "/mnt/sdcard/windows/InputMapper";
			case SharedFolders.BstSharedFolder:
				return "/mnt/sdcard/windows/BstSharedFolder";
			default:
				return "";
			}
		}
	}
}
