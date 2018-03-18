using System.Collections.Generic;

namespace bs
{
	public class bBsStaticInfo
	{
		private string name;

		private string path;

		public string Name
		{
			get
			{
				return name;
			}
		}

		public string Path
		{
			get
			{
				return path;
			}
		}

		public new string ToString()
		{
			return Name + " " + Path;
		}

		private bBsStaticInfo(string Name, string Path)
		{
			name = Name;
			path = Path;
		}

		public static List<bBsStaticInfo> GetBsStaticInfoList()
		{
			return new List<bBsStaticInfo>
			{
				new bBsStaticInfo(Lng.PROGRAM_DIR, bRegistryManager.Instance.InstallDir),
				new bBsStaticInfo(Lng.USERDATA_DIR, bRegistryManager.Instance.DataDir),
				new bBsStaticInfo(Lng.VERSION, bRegistryManager.Instance.Version),
				new bBsStaticInfo(Lng.CLIENT_VERSION, bClientRegistryManager.Instance.ClientVersion)
			};
		}
	}
}
