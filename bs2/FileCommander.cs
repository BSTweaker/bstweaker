using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using bs;

namespace bs2
{
	public class FileCommander
	{
		public event EventHandler<ProgressInfoFreeSpaceEventArgs> ZeroAdd_ProgressChanged;

		public ReturnCode ZeroAdd(string partition, CancellationToken token)
		{
			ReturnCode result = ReturnCode.Error;
			if (partition == "/system")
			{
				RemountSystem();
			}
			CreateFolderBS(partition + "/Tmp");
			long totalSpace = GetTotalSpace(false, partition);
			int countOfIteration = (int)(totalSpace / (20 * Global.DDBlockSize));
			Logs.L_3(S.Action.COMPRESS, "Iteration count for " + partition, countOfIteration);
			Task<ReturnCode> task = null;
			string answer;
			try
			{
				task = new Task<ReturnCode>(() =>
				{
					for (int i = 0; i <= countOfIteration; i++)
					{
						string arg = partition + "/Tmp/zero_" + i + "_" + Utils.RandomHEX(4);
						string arguments = string.Format("shell \"{0} dd count=20 bs={1} if=/dev/zero of={2} 2>&1 \"", Global.su0, Global.DDBlockSize, arg);
						answer = new Adb(arguments, Adb.Redirect.RedirectStandardOutput).Run();
						if (answer.Contains("No space"))
						{
							result = ReturnCode.OK;
							break;
						}
						if (token.IsCancellationRequested)
						{
							break;
						}
					}
					return result;
				});
				task.Start();
				while (!task.IsCompleted)
				{
					token.ThrowIfCancellationRequested();
					if (this.ZeroAdd_ProgressChanged != null)
					{
						ProgressInfoFreeSpaceEventArgs e = new ProgressInfoFreeSpaceEventArgs(GetFreeSpace(FileInfoEx_WindowsAndroid_Enums.Android, partition), totalSpace);
						this.ZeroAdd_ProgressChanged(this, e);
					}
					for (int num = 0; num < 100; num++)
					{
						if (task.IsCompleted)
						{
							break;
						}
						Thread.Sleep(1);
					}
				}
			}
			catch (OperationCanceledException)
			{
				if (task != null)
				{
					task.Wait();
					TaskStatus status = task.Status;
				}
				result = ReturnCode.Cancelled;
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.COMPRESS, e2);
			}
			answer = new Adb("shell \"" + Global.su0 + " kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			answer = new Adb("shell \"" + Global.su0 + " kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			return result;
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
			string text = new Adb("shell \"" + Global.su0 + " mkdir \\\"" + FullFolderName + "\\\" \"", Adb.Redirect.RedirectStandardOutput).Run();
			flag = string.IsNullOrEmpty(text) || text.Contains("File exists");
			Logs.L_5(S.Action.CREATE_FOLDER, FullFolderName, text, flag);
			return text;
		}

		internal long GetFileSizeInAndroid(string FileName)
		{
			long result = 0L;
			string text = new Adb("shell \"" + Global.su0 + " stat \\\"" + FileName + "\\\" | grep Size \"", Adb.Redirect.RedirectStandardOutput).Run();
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

		public long GetFreeSpace(FileInfoEx_WindowsAndroid_Enums windAndr, string pathRoot)
		{
			long num = 0L;
			try
			{
				if (FileInfoEx_WindowsAndroid_Enums.Windows.Equals(windAndr))
				{
					num = new DriveInfo(pathRoot).AvailableFreeSpace;
				}
				else
				{
					string[] array = new Adb("shell \"" + Global.su0 + " df \\\"" + pathRoot + "\\\" | awk '{print $4'} \"", Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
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
					string[] array = new Adb("shell \"" + Global.su0 + " df " + path + " | awk '{print $2'} \"", Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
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

		public void RemountSystem()
		{
			new Adb("shell \"" + Global.su0 + " mount -o remount,rw / \"", Adb.Redirect.RedirectStandardOutput).Run();
			new Adb("shell \"" + Global.su0 + " mount -o remount,rw /system \"", Adb.Redirect.RedirectStandardOutput).Run();
		}
	}
}
