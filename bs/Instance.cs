using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;

namespace bs
{
	public class Instance
	{
		public string Name { get; set; }

		public string DisplayName { get; set; }

		public int BstAdbPort { get; set; }

		public int BstAndroidPort { get; set; }

		public string BstEmulatorName { get; set; }

		public string BstEmulatorNameTcp { get; set; }

		public Instance(string Name)
		{
			this.Name = Name;
			int result = 5555;
			int.TryParse(BsRegistry.Read(new BsRegistry.BsRegSummary(Path.Combine(BsRegistry.PATH_TO_GUEST, Name, "Config"), "BstAdbPort", RegistryValueKind.DWord)).ToString(), out result);
			BstAdbPort = ((result == 0) ? 5555 : result);
			int.TryParse(BsRegistry.Read(new BsRegistry.BsRegSummary(Path.Combine(BsRegistry.PATH_TO_GUEST, Name, "Config"), "BstAndroidPort", RegistryValueKind.DWord)).ToString(), out result);
			BstAndroidPort = ((result == 0) ? 9999 : result);
			BstEmulatorNameTcp = "127.0.0.1:" + BstAdbPort.ToString();
			BstEmulatorName = "emulator-" + (BstAdbPort - 1).ToString();
			DisplayName = BsRegistry.Read(new BsRegistry.BsRegSummary(Path.Combine(BsRegistry.PATH_TO_GUEST, Name, "Config"), "DisplayName", RegistryValueKind.String)).ToString();
		}

		public static List<Instance> GetList()
		{
			List<Instance> list = new List<Instance>();
			object obj = BsRegistry.Read(BsRegistry.VmList);
			if (obj.GetType().Equals(typeof(string[])))
			{
				string[] array = (string[])obj;
				foreach (string name in array)
				{
					list.Add(new Instance(name));
				}
			}
			else
			{
				list.Add(new Instance("Android"));
			}
			return list;
		}
	}
}
