using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace bs
{
	public class BackupInfo : IComparable
	{
		public static string HumanFormatDate = "yyyy.MM.dd-HH:mm:ss";

		public static string SavedFormatDate = "yyyy.MM.dd-HH.mm.ss";

		public bool Active { get; set; }

		public string FolderName { get; set; }

		public bool IsUsed { get; set; }

		public string ScriptName { get; set; }

		public string Comment { get; set; }

		public bool IsBad { get; set; }

		public DateTime SavedDateTime
		{
			get
			{
				DateTime result = default(DateTime);
				DateTime.TryParseExact(FolderName.Substring(0, SavedFormatDate.Length), SavedFormatDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
				return result;
			}
		}

		public int Pp
		{
			get
			{
				return (DateTime.UtcNow - SavedDateTime).Days + 1;
			}
		}

		public string HumanDateTime
		{
			get
			{
				return SavedDateTime.ToString(HumanFormatDate);
			}
		}

		public string PackageName
		{
			get
			{
				string result = "";
				try
				{
					result = FolderName.Split('-')[2];
				}
				catch (Exception e)
				{
					Logs.E("PackageName", e);
				}
				return result;
			}
		}

		public string OrderName { get; set; }

		public string FolderBackups
		{
			get
			{
				return new Order
				{
					OrderName = OrderName
				}.FolderBackups;
			}
		}

		public static BindingSource GetListBackupInfo(BindingSource BindingSourceOrderInfo)
		{
			BindingSource bindingSource = new BindingSource();
			bool flag = false;
			List<BackupInfo> list = Serialize.LoadListBackups();
			foreach (Order item2 in BindingSourceOrderInfo)
			{
				foreach (string folder in Utils.GetFolders(item2.FolderBackups))
				{
					if (Utils.GetFiles(Path.Combine(item2.FolderBackups, folder), "*.tar.gz").Count > 0)
					{
						BackupInfo item = new BackupInfo
						{
							Active = false,
							FolderName = folder,
							IsUsed = false,
							OrderName = item2.OrderName
						};
						if (!list.Contains(item))
						{
							list.Add(item);
							flag = true;
						}
					}
				}
				list.Sort((BackupInfo a1, BackupInfo a2) => a2.CompareTo(a1));
			}
			foreach (BackupInfo item3 in list)
			{
				bindingSource.Add(item3);
			}
			if (flag)
			{
				Serialize.SaveListBackups(bindingSource);
			}
			return bindingSource;
		}

		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is BackupInfo))
			{
				return false;
			}
			if (FolderName == ((BackupInfo)obj).FolderName)
			{
				return OrderName == ((BackupInfo)obj).OrderName;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return OrderName.GetHashCode() + FolderName.GetHashCode();
		}

		public int CompareTo(object obj)
		{
			BackupInfo backupInfo = obj as BackupInfo;
			if (backupInfo == null)
			{
				return 0;
			}
			return FolderName.CompareTo(backupInfo.FolderName);
		}
	}
}
