using System;
using System.Collections.Generic;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMMainDevice : IAnyVMMainDevice
	{
		private Dictionary<DevicePropertyKey, DevicePropertyState> dict;

		public bool CreateVM(VmCreateParam vmCreateParam)
		{
			string text;
			switch (vmCreateParam.AndroidVersion)
			{
			case 44:
				text = "4";
				break;
			case 71:
				text = "7";
				break;
			default:
				text = "5";
				break;
			}
			return string.IsNullOrEmpty(new NoxC().Run("add", "-name:NoxPlayer -systemtype:" + text));
		}

		public bool DeleteVM(string name)
		{
			return string.IsNullOrEmpty(new NoxC(name).Run("remove"));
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
			}
			return dict;
		}
	}
}
