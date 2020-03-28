using System;
using System.Linq;
using Engine;
using FileEx;

namespace FileManager
{
	internal class EngineInitHelper
	{
		public string GetInitPathLeft()
		{
			string text = Settings.Instance.FmLastPathLeft;
			if (string.IsNullOrEmpty(text))
			{
				text = DriveInfoExW.GetDrives().Where((DriveInfoExW d) => d.IsReady).FirstOrDefault()
					.Name;
			}
			return text;
		}

		public string GetInitPathRight()
		{
			string text = Settings.Instance.FmLastPathRight;
			if (string.IsNullOrEmpty(text))
			{
				text = "/";
			}
			return text;
		}

		public string GetVmName(string path)
		{
			if (!path.StartsWith("/", StringComparison.InvariantCultureIgnoreCase))
			{
				return "Windows";
			}
			return MainEngine.Instance.AnyVMCollection.GetPrimaryVmName;
		}
	}
}
