using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace bs
{
	public class DeviceInfo
	{
		public bool IsUsed { get; set; }

		public string FileName { get; set; }

		public string Version { get; set; }

		public int iVersion
		{
			get
			{
				int result = 40;
				int.TryParse(Version.Substring(0, 3).Replace(".", ""), out result);
				return result;
			}
		}

		public static List<DeviceInfo> GetListDeviceInfo()
		{
			List<string> files = Utils.GetFiles(P.DIR.ACCHANGER.Device, "*.xml");
			List<DeviceInfo> list = Serialize.LoadListDevices();
			bool flag = false;
			foreach (string item in files)
			{
				DeviceInfo deviceInfo = new DeviceInfo
				{
					IsUsed = false,
					FileName = item
				};
				foreach (string item2 in Utils.GetTextFromFile(P.DIR.ACCHANGER.Device, item))
				{
					Match match = new Regex("<string name=\"release\">(.{1,5})</string>").Match(item2);
					if (match.Success)
					{
						deviceInfo.Version = match.Groups[1].Value.Trim();
						if (!list.Contains(deviceInfo))
						{
							list.Add(deviceInfo);
							flag = true;
						}
					}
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
