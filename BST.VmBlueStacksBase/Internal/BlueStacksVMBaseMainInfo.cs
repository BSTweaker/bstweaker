using System.Linq;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseMainInfo : IAnyVMMainInfo
	{
		public string Version => RegistryManager.Instance.Version;

		public bool IsVersionSupport
		{
			get
			{
				string[] source = new string[27]
				{
					"4.150", "4.160", "4.170", "4.180", "4.190", "4.200", "4.205", "4.210", "4.215", "4.220",
					"4.230", "4.240", "4.250", "4.260", "4.270", "4.280", "5.0.", "5.1.", "5.2", "5.3",
					"5.4", "5.5", "5.6", "5.7", "5.8", "5.9", "5.10"
				};
				string ver = Version;
				return source.Any((string v) => ver.StartsWith(v));
			}
		}
	}
}
