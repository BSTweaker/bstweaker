using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using VirtualMachines;

namespace VmMemu7.Internal
{
	internal class MemuConfigCache
	{
		private readonly Memu7VM vm;

		private Dictionary<string, string> dict;

		private readonly string path;

		public MemuConfigCache(Memu7VM vm)
		{
			this.vm = vm;
			dict = new Dictionary<string, string>();
			path = Path.Combine(vm.InfoPath.CurrentVmDataDir, "config.cache");
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			string pattern = "<(.*)\\svalue=\"(.*)\"/>";
			for (int i = 0; i < array.Length; i++)
			{
				Match match = Regex.Match(array[i], pattern);
				if (match.Success)
				{
					dict[match.Groups[1].Value] = match.Groups[2].Value;
				}
			}
		}

		public bool Restore()
		{
			try
			{
				if (dict.Count > 0)
				{
					File.WriteAllLines(path, dict.Select((KeyValuePair<string, string> pair) => "<" + pair.Key + " value=\"" + pair.Value + "\"/>").ToArray());
				}
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		public bool SetValue(string key, string value)
		{
			try
			{
				dict[key] = value;
				File.WriteAllLines(path, dict.Select((KeyValuePair<string, string> pair) => "<" + pair.Key + " value=\"" + pair.Value + "\"/>").ToArray());
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		public string GetValue(string key)
		{
			dict.TryGetValue(key, out var value);
			return value;
		}
	}
}
