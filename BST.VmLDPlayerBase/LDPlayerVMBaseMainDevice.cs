using System;
using System.Collections.Generic;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseMainDevice : IAnyVMMainDevice
	{
		private Dictionary<DevicePropertyKey, DevicePropertyState> dict;

		public bool CreateVM(VmCreateParam vmCreateParam)
		{
			return string.IsNullOrEmpty(new LDPlayerC().Run("add"));
		}

		public bool DeleteVM(string name)
		{
			return string.IsNullOrEmpty(new LDPlayerC(name).Run("remove"));
		}

		public void ForceKill()
		{
			throw new NotImplementedException();
		}

		public Dictionary<DevicePropertyKey, DevicePropertyState> GetDeviceProperties()
		{
			if (dict == null)
			{
				dict = new Dictionary<DevicePropertyKey, DevicePropertyState>();
				dict.Add(DevicePropertyKey.imei, DevicePropertyState.both);
				dict.Add(DevicePropertyKey.androidid, DevicePropertyState.both);
				dict.Add(DevicePropertyKey.imsi, DevicePropertyState.both);
				dict.Add(DevicePropertyKey.simserial, DevicePropertyState.both);
				dict.Add(DevicePropertyKey.phonenumber, DevicePropertyState.both);
			}
			return dict;
		}
	}
}
