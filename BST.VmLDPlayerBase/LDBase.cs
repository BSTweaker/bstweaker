using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDBase
	{
		private string name;

		private int index;

		private string workingDir;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		protected abstract string InfoPath { get; }

		public LDBase(string name)
		{
			this.name = name;
			workingDir = AnyVMMain.Instance.InfoPath.ProgramDir;
			Match match = Regex.Match(name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}

		public bool Run(string arg, out string answer, bool needLog = true)
		{
			bool result = false;
			answer = "";
			try
			{
				ProcessStartInfo obj = new ProcessStartInfo(InfoPath, string.Format("-s {0} {1}", index, arg))
				{
					WorkingDirectory = workingDir
				};
				obj.SetDefault();
				using (Process process = Process.Start(obj))
				{
					answer = process.StandardOutput.ReadToEnd().Trim() + process.StandardError.ReadToEnd().Trim();
					if (needLog)
					{
						log.Debug(answer);
					}
					result = !answer.Contains("not found emulator!");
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
