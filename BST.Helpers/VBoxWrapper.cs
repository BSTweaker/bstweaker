using System;
using System.Text.RegularExpressions;
using NLog;

namespace Helpers
{
	public class VBoxWrapper
	{
		private readonly Logger log = LogManager.GetCurrentClassLogger();

		private VBox vbox;

		public VBoxWrapper(VBox vbox)
		{
			this.vbox = vbox;
		}

		public bool GetVmInfo(string name, string pattern, out string value)
		{
			DateTime now = DateTime.Now;
			value = "";
			string text = "showvminfo " + name + " --machinereadable";
			string output;
			bool num = vbox.SendCommand(text, out output, pattern);
			if (num)
			{
				Match match = Regex.Match(output, pattern + "=\"(.*)\"");
				if (match.Success)
				{
					value = match.Groups[1].Value;
				}
			}
			log.Debug("Time " + text + " " + (DateTime.Now - now).TotalMilliseconds.ToString());
			return num;
		}

		public bool GetHdInfo(string name, string pattern, out string value)
		{
			value = "";
			DateTime now = DateTime.Now;
			string text = "showhdinfo " + name;
			string output;
			bool num = vbox.SendCommand(text, out output, pattern);
			if (num)
			{
				Match match = Regex.Match(output, pattern + "[\\s]*(.*)");
				if (match.Success)
				{
					value = match.Groups[1].Value;
				}
			}
			log.Debug("Time " + text + " " + (DateTime.Now - now).TotalMilliseconds.ToString());
			return num;
		}
	}
}
