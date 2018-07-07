using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using bs;

namespace BS2
{
	public class FileCommander
	{
		public void CreateFolderWin(string fullFolderName)
		{
			try
			{
				Directory.CreateDirectory(fullFolderName);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.CREATE_FOLDER, e);
			}
		}

		public void CreateFolderBS(string FullFolderName)
		{
			string text = new Adb(string.Format("shell \"/system/xbin/bstk/su 0 mkdir \\\"{0}\\\" \"", FullFolderName), Adb.Redirect.RedirectStandardOutput).Run();
			Logs.L_5(S.Action.CREATE_FOLDER, text, string.IsNullOrEmpty(text) || text.Contains("File exists"));
		}

		internal List<string> GetSubFolders(FileInfoExtend SumFileInfoFrom)
		{
			string fullName = SumFileInfoFrom.FullName;
			List<string> list = new List<string> { SumFileInfoFrom.Name };
			string[] array = new Adb(string.Format("shell \"/system/xbin/bstk/su 0 du \\\"{0}\\\" | awk -F'\t' '{{print $2}}' \"", SumFileInfoFrom.FullName), Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && text.Length > SumFileInfoFrom.FullName.Length)
				{
					list.Add(SumFileInfoFrom.Name + text.Substring(SumFileInfoFrom.FullName.Length));
				}
			}
			return list;
		}

		internal long GetFileSizeInAndroid(string FileName)
		{
			long result = 0L;
			string text = new Adb(string.Format("shell \"/system/xbin/bstk/su 0 stat \\\"{0}\\\" | grep Size \"", FileName), Adb.Redirect.RedirectStandardOutput).Run();
			if (!text.Contains("No such file or directory"))
			{
				string pattern = "Size:[^0-9]{0,10}([0-9]{1,20}).*Blocks";
				Match match = Regex.Match(text, pattern);
				if (match.Success)
				{
					long.TryParse(match.Groups[1].Value, out result);
				}
			}
			return result;
		}

		internal void CleanTmp()
		{
			if (!Directory.Exists(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp)))
			{
				return;
			}
			FileInfo[] files = new DirectoryInfo(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp)).GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				try
				{
					File.Delete(fileInfo.FullName);
				}
				catch (Exception e)
				{
					Logs.E(S.Action.DELETE, e);
				}
			}
		}

		internal void CreateTmp()
		{
			try
			{
				Directory.CreateDirectory(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.CREATE_FOLDER, e);
			}
		}

		internal long GetFreeSpace(FileInfoExtend fileInfo)
		{
			long num = 0L;
			try
			{
				if (fileInfo.LeftRigth == FileInfoExtend.LeftRightEnums.Windows)
				{
					num = new DriveInfo(Path.GetPathRoot(fileInfo.FullName)).AvailableFreeSpace;
				}
				else
				{
					string arg = fileInfo.FullName.Substring(0, fileInfo.FullName.Length - fileInfo.Name.Length);
					string[] array = new Adb(string.Format("shell \"/system/xbin/bstk/su 0 df \\\"{0}\\\" | awk '{{print $4'}} \"", arg), Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
					if (Global.BlueStacks3N)
					{
						if (array.Length >= 3)
						{
							num = ConvertKMGToBytes(array[2]);
						}
					}
					else if (array.Length >= 4)
					{
						num = ConvertKMGToBytes(array[3]);
					}
					Logs.L_1("Free space", string.Format("{0}MB", num / 1024 / 1024));
				}
			}
			catch
			{
			}
			return num;
		}

		public long ConvertKMGToBytes(string Value)
		{
			long result = 0L;
			try
			{
				if (Value.Length > 1)
				{
					string text = Value.Substring(Value.Length - 1);
					string text2 = Value;
					if (!Global.BlueStacks3N)
					{
						text2 = Value.Replace(text, "");
					}
					double result2;
					if (!double.TryParse(text2, out result2))
					{
						double.TryParse(text2.Replace(".", ","), out result2);
					}
					switch (text)
					{
					case "K":
						result = (long)(result2 * 1024.0);
						break;
					case "M":
						result = (long)(result2 * 1024.0 * 1024.0);
						break;
					case "G":
						result = (long)(result2 * 1024.0 * 1024.0 * 1024.0);
						break;
					default:
						result = (long)result2 * 1024;
						break;
					}
				}
			}
			catch
			{
			}
			return result;
		}

		public string ConvertByteToOctal(byte[] ModeByte)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < ModeByte.Length - 2; i += 3)
			{
				stringBuilder.Append((double)(int)ModeByte[i] * Math.Pow(2.0, 2.0) + (double)(int)ModeByte[i + 1] * Math.Pow(2.0, 1.0) + (double)(int)ModeByte[i + 2] * Math.Pow(2.0, 0.0));
			}
			return stringBuilder.ToString();
		}

		public byte[] ConvertStringModeToCharArray(string ModeString)
		{
			char[] array = ModeString.ToCharArray();
			byte[] array2 = new byte[12];
			if ((array[3] == 'S') | (array[3] == 's'))
			{
				array2[0] = 1;
			}
			if (array[3] == 's')
			{
				array2[5] = 1;
			}
			if ((array[6] == 'S') | (array[6] == 's'))
			{
				array2[1] = 1;
			}
			if (array[6] == 's')
			{
				array2[8] = 1;
			}
			if ((array[9] == 'T') | (array[9] == 't'))
			{
				array2[2] = 1;
			}
			if (array[9] == 't')
			{
				array2[11] = 1;
			}
			for (int i = 1; i < array.Length; i++)
			{
				if ((array[i] == 'r') | (array[i] == 'w') | (array[i] == 'x'))
				{
					array2[i + 2] = 1;
				}
			}
			return array2;
		}

		public long GetFreeSpace(bool LeftRight, string path)
		{
			long num = 0L;
			try
			{
				if (LeftRight)
				{
					num = new DriveInfo(path).AvailableFreeSpace;
				}
				else
				{
					string[] array = new Adb(string.Format("shell \"/system/xbin/bstk/su 0 df \\\"{0}\\\" | awk '{{print $4'}} \"", path), Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
					if (Global.BlueStacks3N)
					{
						if (array.Length >= 3)
						{
							num = ConvertKMGToBytes(array[2]);
						}
					}
					else if (array.Length >= 4)
					{
						num = ConvertKMGToBytes(array[3]);
					}
					Logs.L_1("Free space", string.Format("{0}MB", num / 1024 / 1024));
				}
			}
			catch
			{
			}
			return num;
		}

		public long GetTotalSpace(bool LeftRight, string path)
		{
			long result = 0L;
			try
			{
				if (LeftRight)
				{
					result = new DriveInfo(path).TotalSize;
				}
				else
				{
					string[] array = new Adb("shell \"/system/xbin/bstk/su 0 df " + path + " | awk '{print $2'} \"", Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
					if (Global.BlueStacks3N)
					{
						if (array.Length >= 3)
						{
							result = ConvertKMGToBytes(array[2]);
						}
					}
					else if (array.Length >= 4)
					{
						result = ConvertKMGToBytes(array[3]);
					}
				}
			}
			catch
			{
			}
			return result;
		}
	}
}
