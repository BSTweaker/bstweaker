using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using NLog;

namespace VirtualMachines
{
	internal class Memu7VMInfo : IAnyVMInfo
	{
		private Memu7VM vm;

		private string title;

		private Logger log = LogManager.GetCurrentClassLogger();

		public string Title
		{
			get
			{
				if (title == null)
				{
					string path = Path.Combine(vm.InfoPath.CurrentVmDataDir, vm.Name + ".memu");
					if (File.Exists(path))
					{
						string pattern = "name_tag\" value=\"(.*?)\"";
						try
						{
							Match match = Regex.Match(File.ReadAllText(path), pattern);
							if (match.Success)
							{
								title = WebUtility.HtmlDecode(match.Groups[1].Value ?? "");
							}
							else if (vm.Name.Length > 1)
							{
								title = string.Format("{0}{1}{2}", char.ToUpper(vm.Name[0]), char.ToUpper(vm.Name[1]), vm.Name.Substring(2).Replace("_", " ").Trim());
							}
						}
						catch (Exception value)
						{
							log.Error(value);
						}
					}
				}
				return title;
			}
		}

		public Memu7VMInfo(Memu7VM vm)
		{
			this.vm = vm;
		}
	}
}
