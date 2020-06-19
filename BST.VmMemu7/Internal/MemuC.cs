using System.Diagnostics;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmMemu7.Internal
{
	internal class MemuC
	{
		private string name;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public MemuC(string name)
		{
			this.name = name;
		}

		public MemuC()
		{
		}

		internal string Run(params string[] args)
		{
			string text = string.Join(" ", args);
			string text2 = (string.IsNullOrEmpty(name) ? "" : ("-n " + name + " "));
			ProcessStartInfo obj = new ProcessStartInfo(((Memu7VMMainInfoPath)AnyVMMain.Instance.InfoPath).MemucExe, text2 + " " + text)
			{
				WorkingDirectory = ((Memu7VMMainInfoPath)AnyVMMain.Instance.InfoPath).MemuDir
			};
			obj.SetDefault();
			using (Process process = Process.Start(obj))
			{
				string text3 = process.StandardOutput.ReadToEnd().Trim() + process.StandardError.ReadToEnd().Trim();
				process.WaitForExit(10000);
				log.Debug(text3);
				return text3;
			}
		}
	}
}
