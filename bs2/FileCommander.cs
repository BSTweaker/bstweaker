using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using bs;

namespace bs2
{
	public class FileCommander
	{
		private static readonly Lazy<FileCommander> _lazy = new Lazy<FileCommander>(() => new FileCommander());

		public static FileCommander Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private FileCommander()
		{
		}

		public void Shell()
		{
			try
			{
				UnlockAdb();
				string text = "-e -s " + AdbTcp.Instance.Device;
				new Cmd(RegistryManager.Instance.InstallDir, P.FILE.EXE.Hd_Adb, text + " shell").Run();
			}
			catch (Exception e)
			{
				Logs.E("Shell", e);
			}
		}

		public void UnlockAdb()
		{
			if (Global.Instance.BlueStacksAdbLocked)
			{
				AdbTcp.Instance.SendMessage("sed -i 's/getprop,bugreport/getprop,shell,bugreport/' /data/downloads/.adbcmd", false);
				AdbTcp.Instance.SendMessage("mkdir -p /data/downloads/.tmp", false);
				AdbTcp.Instance.SendMessage("touch /data/downloads/.tmp/.adbconnect", false);
				AdbTcp.Instance.SendMessage("chown 1000.1000 /data/downloads/.tmp/.adbconnect", false);
			}
			if (Global.Instance.BlueStacksAdb35Locked)
			{
				AdbTcp.Instance.SendMessageNoRoot("wget; " + Global.Instance.su0 + " sed -i 's/wget,sync/wget,shell/' /data/downloads/.adbcmd");
			}
			bool flag = false;
			for (int i = 0; i < 10; i++)
			{
				flag = AdbTcp.Instance.AdbConnected;
				Logs.L_0("Connect check", flag);
				if (!flag)
				{
					Thread.Sleep(1000);
					continue;
				}
				break;
			}
		}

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

		public string CreateFolderBS(string FullFolderName)
		{
			bool flag = false;
			string text = AdbTcp.Instance.SendMessage("mkdir -p \"" + FullFolderName + "\" 2>/dev/null", false);
			flag = string.IsNullOrEmpty(text) || text.Contains("File exists");
			Logs.L_5(S.Action.CREATE_FOLDER, FullFolderName, text, flag);
			return text;
		}

		internal long GetFileSizeInWindows(string fullFileName)
		{
			long result = -1L;
			try
			{
				if (File.Exists(fullFileName))
				{
					result = new FileInfo(fullFileName).Length;
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FileSize, e);
			}
			return result;
		}

		internal long GetFileSizeInAndroid(string FileName)
		{
			long result = -1L;
			string text = AdbTcp.Instance.SendMessage("stat \"" + FileName + "\" | grep Size", false);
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

		public void CreateTmp()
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

		public long ConvertKMGToBytes(string Value)
		{
			long result = 0L;
			try
			{
				if (Value.Length > 1)
				{
					string text = Value.Substring(Value.Length - 1);
					string text2 = Value;
					if (!Global.Instance.BlueStacks3N)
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

		public long GetFreeSpace(FileInfoEx_WindowsAndroid_Enums windAndr, string path)
		{
			long num = 0L;
			try
			{
				if (FileInfoEx_WindowsAndroid_Enums.Windows.Equals(windAndr))
				{
					num = new DriveInfo(path).AvailableFreeSpace;
				}
				else
				{
					string text = (Global.Instance.BlueStacks3N ? " | awk '{print $4'}" : (" | sed 's/" + path.Replace("/", "\\/") + "//' | awk '{print $3'}"));
					string value = AdbTcp.Instance.SendMessage("df \"" + path + "\" | tail -n +2 " + text);
					num = ConvertKMGToBytes(value);
					Logs.L_0("Free space", string.Format("{0}MB", num / 1024 / 1024), true);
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
					string text = (Global.Instance.BlueStacks3N ? " | awk '{print $2'}" : (" | sed 's/" + path.Replace("/", "\\/") + "//' | awk '{print $1'}"));
					string value = AdbTcp.Instance.SendMessage("df \"" + path + "\" | tail -n +2 " + text);
					result = ConvertKMGToBytes(value);
				}
			}
			catch
			{
			}
			return result;
		}

		public void RemountSystem()
		{
			AdbTcp.Instance.SendMessage("mount -o remount,rw /");
			AdbTcp.Instance.SendMessage("mount -o remount,rw /system");
		}
	}
}
