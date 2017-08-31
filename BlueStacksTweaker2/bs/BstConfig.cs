using System.IO;

namespace bs
{
	public class BstConfig
	{
		public static string PathToBstConfigCfg { get; set; }

		public string Name { get; set; }

		public bool OnOff { get; set; }

		public bool Available { get; set; }

		public BstConfig()
		{
			PathToBstConfigCfg = Path.Combine(Info.ClientInstallDir, P.FILE.XML.Bst_config);
		}

		public BstConfig(string Name, bool AutoLoad = false)
		{
			PathToBstConfigCfg = Path.Combine(Info.ClientInstallDir, P.FILE.XML.Bst_config);
			this.Name = Name;
			if (AutoLoad)
			{
				Load();
			}
		}

		public void Load()
		{
			Available = CheckBstConfig();
			OnOff = Available && BsXml.ReadBstConfig(Name);
		}

		public bool Save()
		{
			BsXml.WriteBstConfig(Name, OnOff);
			return true;
		}

		public bool CheckBstConfig()
		{
			return BsXml.CheckBstConfig(Name);
		}
	}
}
