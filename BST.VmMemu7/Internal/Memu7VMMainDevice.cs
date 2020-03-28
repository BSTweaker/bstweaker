using System;
using System.Collections.Generic;
using VirtualMachines;
using VmMemu7.Internal.Pipe;

namespace VmMemu7.Internal
{
	internal class Memu7VMMainDevice : IAnyVMMainDevice
	{
		private Dictionary<DevicePropertyKey, DevicePropertyState> dict;

		public bool CreateVM(VmCreateParam vmCreateParam)
		{
			string text;
			switch (vmCreateParam.AndroidVersion)
			{
			case 44:
				text = "44";
				break;
			case 71:
				text = ((vmCreateParam.Arch == "x64") ? "76" : "71");
				break;
			default:
				text = "51";
				break;
			}
			new MemuPipeConsole().SendCommand("CreateVm##MEmu" + text, out var answer);
			return answer.Contains("SUCCESS");
		}

		public bool DeleteVM(string name)
		{
			new MemuPipeConsole().SendCommand("RemoveVm##" + name + "##-y", out var answer);
			return answer.Contains("SUCCESS");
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
				dict.Add(DevicePropertyKey.androidid, DevicePropertyState.on);
				dict.Add(DevicePropertyKey.imsi, DevicePropertyState.both);
				dict.Add(DevicePropertyKey.simserial, DevicePropertyState.both);
				dict.Add(DevicePropertyKey.phonenumber, DevicePropertyState.both);
				dict.Add(DevicePropertyKey.wifissid, DevicePropertyState.both);
			}
			return dict;
		}
	}
}
