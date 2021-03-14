using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public class LD
	{
		private string name;

		private int index;

		private string pathToExe;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public LD(string name)
		{
			this.name = name;
			Match match = Regex.Match(name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
			pathToExe = ((LDPlayerVMBaseMainInfoPath)AnyVMMain.Instance.InfoPath).LDExe;
		}

		public string Run(string command, params string[] args)
		{
			string result = "";
			string arg = string.Join(" ", args);
			try
			{
				ProcessStartInfo obj = new ProcessStartInfo(pathToExe, string.Format("-s {0} {1} {2}", index, command, arg))
				{
					WorkingDirectory = AnyVMMain.Instance.InfoPath.ProgramDir
				};
				obj.SetDefault();
				using (Process process = Process.Start(obj))
				{
					result = process.StandardOutput.ReadToEnd().Trim() + process.StandardError.ReadToEnd().Trim();
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}
	}
}
