using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace bs
{
	public static class Info
	{
		public class BsDiskInfo
		{
			public string DiskName { get; set; }

			public string DiskSize { get; set; }

			public string FullPath { get; set; }

			public BsDiskInfo(string DiskName, string DiskSize, string FullPath)
			{
				this.DiskName = DiskName;
				this.DiskSize = DiskSize;
				this.FullPath = FullPath;
			}
		}

		public static class GM
		{
			public static string InstallDir
			{
				get
				{
					return (string)BsRegistry.Read(BsRegistry.GM_INSTALL_DIR);
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_INSTALL_DIR, value);
				}
			}

			public static string AvatarUrl
			{
				get
				{
					return (string)BsRegistry.Read(BsRegistry.GM_USER_AVATAR_URL);
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_USER_AVATAR_URL, value);
				}
			}

			public static string Nickname
			{
				get
				{
					return (string)BsRegistry.Read(BsRegistry.GM_USER_NICKNAME);
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_USER_NICKNAME, value);
				}
			}

			public static string RegisteredEmail
			{
				get
				{
					return (string)BsRegistry.Read(BsRegistry.GM_USER_REGISTERED_EMAIL);
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_USER_REGISTERED_EMAIL, value);
				}
			}

			public static string Token
			{
				get
				{
					return (string)BsRegistry.Read(BsRegistry.GM_USER_TOKEN, false);
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_USER_TOKEN, value, false);
				}
			}

			public static int OneTimeSetupDone
			{
				get
				{
					int result;
					int.TryParse(BsRegistry.Read(BsRegistry.GM_ONE_TIME_SETUP_DONE).ToString(), out result);
					return result;
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_ONE_TIME_SETUP_DONE, value);
				}
			}

			public static int IsFirstTimeLaunch
			{
				get
				{
					int result;
					int.TryParse(BsRegistry.Read(BsRegistry.GM_IS_FIRST_TIME_LAUNCH).ToString(), out result);
					return result;
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_IS_FIRST_TIME_LAUNCH, value);
				}
			}

			public static int IsPremium
			{
				get
				{
					int result;
					int.TryParse(BsRegistry.Read(BsRegistry.GM_IS_PREMIUM).ToString(), out result);
					return result;
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_IS_PREMIUM, value);
				}
			}

			public static int IsUpgraded
			{
				get
				{
					int result;
					int.TryParse(BsRegistry.Read(BsRegistry.GM_IS_UPGRADED).ToString(), out result);
					return result;
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_IS_UPGRADED, value);
				}
			}

			public static int IsUserSignedIn
			{
				get
				{
					int result;
					int.TryParse(BsRegistry.Read(BsRegistry.GM_IS_USER_SIGNED_IN).ToString(), out result);
					return result;
				}
				set
				{
					BsRegistry.Write(BsRegistry.GM_IS_USER_SIGNED_IN, value);
				}
			}

			public static int IsOneTimeSetupDone
			{
				get
				{
					int result = 1;
					if (BsRegistry.IsExist(BsRegistry.IsOneTimeSetupDone))
					{
						int.TryParse(BsRegistry.Read(BsRegistry.IsOneTimeSetupDone).ToString(), out result);
						result = ((result != 1) ? 1 : 0);
					}
					return result;
				}
				set
				{
					BsRegistry.Write(BsRegistry.IsOneTimeSetupDone, value);
				}
			}
		}

		public static RootState IsRootUnlocked
		{
			get
			{
				RootState rootState = RootState.Unknown;
				string text = (string.IsNullOrEmpty(BSTweakerReg.BlueStacksAndroidNum) ? "_0" : BSTweakerReg.BlueStacksAndroidNum);
				Path.Combine(P.DIR.BS.Android, BSTweakerReg.BlueStacksAndroid + ".bstk");
				string empty = string.Empty;
				if (File.Exists(Path.Combine(P.DIR.BS.Android, "Root" + text + ".vdi")))
				{
					return RootState.Unlocked;
				}
				return RootState.Locked;
			}
		}

		public static string InstallDir
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.INSTALL_DIR, false);
			}
			set
			{
				BsRegistry.Write(BsRegistry.INSTALL_DIR, value);
			}
		}

		public static string ClientInstallDir
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.CLIENT_INSTALL_DIR, false);
			}
			set
			{
				BsRegistry.Write(BsRegistry.CLIENT_INSTALL_DIR, value);
			}
		}

		public static string DownloadedUpdateFile
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.DownloadedUpdateFile, false);
			}
			set
			{
				BsRegistry.Write(BsRegistry.DownloadedUpdateFile, value);
			}
		}

		public static bool IsSystemGuidExist
		{
			get
			{
				return !string.IsNullOrEmpty((string)BsRegistry.Read(BsRegistry.SYSTEM_GUID));
			}
		}

		public static string DataDir
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.DATA_DIR, false);
			}
			set
			{
				BsRegistry.Write(BsRegistry.DATA_DIR, value);
			}
		}

		public static string LogDir
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.LOG_DIR);
			}
			set
			{
				BsRegistry.Write(BsRegistry.LOG_DIR, value);
			}
		}

		public static string UserDefinedDir
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.USER_DEFINED_DIR);
			}
			set
			{
				BsRegistry.Write(BsRegistry.USER_DEFINED_DIR, value);
			}
		}

		public static string ClientVersion
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.CLIENT_VERSION);
			}
			set
			{
				BsRegistry.Write(BsRegistry.CLIENT_VERSION, value);
			}
		}

		public static string Initrd
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.INITRD);
			}
			set
			{
				BsRegistry.Write(BsRegistry.INITRD, value);
			}
		}

		public static string Kernel
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.KERNEL);
			}
			set
			{
				BsRegistry.Write(BsRegistry.KERNEL, value);
			}
		}

		public static string RootVdi
		{
			get
			{
				return Path.Combine(P.DIR.BS.Android, P.FILE.Root_vdi);
			}
			set
			{
				BsRegistry.Write(BsRegistry.DEVICE_0, value);
			}
		}

		public static string DataVdi
		{
			get
			{
				string text = Path.Combine(P.DIR.BS.Android, P.FILE.Data_vdi);
				if (Global.BlueStacks35 | Global.BlueStacks3N)
				{
					text = text.Replace(".vdi", "") + BSTweakerReg.BlueStacksAndroidNum + ".vdi";
				}
				return text;
			}
			set
			{
				BsRegistry.Write(BsRegistry.DEVICE_1, value);
			}
		}

		public static string SDCardVdi
		{
			get
			{
				string text = Path.Combine(P.DIR.BS.Android, P.FILE.SDCard_vdi);
				if (Global.BlueStacks35)
				{
					text = text.Replace(".vdi", "") + BSTweakerReg.BlueStacksAndroidNum + ".vdi";
				}
				return text;
			}
			set
			{
				BsRegistry.Write(BsRegistry.DEVICE_2, value);
			}
		}

		public static string PrebundledVdi
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.DEVICE_3, false);
			}
			set
			{
				BsRegistry.Write(BsRegistry.DEVICE_3, value);
			}
		}

		public static string SharedFolder0
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.Shared_FOLDER_0);
			}
			set
			{
				BsRegistry.Write(BsRegistry.Shared_FOLDER_0, value);
			}
		}

		public static string SharedFolder1
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.Shared_FOLDER_1_Path);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
				}
				BsRegistry.Write(BsRegistry.Shared_FOLDER_1_Path, value);
			}
		}

		public static string SharedFolder3
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.Shared_FOLDER_3_Path);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
				}
				BsRegistry.Write(BsRegistry.Shared_FOLDER_3_Path, value);
			}
		}

		public static string SharedFolder5
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.Shared_FOLDER_5);
			}
			set
			{
				BsRegistry.Write(BsRegistry.Shared_FOLDER_5, value);
			}
		}

		public static string ManifestUrl
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.ManifestUrl, false);
			}
			set
			{
				BsRegistry.Write(BsRegistry.ManifestUrl, value, false);
			}
		}

		public static int Forced
		{
			get
			{
				int result = -1;
				int.TryParse(BsRegistry.Read(BsRegistry.Forced).ToString(), out result);
				return result;
			}
			set
			{
				BsRegistry.Write(BsRegistry.Forced, value, false);
			}
		}

		public static int GlRenderMode
		{
			get
			{
				int result;
				int.TryParse(BsRegistry.Read(BsRegistry.GL_RENDER_MODE).ToString(), out result);
				return result;
			}
			set
			{
				BsRegistry.Write(BsRegistry.GL_RENDER_MODE, value);
			}
		}

		public static int RAM
		{
			get
			{
				int result = 1856;
				int.TryParse(BsRegistry.Read(BsRegistry.RAM).ToString(), out result);
				return result;
			}
			set
			{
				BsRegistry.Write(BsRegistry.RAM, value);
				VirtualBox.SetRam(value);
			}
		}

		public static string Guid
		{
			get
			{
				string empty = string.Empty;
				if (Global.IsSystemGuidExist)
				{
					empty = (string)BsRegistry.Read(BsRegistry.SYSTEM_GUID, false);
					if (string.IsNullOrEmpty(empty))
					{
						empty = (string)BsRegistry.Read(BsRegistry.SYSTEM_UUID, false);
					}
				}
				else
				{
					List<string> list = new List<string>();
					empty = ((BsGUID.HdPlusDevicesStateChecker != BsGUID.HdUUIDState.Patched || (list = Utils.GetTextFromFile(Utils.NativeSystemPath, "csproduct_get_UUID")).Count <= 0) ? Utils.ProcessStartWithRedirectStandardOutput("wmic", "csproduct get UUID").Replace("UUID", string.Empty).Trim() : list[0]);
				}
				return empty;
			}
			set
			{
				bool flag = true;
				if (Global.IsSystemGuidExist)
				{
					try
					{
						string base64GuidString = RegistryManager.Instance.Base64GuidString;
						if (!string.IsNullOrEmpty(base64GuidString))
						{
							string text = Base64Decode(base64GuidString);
							text = ((!Regex.Match(text, "\\{.*\\}").Success) ? (text + "\n{" + value + "}") : Regex.Replace(text, "{[\\s|\\S]*}", "{" + value + "}"));
							string base64GuidString2 = Base64Encode(text);
							RegistryManager.Instance.Base64GuidString = base64GuidString2;
						}
					}
					catch (Exception e)
					{
						Logs.E(S.Action.GUID, e);
					}
					BsRegistry.Write(BsRegistry.SYSTEM_GUID, value);
				}
				else
				{
					try
					{
						using (StreamWriter streamWriter = new StreamWriter(new FileStream(Path.Combine(Utils.NativeSystemPath, "csproduct_get_UUID"), FileMode.Create, FileAccess.Write)))
						{
							streamWriter.WriteLine(value.ToString());
						}
					}
					catch (Exception e2)
					{
						Logs.E(S.Catch.WriteToFile, e2);
						flag = false;
					}
				}
				Logs.L_5(S.Action.GUID, flag);
			}
		}

		public static string UserGUID
		{
			get
			{
				Dictionary<string, string> boot_Param_Dictionary = Boot_Param_Dictionary;
				if (!boot_Param_Dictionary.ContainsKey("GUID"))
				{
					return string.Empty;
				}
				return boot_Param_Dictionary["GUID"];
			}
			set
			{
				string userGUID = UserGUID;
				string value2 = ((string)BsRegistry.Read(BsRegistry.BOOT_PARAMETERS)).Replace("GUID=" + userGUID, "GUID=" + value);
				BsRegistry.Write(BsRegistry.BOOT_PARAMETERS, value2);
				BsRegistry.Write(BsRegistry.USER_GUID, value);
				BsRegistry.Write(BsRegistry.OPEN_SENSOR_DEVICE_ID, value);
			}
		}

		public static Dictionary<string, string> Boot_Param_Dictionary
		{
			get
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				string[] array = ((string)BsRegistry.Read(BsRegistry.BOOT_PARAMETERS)).Split(' ');
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text) && text.Contains('='))
					{
						string key = text.Split('=')[0];
						string value = text.Split('=')[1];
						dictionary.Add(key, value);
					}
				}
				return dictionary;
			}
		}

		public static string RootSize
		{
			get
			{
				return getSize(RootVdi);
			}
		}

		public static string DataSize
		{
			get
			{
				return getSize(DataVdi);
			}
		}

		public static string SDCardSize
		{
			get
			{
				return getSize(SDCardVdi);
			}
		}

		public static string AndroidID
		{
			get
			{
				string text = null;
				if (Adb.AdbConnected())
				{
					text = new Adb("shell \"echo \"\"\"select value from secure where name = 'android_id';\"\"\" |" + Global.su0 + " sqlite3 /data/data/com.android.providers.settings/databases/settings.db", Adb.Redirect.RedirectStandardOutput).Run();
				}
				Logs.L_4(S.Action.ADB, S.ADB.GET_ANDROID_ID, text, !string.IsNullOrEmpty(text));
				return text;
			}
			set
			{
				string text = null;
				if (Adb.AdbConnected())
				{
					if (string.IsNullOrEmpty(value))
					{
						value = Utils.RandomHEX(16);
					}
					text = new Adb("shell \"echo \"\"\"update secure set value = '" + value + "' where name = 'android_id';\"\"\" |" + Global.su0 + " sqlite3 /data/data/com.android.providers.settings/databases/settings.db", Adb.Redirect.RedirectStandardOutput).Run();
				}
				Logs.L_4(S.Action.ADB, S.ADB.SET_ANDROID_ID, text, string.IsNullOrEmpty(text));
			}
		}

		public static string Phone
		{
			set
			{
				bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " touch /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " chmod 666 /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell \"cat /dev/null > /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run()) && new Adb("push \"" + Path.Combine(P.DIR.Tweaker.Phones, value) + "\" " + Global.anr + "/data/.bluestacks.prop", Adb.Redirect.RedirectStandardError).Run().Contains("bytes") && string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " chmod 664 /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run());
				Logs.L_4(S.Action.ADB, S.ADB.SET_PHONE, flag);
				if (flag)
				{
					BSTweakerReg.WritePhone(value);
				}
			}
		}

		public static string GoogleAdvID
		{
			get
			{
				string result = string.Empty;
				if (Adb.AdbConnected())
				{
					string[] array = new Adb("shell \"" + Global.su0 + " cat /data/data/com.google.android.gms/shared_prefs/adid_settings.xml \"", Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
					foreach (string text in array)
					{
						string text2 = "<string name=\"adid_key\">";
						if (text.Contains(text2))
						{
							result = text.Trim().Replace(text2, "").Replace("</string>", "");
							break;
						}
					}
				}
				return result;
			}
			set
			{
				bool flag = Adb.AdbConnected();
				if (flag)
				{
					string value2 = new Adb("shell " + Global.su0 + " pm clear com.google.android.gms", Adb.Redirect.RedirectStandardOutput).Run();
					flag = string.IsNullOrEmpty(value2) | "Success".Equals(value2);
				}
				Logs.L_3(S.Action.ADB, S.ADB.SET_GOOGLE_ADV_ID, flag);
			}
		}

		public static int DPI
		{
			get
			{
				int result = 160;
				Dictionary<string, string> boot_Param_Dictionary = Boot_Param_Dictionary;
				if (boot_Param_Dictionary.ContainsKey("DPI"))
				{
					result = Convert.ToInt32(boot_Param_Dictionary["DPI"]);
				}
				return result;
			}
			set
			{
				bool flag = false;
				try
				{
					string text = (string)BsRegistry.Read(BsRegistry.BOOT_PARAMETERS);
					string text2 = string.Empty;
					string text3 = string.Empty;
					string[] array = text.Split(' ');
					foreach (string text4 in array)
					{
						if (text4.StartsWith("DPI=", StringComparison.OrdinalIgnoreCase))
						{
							text2 = text4;
							text3 = "DPI=" + value;
						}
					}
					if (text2 != text3)
					{
						text = text.Replace(text2, text3);
						flag = BsRegistry.Write(BsRegistry.BOOT_PARAMETERS, text);
					}
					else
					{
						flag = true;
					}
				}
				catch (Exception e)
				{
					Logs.E("DPI", e);
				}
				Logs.L_5(S.Action.DPI, value, flag);
			}
		}

		public static int IsPremium
		{
			get
			{
				int result;
				int.TryParse(BsRegistry.Read(BsRegistry.IS_PREMIUM, false).ToString(), out result);
				return result;
			}
			set
			{
				BsRegistry.Write(BsRegistry.IS_PREMIUM, value);
			}
		}

		public static string Token
		{
			get
			{
				return (string)BsRegistry.Read(BsRegistry.TOKEN, false);
			}
			set
			{
				BsRegistry.Write(BsRegistry.TOKEN, value);
			}
		}

		public static List<BsDiskInfo> GetBsDiskInfoList()
		{
			List<BsDiskInfo> list = new List<BsDiskInfo>
			{
				new BsDiskInfo(P.FILE.Root_vdi, RootSize + "Mb", RootVdi),
				new BsDiskInfo(P.FILE.Data_vdi, DataSize + "Mb", DataVdi)
			};
			if (!Global.BlueStacks3N)
			{
				list.Add(new BsDiskInfo(P.FILE.SDCard_vdi, SDCardSize + "Mb", SDCardVdi));
			}
			if (Global.ChildsRoot != null)
			{
				foreach (Child item in Global.ChildsRoot)
				{
					list.Add(new BsDiskInfo(P.FILE.Root_vdi + " child: " + Path.GetFileName(item.FullPath), getSizeSnapshot(item.FullPath) + "Mb", item.FullPath));
				}
			}
			if (Global.ChildsData != null)
			{
				foreach (Child childsDatum in Global.ChildsData)
				{
					list.Add(new BsDiskInfo(P.FILE.Data_vdi + " child: " + Path.GetFileName(childsDatum.FullPath), getSizeSnapshot(childsDatum.FullPath) + "Mb", childsDatum.FullPath));
				}
			}
			if (!Global.BlueStacks3N && Global.ChildsSDCard != null)
			{
				foreach (Child item2 in Global.ChildsSDCard)
				{
					list.Add(new BsDiskInfo(P.FILE.SDCard_vdi + " child: " + Path.GetFileName(item2.FullPath), getSizeSnapshot(item2.FullPath) + "Mb", item2.FullPath));
				}
			}
			return list;
		}

		public static List<BsGUID> GetBsGUIDInfoList()
		{
			List<BsGUID> list = new List<BsGUID>();
			if (!Global.BlueStacksAdbLocked)
			{
				list.Add(new BsGUID(Lng.IMEI, GetIMEI(Guid)));
				list.Add(new BsGUID(Lng.ANDROID_ID, GetAndroidID(Guid)));
				list.Add(new BsGUID(Lng.WIFI_MAC, GetWiFiMAC(Guid)));
			}
			return list;
		}

		public static string Base64Decode(string base64EncodedData)
		{
			byte[] bytes = Convert.FromBase64String(base64EncodedData);
			return Encoding.UTF8.GetString(bytes);
		}

		private static string GetHash(string s)
		{
			return GetHexString(new MD5CryptoServiceProvider().ComputeHash(new ASCIIEncoding().GetBytes(s)));
		}

		private static string GetHexString(byte[] bt)
		{
			string text = string.Empty;
			for (int i = 0; i < bt.Length; i++)
			{
				byte num = bt[i];
				int num2 = num & 0xF;
				int num3 = (num >> 4) & 0xF;
				text = ((num3 <= 9) ? (text + num3.ToString()) : (text + ((char)(num3 - 10 + 65)).ToString()));
				text = ((num2 <= 9) ? (text + num2.ToString()) : (text + ((char)(num2 - 10 + 65)).ToString()));
				switch (i)
				{
				case 3:
				case 5:
				case 7:
				case 9:
					text += "-";
					break;
				}
			}
			return text;
		}

		public static string Base64Encode(string plainText)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
		}

		public static string GetIMEI(string source)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (!string.IsNullOrEmpty(source))
				{
					string text = "";
					byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(source));
					for (int i = 0; i < array.Length; i++)
					{
						int num = 0xFF & array[i];
						if (num <= 15)
						{
							text += "0";
						}
						if (i < 15)
						{
							stringBuilder.Append(Convert.ToByte(num % 10));
						}
						text += num.ToString("X2");
					}
				}
				return stringBuilder.ToString();
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, "IMEI Source:" + source + " Result:" + stringBuilder.ToString(), e);
				return string.Empty;
			}
		}

		public static string GetIMEI1(string source)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (!string.IsNullOrEmpty(source))
				{
					byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(source));
					for (int i = 0; i < array.Length; i++)
					{
						int num = 0xFF & array[i];
						if (i < 15)
						{
							stringBuilder.Append(Convert.ToByte(num % 10));
						}
					}
				}
				return stringBuilder.ToString();
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, "IMEI Source:" + source + " Result:" + stringBuilder.ToString(), e);
				return string.Empty;
			}
		}

		public static string GetAndroidID(string source)
		{
			long num = 0L;
			try
			{
				byte[] array = null;
				if (!string.IsNullOrEmpty(source))
				{
					array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(source));
					for (int i = 0; i < array.Length; i++)
					{
						num |= (long)(0xFF & array[i]) << 8 * (-1 + array.Length - i);
					}
				}
				return new Utils.JavaRnd(num).NextLong().ToString("X");
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, "AndroidID Source:" + source + " Result:" + num, e);
				return string.Empty;
			}
		}

		public static string GetSimSerialNumber(string source)
		{
			string text = "8901260";
			string text2 = null;
			string text3 = null;
			if (!string.IsNullOrEmpty(source))
			{
				byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(source));
				for (int num = -1 + array.Length; num >= 0; num--)
				{
					int num2 = 0xFF & array[num];
					if (text3 == null || text3.Trim().Length != 3)
					{
						text3 += (1 + num2 % 9).ToString();
					}
					else
					{
						if (text2 != null && text2.Trim().Length == 9)
						{
							break;
						}
						text2 += 1 + num2 % 9;
					}
				}
			}
			return text + "-" + text3.ToUpper() + text2.ToUpper();
		}

		public static string GetWiFiMAC(string source)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (!string.IsNullOrEmpty(source))
				{
					byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(source));
					string text = null;
					for (int i = 0; i < array.Length; i++)
					{
						int num = 0xFF & array[i];
						if (num <= 15)
						{
							text += "0";
						}
						text += num.ToString("X");
					}
					int num2 = 4;
					for (int j = 1; j <= 12; j++)
					{
						stringBuilder.Append(text.ToUpper()[num2]);
						num2 += 2;
						if (j % 2 == 0)
						{
							stringBuilder.Append(":");
						}
					}
				}
				return stringBuilder.ToString().Substring(0, -1 + stringBuilder.Length);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, "WiFiMAC Source:" + source + " Result:" + stringBuilder, e);
				return string.Empty;
			}
		}

		private static string getSize(string fileName)
		{
			if (!File.Exists(fileName))
			{
				return "---";
			}
			return Convert.ToInt32(Math.Round(Convert.ToDecimal(new FileInfo(fileName).Length) / 1024m / 1024m)).ToString();
		}

		private static string getSizeSnapshot(string fullPath)
		{
			if (!File.Exists(fullPath))
			{
				return "---";
			}
			return Convert.ToInt32(Math.Round(Convert.ToDecimal(new FileInfo(fullPath).Length) / 1024m / 1024m)).ToString();
		}
	}
}
