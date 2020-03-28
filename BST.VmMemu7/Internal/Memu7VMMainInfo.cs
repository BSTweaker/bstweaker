using System.Diagnostics;
using System.Linq;
using VirtualMachines;

namespace VmMemu7.Internal
{
	internal class Memu7VMMainInfo : IAnyVMMainInfo
	{
		public string Version => FileVersionInfo.GetVersionInfo(((Memu7VMMainInfoPath)AnyVMMain.Instance.InfoPath).MemuExe).ProductVersion;

		public bool IsVersionSupport
		{
			get
			{
				string[] source = new string[2] { "7.0", "7.1" };
				string ver = Version;
				return source.Any((string v) => ver.StartsWith(v));
			}
		}
	}
}
