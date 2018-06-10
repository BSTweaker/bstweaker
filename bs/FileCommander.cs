using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace bs
{
	public class FileCommander
	{
		public enum HeaderEnums
		{
			SummaryInfo,
			Name,
			Length,
			SLength,
			Attr,
			Owner,
			Group
		}

		public static DataTable GetDataTableDirectoryAndFileWin(string Folder)
		{
			new DataTable();
			List<FileInfoExtend> foldersWin = GetFoldersWin(Folder);
			List<FileInfoExtend> filesWin = GetFilesWin(Folder);
			DataTable dataTable = Utils.ConvertToDataTable(foldersWin);
			dataTable.Merge(Utils.ConvertToDataTable(filesWin));
			return dataTable;
		}

		private static List<FileInfoExtend> GetFilesWin(string CurrentPath, string Mask = "*.*")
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
						FileInfoExtend fileInfoExtend = new FileInfoExtend
						{
							Name = fileInfo.Name,
							FullName = fileInfo.FullName,
							Parent = parentInfoWin,
							Length = fileInfo.Length,
							SLength = fileInfo.Length.ToString("#,0"),
							LeftRigth = FileInfoExtend.LeftRightEnums.Windows,
							Type = FileInfoExtend.TypeEnums.File
						};
						list.Add(new FileInfoExtend
						{
							Name = fileInfoExtend.Name,
							Length = fileInfoExtend.Length,
							SLength = fileInfoExtend.SLength,
							SummaryInfo = fileInfoExtend
						});
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, CurrentPath, e);
			}
			return list;
		}

		private static List<FileInfoExtend> GetFoldersWin(string CurrentPath, string Mask = "*.*")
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
						FileInfoExtend fileInfoExtend = new FileInfoExtend
						{
							Name = directoryInfo.Name,
							FullName = directoryInfo.FullName,
							Parent = parentInfoWin,
							Length = -1L,
							SLength = "Folder",
							LeftRigth = FileInfoExtend.LeftRightEnums.Windows,
							Type = FileInfoExtend.TypeEnums.Folder
						};
						list.Add(new FileInfoExtend
						{
							Name = fileInfoExtend.Name,
							Length = fileInfoExtend.Length,
							SLength = fileInfoExtend.SLength,
							SummaryInfo = fileInfoExtend
						});
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, CurrentPath, e);
			}
			return list;
		}

		public static DataTable GetDataTableDirectoryAndFileAndroid(string Folder)
		{
			new DataTable();
			List<FileInfoExtend> list = new List<FileInfoExtend>();
			string text = new Adb("shell \"/system/xbin/bstk/su 0 ls -la /" + Folder + " |  awk '{OFS=\"\"|\"\"\"\"; $1=$1} {print}'\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			FileInfoExtend parentInfo = GetParentInfo(Folder);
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
						if (array2.Length >= 8)
						{
							array2[5] = array2[7];
						}
					}
					if (!(("." == array2[5]) | (".." == array2[5])))
					{
						FileInfoExtend fileInfoExtend = new FileInfoExtend
						{
							Name = array2[5],
							FullName = ((Folder == "/") ? string.Format("{0}{1}", Folder, array2[5]) : string.Format("{0}/{1}", Folder, array2[5])),
							Parent = parentInfo,
							Length = -1L,
							SLength = "Folder",
							Attr = array2[0],
							Owner = array2[1],
							Group = array2[2],
							LeftRigth = FileInfoExtend.LeftRightEnums.Android,
							Type = FileInfoExtend.TypeEnums.Folder
						};
						list.Add(new FileInfoExtend
						{
							Name = fileInfoExtend.Name,
							Length = -fileInfoExtend.Length,
							SLength = fileInfoExtend.SLength,
							Attr = fileInfoExtend.Attr,
							Owner = fileInfoExtend.Owner,
							Group = fileInfoExtend.Group,
							SummaryInfo = fileInfoExtend
						});
					}
				}
				else if (text3.StartsWith("-"))
				{
					string[] array3 = text2.Split('|');
					if (Global.BlueStacks3N)
					{
						for (int k = 1; k < array3.Length - 1; k++)
						{
							array3[k] = array3[k + 1];
						}
					}
					long result = 0L;
					long.TryParse(array3[3], out result);
					FileInfoExtend fileInfoExtend2 = new FileInfoExtend
					{
						Name = array3[6],
						FullName = ((Folder == "/") ? string.Format("{0}{1}", Folder, array3[6]) : string.Format("{0}/{1}", Folder, array3[6])),
						Parent = parentInfo,
						Length = result,
						SLength = result.ToString("#,0"),
						Attr = array3[0],
						Owner = array3[1],
						Group = array3[2],
						LeftRigth = FileInfoExtend.LeftRightEnums.Android,
						Type = FileInfoExtend.TypeEnums.File
					};
					list.Add(new FileInfoExtend
					{
						Name = fileInfoExtend2.Name,
						Length = -fileInfoExtend2.Length,
						SLength = fileInfoExtend2.SLength,
						Attr = fileInfoExtend2.Attr,
						Owner = fileInfoExtend2.Owner,
						Group = fileInfoExtend2.Group,
						SummaryInfo = fileInfoExtend2
					});
				}
				else if (!(text3.StartsWith("l") | text3.StartsWith("b") | text3.StartsWith("c")))
				{
					Logs.L_00(S.Action.GET, S.ADB.LS, string.Format("not supported mod {0}", text2));
				}
			}
			return Utils.ConvertToDataTable(list);
		}

		public static FileInfoExtend GetParentInfo(string Folder)
		{
			FileInfoExtend fileInfoExtend = new FileInfoExtend
			{
				FullName = ((Folder == "/") ? "/" : string.Format("{0}", Folder))
			};
			string[] array = new Adb("shell \"/system/xbin/bstk/su 0 stat -t " + fileInfoExtend.FullName + " |  awk '{OFS=\"\"|\"\"\"\"; $1=$1} {print}'\"", Adb.Redirect.RedirectStandardOutput).Run().Split('|');
			if (array.Length >= 6)
			{
				fileInfoExtend.Owner = ((Folder == "/") ? "0" : array[4]);
				fileInfoExtend.Group = ((Folder == "/") ? "0" : array[5]);
			}
			else
			{
				fileInfoExtend.Owner = "0";
				fileInfoExtend.Group = "0";
			}
			return fileInfoExtend;
		}

		public static FileInfoExtend GetParentInfoWin(string CurrentPath)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPath);
			return new FileInfoExtend
			{
				FullName = directoryInfo.FullName
			};
		}
	}
}
