using System.Collections.Generic;

namespace bs
{
	public class DeviceInfo
	{
		public bool IsUsed { get; set; }

		public string FileName { get; set; }

		public static List<DeviceInfo> GetListDeviceInfo()
		{
			List<string> files = Utils.GetFiles(P.DIR.ACCHANGER.Device, "*.xml");
			List<DeviceInfo> list = Serialize.LoadListDevices();
			bool flag = false;
			foreach (string item2 in files)
			{
				DeviceInfo item = new DeviceInfo
				{
					IsUsed = false,
					FileName = item2
				};
				if (!list.Contains(item))
				{
					list.Add(item);
					flag = true;
				}
			}
			list.Sort((DeviceInfo a1, DeviceInfo a2) => a1.CompareTo(a2));
			if (flag)
			{
				Serialize.SaveListDevices(list);
			}
			return list;
		}

		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is DeviceInfo))
			{
				return false;
			}
			return FileName == ((DeviceInfo)obj).FileName;
		}

		public override int GetHashCode()
		{
			return FileName.GetHashCode();
		}

		public int CompareTo(object obj)
		{
			DeviceInfo deviceInfo = obj as DeviceInfo;
			if (deviceInfo == null)
			{
				return 0;
			}
			return FileName.CompareTo(deviceInfo.FileName);
		}
	}
}
