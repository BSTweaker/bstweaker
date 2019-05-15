using System;
using System.IO;
using System.Security.AccessControl;

namespace bs
{
	public class Oem
	{
		public static string PathToOemCfg { get; set; }

		public string Name { get; set; }

		public bool OnOff { get; set; }

		public bool Available { get; set; }

		public Oem()
		{
			PathToOemCfg = Path.Combine(RegistryManager.Instance.DataDir, P.FILE.XML.Oem);
		}

		public Oem(string Name, bool AutoLoad = false)
		{
			PathToOemCfg = Path.Combine(RegistryManager.Instance.DataDir, P.FILE.XML.Oem);
			this.Name = Name;
			if (AutoLoad)
			{
				Load();
			}
		}

		public void Load()
		{
			Available = CheckOem();
			OnOff = Available && BsXml.ReadOem(Name);
		}

		public bool Save()
		{
			bool result = false;
			if (Name == OemEnum.IsUseFrontendBanner.ToString())
			{
				if (OnOff)
				{
					try
					{
						string installDir = Info.GM.InstallDir;
						string account = string.Format("{0}\\{1}", Environment.UserDomainName, Environment.UserName);
						Acl.RemoveDirectorySecurity(installDir, account, FileSystemRights.WriteData, AccessControlType.Deny);
						BsXml.WriteOem(Name, OnOff);
						result = true;
					}
					catch (Exception e)
					{
						Logs.E(S.Action.OEM_CHANGE, e);
					}
				}
				else
				{
					try
					{
						string installDir2 = Info.GM.InstallDir;
						if (Directory.Exists(installDir2))
						{
							FileInfo[] files = new DirectoryInfo(installDir2).GetFiles("*.jpg", SearchOption.TopDirectoryOnly);
							for (int i = 0; i < files.Length; i++)
							{
								files[i].Delete();
							}
							string account2 = string.Format("{0}\\{1}", Environment.UserDomainName, Environment.UserName);
							Acl.AddDirectorySecurity(installDir2, account2, FileSystemRights.WriteData, AccessControlType.Deny);
							BsXml.WriteOem(Name, OnOff);
							result = true;
						}
					}
					catch (Exception e2)
					{
						Logs.E(S.Action.OEM_CHANGE, e2);
					}
				}
			}
			else
			{
				BsXml.WriteOem(Name, OnOff);
				result = true;
			}
			return result;
		}

		public bool CheckOem()
		{
			return BsXml.CheckOem(Name);
		}
	}
}
