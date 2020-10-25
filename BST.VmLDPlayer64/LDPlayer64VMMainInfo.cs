using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer64
{
	internal class LDPlayer64VMMainInfo : LDPlayerVMBaseMainInfo
	{
		protected override string PathToDnPlayerExe => ((LDPlayerVMBaseMainInfoPath)AnyVMMain.Instance.InfoPath).DnPlayerExe;

		protected override string[] SupportedVersion => new string[2] { "4.0", "4.1" };
	}
}
