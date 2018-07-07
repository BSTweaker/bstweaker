using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using bs;

namespace BS2
{
	public class FcPanel
	{
		private FileCommander _main;

		public FcPanel()
		{
			_main = new FileCommander();
		}

		public List<FileInfoExtend> GetListDirectoryAndFileWin(string Folder)
		{
			List<FileInfoExtend> list = new List<FileInfoExtend>();
			List<FileInfoExtend> foldersWin = GetFoldersWin(Folder);
			List<FileInfoExtend> filesWin = GetFilesWin(Folder);
			list.AddRange(foldersWin);
			list.AddRange(filesWin);
			return list;
		}

		private List<FileInfoExtend> GetFilesWin(string CurrentPath, string Mask = "*.*")
		{
			List<FileInfoExtend> list = new List<FileInfoExtend>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					FileInfo[] files = new DirectoryInfo(CurrentPath).GetFiles(Mask);
					FileInfoExtend parentInfoWin = GetParentInfoWin(CurrentPath);
					FileInfo[] array = files;
					foreach (FileInfo fileInfo in array)
					{
						FileInfoExtend item = new FileInfoExtend
						{
							Name = fileInfo.Name,
							FullName = fileInfo.FullName,
							Parent = parentInfoWin,
							Length = fileInfo.Length,
							SLength = fileInfo.Length.ToString("#,0"),
							LeftRigth = FileInfoExtend.LeftRightEnums.Windows,
							Type = FileInfoExtend.TypeEnums.File
						};
						list.Add(item);
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, CurrentPath, e);
			}
			return list;
		}

		private List<FileInfoExtend> GetFoldersWin(string CurrentPath, string Mask = "*.*")
		{
			List<FileInfoExtend> list = new List<FileInfoExtend>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					DirectoryInfo[] directories = new DirectoryInfo(CurrentPath).GetDirectories(Mask);
					FileInfoExtend parentInfoWin = GetParentInfoWin(CurrentPath);
					DirectoryInfo[] array = directories;
					foreach (DirectoryInfo directoryInfo in array)
					{
						FileInfoExtend item = new FileInfoExtend
						{
							Name = directoryInfo.Name,
							FullName = directoryInfo.FullName,
							Parent = parentInfoWin,
							Length = -1L,
							SLength = "Folder",
							LeftRigth = FileInfoExtend.LeftRightEnums.Windows,
							Type = FileInfoExtend.TypeEnums.Folder
						};
						list.Add(item);
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, CurrentPath, e);
			}
			return list;
		}

		public FileInfoExtend GetParentInfoWin(string CurrentPath)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPath);
			return new FileInfoExtend
			{
				FullName = directoryInfo.FullName
			};
		}

		public List<FileInfoExtend> GetListDirectoryAndFileAndroid(string Folder)
		{
			List<FileInfoExtend> list = new List<FileInfoExtend>();
			string text = new Adb("shell \"/system/xbin/bstk/su 0 ls -la \\\"/" + Folder + "\\\" |  awk '{OFS=\"\"|\"\"\"\"; $1=$1} {print}'\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			FileInfoExtend parentInfoAndroid = GetParentInfoAndroid(Folder);
			string[] array = text.Split('\r', '\n');
			foreach (string text2 in array)
			{
				if (string.IsNullOrEmpty(text2) || !text2.Contains("|"))
				{
					continue;
				}
				string text3 = text2.Split('|')[0];
				if (text3.StartsWith("d"))
				{
					string[] array2 = text2.Split('|');
					if (Global.BlueStacks3N)
					{
						for (int j = 1; j < array2.Length - 1; j++)
						{
							array2[j] = array2[j + 1];
						}
						array2[array2.Length - 1] = "";
						array2[5] = array2[6];
					}
					if (("." == array2[5]) | (".." == array2[5]))
					{
						continue;
					}
					if (Global.BlueStacks3N)
					{
						for (int k = 7; k < array2.Length; k++)
						{
							ref string reference = ref array2[5];
							reference = reference + " " + array2[k];
						}
					}
					else
					{
						for (int l = 6; l < array2.Length; l++)
						{
							ref string reference2 = ref array2[5];
							reference2 = reference2 + " " + array2[l];
						}
					}
					FileInfoExtend item = new FileInfoExtend
					{
						Name = array2[5],
						FullName = ((Folder == "/") ? string.Format("{0}{1}", Folder, array2[5]) : string.Format("{0}/{1}", Folder, array2[5])),
						Parent = parentInfoAndroid,
						Length = -1L,
						SLength = "Folder",
						Attr = array2[0],
						Owner = array2[1],
						Group = array2[2],
						LeftRigth = FileInfoExtend.LeftRightEnums.Android,
						Type = FileInfoExtend.TypeEnums.Folder
					};
					list.Add(item);
				}
				else if (text3.StartsWith("-"))
				{
					string[] array3 = text2.Split('|');
					if (Global.BlueStacks3N)
					{
						for (int m = 1; m < array3.Length - 1; m++)
						{
							array3[m] = array3[m + 1];
						}
						array3[array3.Length - 1] = "";
					}
					for (int n = 7; n < array3.Length; n++)
					{
						ref string reference3 = ref array3[6];
						reference3 = reference3 + " " + array3[n];
					}
					long result = 0L;
					long.TryParse(array3[3], out result);
					FileInfoExtend item2 = new FileInfoExtend
					{
						Name = array3[6],
						FullName = ((Folder == "/") ? string.Format("{0}{1}", Folder, array3[6]) : string.Format("{0}/{1}", Folder, array3[6])),
						Parent = parentInfoAndroid,
						Length = result,
						SLength = result.ToString("#,0"),
						Attr = array3[0],
						Owner = array3[1],
						Group = array3[2],
						LeftRigth = FileInfoExtend.LeftRightEnums.Android,
						Type = FileInfoExtend.TypeEnums.File
					};
					list.Add(item2);
				}
				else if (!(text3.StartsWith("l") | text3.StartsWith("b") | text3.StartsWith("c")))
				{
					Logs.L_00(S.Action.GET, S.ADB.LS, string.Format("not supported mod {0}", text2));
				}
			}
			return list;
		}

		public FileInfoExtend GetParentInfoAndroid(string Folder)
		{
			FileInfoExtend fileInfoExtend = new FileInfoExtend
			{
				Owner = "0",
				Group = "0",
				FullName = ((Folder == "/") ? "/" : string.Format("{0}", Folder))
			};
			string[] array = new Adb(string.Format("shell \"/system/xbin/bstk/su 0 stat \\\"{0}\\\" |  grep Access\"", fileInfoExtend.FullName), Adb.Redirect.RedirectStandardOutput).Run().Split('|');
			if (array.Length != 0)
			{
				string pattern = "Uid:[^0-9]{0,10}([0-9]{1,5}).*Gid";
				string pattern2 = "Gid:[^0-9]{0,10}([0-9]{1,5})";
				Match match = Regex.Match(array[0], pattern);
				Match match2 = Regex.Match(array[0], pattern2);
				if (match.Success)
				{
					fileInfoExtend.Owner = match.Groups[1].Value;
				}
				if (match2.Success)
				{
					fileInfoExtend.Group = match2.Groups[1].Value;
				}
			}
			return fileInfoExtend;
		}

		public List<Owner> GetListOwners()
		{
			List<Owner> list = new List<Owner>();
			list.Add(new Owner(0, "root"));
			list.Add(new Owner(1000, "system"));
			list.Add(new Owner(1001, "radio"));
			list.Add(new Owner(1002, "bluetooth"));
			list.Add(new Owner(1003, "graphics"));
			list.Add(new Owner(1004, "input"));
			list.Add(new Owner(1005, "audio"));
			list.Add(new Owner(1006, "camera"));
			list.Add(new Owner(1007, "log"));
			list.Add(new Owner(1008, "compass"));
			list.Add(new Owner(1009, "mount"));
			list.Add(new Owner(1010, "wifi"));
			list.Add(new Owner(1011, "adb"));
			list.Add(new Owner(1012, "install"));
			list.Add(new Owner(1013, "media"));
			list.Add(new Owner(1014, "dhcp"));
			list.Add(new Owner(1015, "sdcard_rw"));
			list.Add(new Owner(1016, "vpn"));
			list.Add(new Owner(1017, "keystore"));
			list.Add(new Owner(1018, "usb"));
			list.Add(new Owner(1019, "drm"));
			list.Add(new Owner(1020, "mdnsr"));
			list.Add(new Owner(1021, "gps"));
			list.Add(new Owner(1023, "media_rw"));
			list.Add(new Owner(1024, "mtp"));
			list.Add(new Owner(1026, "drmrpc"));
			list.Add(new Owner(1027, "nfc"));
			list.Add(new Owner(1028, "sdcard_r"));
			list.Add(new Owner(1029, "clat"));
			list.Add(new Owner(1030, "loop_radio"));
			list.Add(new Owner(1031, "mediadrm"));
			list.Add(new Owner(1032, "package_info"));
			list.Add(new Owner(1033, "sdcard_pics"));
			list.Add(new Owner(1034, "sdcard_av"));
			list.Add(new Owner(1035, "sdcard_all"));
			list.Add(new Owner(1036, "logd"));
			list.Add(new Owner(1037, "shared_relro"));
			list.Add(new Owner(1038, "dbus"));
			list.Add(new Owner(1039, "tlsdate"));
			list.Add(new Owner(1040, "mediaex"));
			list.Add(new Owner(1041, "audioserver"));
			list.Add(new Owner(1042, "metrics_coll"));
			list.Add(new Owner(1043, "metricsd"));
			list.Add(new Owner(1044, "webserv"));
			list.Add(new Owner(1045, "debuggerd"));
			list.Add(new Owner(1046, "mediacodec"));
			list.Add(new Owner(1047, "cameraserver"));
			list.Add(new Owner(1048, "firewall"));
			list.Add(new Owner(1049, "trunks"));
			list.Add(new Owner(1050, "nvram"));
			list.Add(new Owner(1051, "dns"));
			list.Add(new Owner(1052, "dns_tether"));
			list.Add(new Owner(1053, "webview_zygote"));
			list.Add(new Owner(1054, "vehicle_network"));
			list.Add(new Owner(1055, "media_audio"));
			list.Add(new Owner(1056, "media_video"));
			list.Add(new Owner(1057, "media_image"));
			list.Add(new Owner(2000, "shell"));
			list.Add(new Owner(2001, "cache"));
			list.Add(new Owner(2002, "diag"));
			list.Add(new Owner(3001, "net_bt_admin"));
			list.Add(new Owner(3002, "net_bt"));
			list.Add(new Owner(3003, "inet"));
			list.Add(new Owner(3004, "net_raw"));
			list.Add(new Owner(3005, "net_admin"));
			list.Add(new Owner(3006, "net_bw_stats"));
			list.Add(new Owner(3007, "net_bw_acct"));
			list.Add(new Owner(3008, "net_bt_stack"));
			list.Add(new Owner(3009, "readproc"));
			list.Add(new Owner(3010, "wakelock"));
			list.Add(new Owner(9997, "everybody"));
			list.Add(new Owner(9998, "misc"));
			list.Add(new Owner(9999, "nobody"));
			string[] array = new Adb("shell \" /system/xbin/bstk/su 0 cat /data/system/packages.list | awk '{OFS=\"\"|\"\"\"\"; print $1,$2}' \"", Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
			foreach (string text in array)
			{
				if (text.Contains("|") && text.Split('|').Length >= 2)
				{
					string[] array2 = text.Split('|');
					int result;
					if (int.TryParse(array2[1], out result) && result >= 10000)
					{
						list.Add(new Owner(result, array2[0]));
					}
				}
			}
			list.Sort();
			return list;
		}
	}
}
