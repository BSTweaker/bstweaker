using System;
using System.Linq;
using System.Management;
using System.Security.Principal;
using System.Text;
using NLog;

namespace Engine
{
	public class DebugInfo
	{
		private readonly Logger log = LogManager.GetCurrentClassLogger();

		private bool IsElevated => new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

		public void Collect(string version)
		{
			new StringBuilder();
			try
			{
				object obj = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem").Get().Cast<ManagementObject>().Select((ManagementObject x) => x.GetPropertyValue("Caption"))
					.FirstOrDefault();
				obj = ((obj != null) ? obj.ToString() : "Unknown");
				obj = obj + (Environment.Is64BitOperatingSystem ? " x64" : " x86");
				obj = obj + " " + Environment.OSVersion;
				log.Debug("WindowsVersion:{0}", obj);
				log.Debug("NET Version:{0}", Environment.Version);
				log.Debug("Version:{0}", version);
				log.Debug("IsProcessElevated:{0}", IsElevated);
				log.Debug("Environment:{0}", AppDomain.CurrentDomain.BaseDirectory);
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
