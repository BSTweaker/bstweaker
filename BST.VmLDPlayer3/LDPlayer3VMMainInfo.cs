using VirtualMachines;
using VmLDPlayerBase;

namespace VmLDPlayer3
{
	internal class LDPlayer3VMMainInfo : LDPlayerVMBaseMainInfo
	{
		protected override string PathToDnPlayerExe => ((LDPlayer3VMMainInfoPath)AnyVMMain.Instance.InfoPath).DnPlayerExe;

		protected override string[] SupportedVersion => new string[1] { "3.8" };
	}
}
