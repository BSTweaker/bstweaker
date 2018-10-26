using System;
using System.Data;
using System.IO;

namespace bs
{
	public class BackupDevice
	{
		public enum HeaderEnums
		{
			CurrentBackupDevice,
			Name,
			FullPathToProfile
		}

		public string Name { get; set; }

		public string UUID { get; set; }

		public string Phone { get; set; }

		public Resolution CurrentResolution { get; set; }

		public bool GetFromRegistry()
		{
			bool result = false;
			try
			{
				UUID = Info.Guid;
				string text = BSTweakerReg.ReadPhone();
				if (!string.IsNullOrEmpty(text))
				{
					Phone = text;
				}
				else
				{
					Phone = string.Empty;
				}
				CurrentResolution = new Resolution().Read();
				result = true;
			}
			catch (Exception e)
			{
				Logs.E("GetFromReg", e);
			}
			return result;
		}

		public bool SetToRegistry()
		{
			try
			{
				Info.Guid = UUID;
				if (string.IsNullOrEmpty(Phone))
				{
					Phone = string.Empty;
				}
				BSTweakerReg.WritePhone(Phone);
				CurrentResolution.Write();
			}
			catch (Exception e)
			{
				Logs.E(S.Action.WRITE_TO_REG, e);
				return false;
			}
			return true;
		}

		public bool SaveToFile()
		{
			bool result = false;
			try
			{
				Directory.CreateDirectory(P.DIR.Tweaker.Backup);
				Directory.CreateDirectory(Path.Combine(P.DIR.Tweaker.Backup, Name));
				string fileName = Path.Combine(P.DIR.Tweaker.Backup, Name, "Settings.xml");
				Serialize.SaveClass<BackupDevice>(this, fileName);
				result = true;
			}
			catch (Exception e)
			{
				Logs.E("SaveToFile", e);
			}
			return result;
		}

		public void LoadFromFile(string FileName)
		{
		}

		public static DataTable GetDataTableBackupDevice(string Folder)
		{
			new DataTable();
			return Utils.ConvertToDataTable(Utils.GetBackupDeviceInfoList(Folder));
		}

		public static bool GetAccountDB(string BackupName)
		{
			string text = Path.Combine(P.DIR.Tweaker.Backup, BackupName, "accounts.db");
			bool flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chown 2000 /data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chmod 666 /data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardOutput).Run()) && new Adb("pull -p " + Global.anr + "/data/system/users/0/accounts.db \"" + text + "\"", Adb.Redirect.RedirectStandardError).Run().Contains("100%") && string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chown 1000 /data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardOutput).Run());
			Logs.L_5(S.Action.GET_ACCOUNTS_DB, flag);
			return flag;
		}

		public static bool PushAccountDB(string BackupName)
		{
			string text = Path.Combine(P.DIR.Tweaker.Backup, BackupName, "accounts.db");
			new Adb("shell " + Global.su0 + " touch /data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardOutput).Run();
			bool flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chown 2000.1000 /data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chmod 666 /data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardOutput).Run()) && new Adb("push \"" + text + "\" " + Global.anr + "/data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardError).Run().Contains("bytes") && string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chown 1000 /data/system/users/0/accounts.db", Adb.Redirect.RedirectStandardOutput).Run());
			Logs.L_5(S.Action.LOAD_ACCOUNTS_DB, flag);
			return flag;
		}
	}
}
