using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public class LDPlayerC
	{
		private string name;

		private int index;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		private string pathToExe;

		public LDPlayerC(string name)
			: this()
		{
			this.name = name;
			Match match = Regex.Match(name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}

		public LDPlayerC()
		{
			pathToExe = ((LDPlayerVMBaseMainInfoPath)AnyVMMain.Instance.InfoPath).LDConsoleExe;
		}

		internal string Run(string command, params string[] args)
		{
			string text = "";
			string text2 = string.Join(" ", args);
			try
			{
				string text3 = (string.IsNullOrEmpty(name) ? "" : string.Format("--index {0} ", index));
				ProcessStartInfo obj = new ProcessStartInfo(pathToExe, command + " " + text3 + " " + text2)
				{
					WorkingDirectory = AnyVMMain.Instance.InfoPath.ProgramDir
				};
				obj.SetDefault();
				using (Process process = Process.Start(obj))
				{
					text = process.StandardOutput.ReadToEnd().Trim() + process.StandardError.ReadToEnd().Trim();
					log.Debug(text);
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return text;
		}
	}
}
