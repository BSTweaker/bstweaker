using System.Collections.Generic;

namespace VirtualMachines
{
	public interface IAnyVMMainDevice
	{
		bool CreateVM(VmCreateParam vmCreateParam);

		bool DeleteVM(string name);

		Dictionary<DevicePropertyKey, DevicePropertyState> GetDeviceProperties();

		void ForceKill();
	}
}
