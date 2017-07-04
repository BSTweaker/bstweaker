using System;
using System.Management;

namespace bs
{
	public class ComputerInfo
	{
		public string sTotalRam;

		public int iTotalRam;

		public string BusyRam;

		public static ComputerInfo GetRAM()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize,FreePhysicalMemory FROM Win32_OperatingSystem");
			ulong num = 0uL;
			ulong num2 = 0uL;
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				num = Convert.ToUInt64(item["TotalVisibleMemorySize"]);
				num2 = num - Convert.ToUInt64(item["FreePhysicalMemory"]);
			}
			return new ComputerInfo
			{
				iTotalRam = (int)num / 1024,
				sTotalRam = (num / 1024).ToString() + "Mb",
				BusyRam = (num2 / 1024).ToString() + "Mb"
			};
		}
	}
}
