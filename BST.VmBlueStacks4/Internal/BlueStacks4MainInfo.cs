using System.Linq;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4MainInfo : IAnyVMMainInfo
	{
		public string Version => RegistryManager.Instance.Version;

		public bool IsVersionSupport
		{
			get
			{
				string[] source = new string[5] { "4.150", "4.160", "4.170", "4.180", "4.190" };
				string ver = Version;
				return source.Any((string v) => ver.StartsWith(v));
			}
		}
	}
}
