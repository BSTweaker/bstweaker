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
				string[] source = new string[7] { "7.0", "7.1", "7.2", "7.3", "7.4", "7.5", "7.6" };
				string ver = Version;
				return source.Any((string v) => ver.StartsWith(v));
			}
		}
	}
}
