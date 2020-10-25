using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseInfo : IAnyVMInfo
	{
		private string name;

		private string title;

		private int index;

		private Logger log = LogManager.GetCurrentClassLogger();

		public string Title
		{
			get
			{
				if (title == null)
				{
					string path = Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, "config", string.Format("leidian{0}.config", index));
					try
					{
						if (JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(path)).TryGetValue("statusSettings.playerName", out var value) && value != null && !string.IsNullOrEmpty(value.ToString()))
						{
							title = value.ToString();
						}
						else
						{
							title = name;
						}
					}
					catch (Exception value2)
					{
						log.Error(value2);
					}
				}
				return title;
			}
		}

		public LDPlayerVMBaseInfo(string name)
		{
			this.name = name;
			Match match = Regex.Match(name, "-(\\d{1,3})");
			index = (match.Success ? Convert.ToInt32(match.Groups[1].Value) : 0);
		}
	}
}
