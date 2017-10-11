using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace bs
{
	public class Utils
	{
		public class NativeMethods
		{
			[DllImport("USER32.DLL")]
			internal static extern bool SetForegroundWindow(IntPtr hWnd);
		}

		public sealed class JavaRnd
		{
			private long _seed;

			private const long LARGE_PRIME = 25214903917L;

			private const long SMALL_PRIME = 11L;

			public JavaRnd(long seed)
			{
				_seed = (seed ^ 0x5DEECE66DL) & 0xFFFFFFFFFFFFL;
			}

			public long NextLong()
			{
				return ((long)next(32) << 32) + next(32);
			}

			public int NextInt(int n)
			{
				if (n <= 0)
				{
					throw new ArgumentOutOfRangeException("n", n, "n must be positive");
				}
				if ((n & -n) == n)
				{
					return (int)((long)n * (long)next(31) >> 31);
				}
				int num;
				int num2;
				do
				{
					num = next(31);
					num2 = num % n;
				}
				while (num - num2 + (n - 1) < 0);
				return num2;
			}

			private int next(int bits)
			{
				_seed = (_seed * 25214903917L + 11) & 0xFFFFFFFFFFFFL;
				return (int)(_seed >> 48 - bits);
			}
		}

		public static Random Rnd = new Random();

		public static string NativeSystemPath
		{
			get
			{
				if (Environment.Is64BitOperatingSystem)
				{
					return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative");
				}
				return Environment.GetFolderPath(Environment.SpecialFolder.System);
			}
		}

		public static void FirstInitializeForACChanger()
		{
			try
			{
				Directory.CreateDirectory(P.DIR.NoSync);
				Directory.CreateDirectory(P.DIR.Backup);
				Directory.CreateDirectory(P.DIR.ACCHANGER.Device);
				Directory.CreateDirectory(P.DIR.ACCHANGER.Proxy);
				Directory.CreateDirectory(P.DIR.ACCHANGER.Orders);
				Directory.CreateDirectory(P.DIR.Images);
			}
			catch
			{
			}
		}

		public static void FirstTimeInitialize(bool IsExample)
		{
			try
			{
				if (!IsExample && !Directory.Exists(P.DIR.LNG))
				{
					Directory.CreateDirectory(P.DIR.LNG);
				}
				if (LogBase.WRITE_LOGGING)
				{
					Directory.CreateDirectory(P.DIR.LOG);
				}
				else if (Directory.Exists(P.DIR.LOG))
				{
					Directory.Delete(P.DIR.LOG, true);
				}
			}
			catch
			{
			}
		}

		public static string RandomHEX(int size)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < size; i++)
			{
				char value = ((Rnd.Next(0, 3) != 0) ? Convert.ToChar(Rnd.Next(0, 10) + 48) : Convert.ToChar(Rnd.Next(0, 6) + 65));
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		public static List<string> GetFiles(string CurrentPath, string Mask = "*.*")
		{
			List<string> list = new List<string>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					FileInfo[] files = new DirectoryInfo(CurrentPath).GetFiles(Mask);
					foreach (FileInfo fileInfo in files)
					{
						if (fileInfo.Name != P.FILE.XML.DeviceList)
						{
							list.Add(fileInfo.Name);
						}
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, CurrentPath, e).Write();
			}
			return list;
		}

		public static List<FileInfo> GetFilesInfo(string CurrentPath, string Mask = "*.*")
		{
			List<FileInfo> list = new List<FileInfo>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					FileInfo[] files = new DirectoryInfo(CurrentPath).GetFiles(Mask);
					foreach (FileInfo item in files)
					{
						list.Add(item);
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, CurrentPath, e).Write();
			}
			return list;
		}

		public static List<string> GetImages(string CurrentPath, string Mask = "*.png")
		{
			List<string> list = new List<string>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					FileInfo[] files = new DirectoryInfo(CurrentPath).GetFiles(Mask);
					foreach (FileInfo fileInfo in files)
					{
						if (!fileInfo.Name.Contains("screen"))
						{
							list.Add(fileInfo.Name);
						}
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, CurrentPath, e).Write();
			}
			return list;
		}

		public static List<Phone> GetPhoneList(string CurrentPath)
		{
			List<Phone> list = new List<Phone>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					FileInfo[] files = new DirectoryInfo(CurrentPath).GetFiles("*.*", SearchOption.AllDirectories);
					foreach (FileInfo fileInfo in files)
					{
						list.Add(new Phone(fileInfo.Name, fileInfo.FullName));
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, CurrentPath, e).Write();
			}
			return list;
		}

		public static List<ProfilesInfo> GetProfilesInfoList(string CurrentPath)
		{
			List<ProfilesInfo> list = new List<ProfilesInfo>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					FileInfo[] files = new DirectoryInfo(CurrentPath).GetFiles("*.xml", SearchOption.AllDirectories);
					foreach (FileInfo fileInfo in files)
					{
						Profile profile = Serialize.LoadClass<Profile>(fileInfo.FullName);
						ProfilesInfo item = new ProfilesInfo
						{
							CurrentProfile = profile,
							Active = profile.Active,
							Name = profile.Name,
							FullPathToProfile = fileInfo.FullName,
							DataDir = profile.DataDir
						};
						list.Add(item);
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, CurrentPath, e).Write();
			}
			return list;
		}

		public static List<BackupDeviceInfo> GetBackupDeviceInfoList(string CurrentPath)
		{
			List<BackupDeviceInfo> list = new List<BackupDeviceInfo>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					FileInfo[] files = new DirectoryInfo(CurrentPath).GetFiles("*.xml", SearchOption.AllDirectories);
					foreach (FileInfo fileInfo in files)
					{
						BackupDevice backupDevice = Serialize.LoadClass<BackupDevice>(fileInfo.FullName);
						BackupDeviceInfo item = new BackupDeviceInfo
						{
							currentBackupDevice = backupDevice,
							Name = backupDevice.Name,
							FullPathToProfile = fileInfo.FullName
						};
						list.Add(item);
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, CurrentPath, e).Write();
			}
			return list;
		}

		public static List<string> GetTextFromFile(string CurrentPath, string CurrentFile)
		{
			List<string> list = new List<string>();
			try
			{
				if (File.Exists(Path.Combine(CurrentPath, CurrentFile)))
				{
					string[] array = File.ReadAllLines(Path.Combine(CurrentPath, CurrentFile));
					foreach (string text in array)
					{
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, Path.Combine(CurrentPath, CurrentFile), e).Write();
			}
			return list;
		}

		public static List<string> GetTextFromFile(string FullPath)
		{
			List<string> list = new List<string>();
			try
			{
				if (File.Exists(FullPath))
				{
					string[] array = File.ReadAllLines(FullPath);
					foreach (string text in array)
					{
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, FullPath, e).Write();
			}
			return list;
		}

		public static List<string> GetFolders(string CurrentPath, string Mask = "*.*")
		{
			List<string> list = new List<string>();
			try
			{
				if (Directory.Exists(CurrentPath))
				{
					DirectoryInfo[] directories = new DirectoryInfo(CurrentPath).GetDirectories(Mask);
					foreach (DirectoryInfo directoryInfo in directories)
					{
						list.Add(directoryInfo.Name);
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, CurrentPath, e).Write();
			}
			return list;
		}

		public static string GetMd5Hash(string input)
		{
			using (MD5 mD = MD5.Create())
			{
				byte[] bytes = Encoding.UTF8.GetBytes(input);
				byte[] array = mD.ComputeHash(bytes);
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append(array[i].ToString("X2"));
				}
				return stringBuilder.ToString().ToLower();
			}
		}

		public static bool IsProcessRunning(string ProcessName)
		{
			return Process.GetProcessesByName(ProcessName).Length != 0;
		}

		public static int ProsessInfo(string ProcessName)
		{
			Process[] processesByName = Process.GetProcessesByName(ProcessName);
			if (processesByName.Length == 0)
			{
				return 0;
			}
			return (int)(processesByName[0].WorkingSet64 / 1024 / 1024);
		}

		public static void ProcessStart(string Folder, string FileName)
		{
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = Path.Combine(Folder, FileName);
					process.StartInfo.Arguments = string.Empty;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = false;
					process.StartInfo.RedirectStandardError = false;
					process.StartInfo.UseShellExecute = true;
					process.Start();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.START, e).Write();
			}
		}

		public static void ProcessStartFileArgs(string FileName, string Arguments)
		{
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = FileName;
					process.StartInfo.Arguments = Arguments;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = false;
					process.StartInfo.RedirectStandardError = false;
					process.StartInfo.UseShellExecute = true;
					process.Start();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.START, e).Write();
			}
		}

		public static bool ProcessStart(string Folder, string FileName, string Arguments)
		{
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = Path.Combine(Folder, FileName);
					process.StartInfo.Arguments = Arguments;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = false;
					process.StartInfo.RedirectStandardError = false;
					process.StartInfo.UseShellExecute = true;
					process.Start();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.START, e).Write();
				return false;
			}
			return true;
		}

		public static bool ProcessStartCmd(string FileName, string Arguments)
		{
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = FileName;
					process.StartInfo.Arguments = Arguments;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = false;
					process.StartInfo.RedirectStandardError = false;
					process.StartInfo.UseShellExecute = false;
					process.Start();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.START, e).Write();
				return false;
			}
			return true;
		}

		public static string ProcessStartWithRedirectStandardError(string FileName, string Arguments)
		{
			string result = string.Empty;
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = FileName;
					process.StartInfo.Arguments = Arguments;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.RedirectStandardError = true;
					process.StartInfo.UseShellExecute = false;
					process.Start();
					result = process.StandardError.ReadToEnd().Trim();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.START, e).Write();
			}
			return result;
		}

		public static string ProcessStartWithRedirectStandardOutput(string FileName, string Arguments)
		{
			string result = string.Empty;
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = FileName;
					process.StartInfo.Arguments = Arguments;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.RedirectStandardError = true;
					process.StartInfo.UseShellExecute = false;
					process.StartInfo.StandardOutputEncoding = Encoding.GetEncoding(866);
					process.Start();
					result = process.StandardOutput.ReadToEnd().Trim();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.START, FileName, e).Write();
			}
			return result;
		}

		public static void ProcessKill(string ProcessName)
		{
			Process[] processesByName = Process.GetProcessesByName(ProcessName);
			foreach (Process process in processesByName)
			{
				try
				{
					process.Kill();
				}
				catch (Exception e)
				{
					new LogCatch(S.ACTION.KILL, process, e).Write();
				}
			}
		}

		public static void ProcessClose(string ProcessName)
		{
			if (ProcessSwitch(ProcessName))
			{
				SendKeys.Send("%+{F4}");
			}
		}

		public static bool ProcessSwitch(string ProcessName)
		{
			bool result = false;
			try
			{
				Process[] processesByName = Process.GetProcessesByName(ProcessName);
				if (processesByName.Length != 0)
				{
					IntPtr mainWindowHandle = processesByName[0].MainWindowHandle;
					if (mainWindowHandle != IntPtr.Zero)
					{
						NativeMethods.SetForegroundWindow(mainWindowHandle);
						result = true;
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.SWITCH, ProcessName, e).Write();
			}
			return result;
		}

		public static void Shell()
		{
			try
			{
				string text = string.Format("{0} {1} ", Adb.RealPhone ? "-d" : "-e", string.IsNullOrEmpty(Adb.SpecificDevice) ? "" : ("-s " + Adb.SpecificDevice));
				new Cmd(P.DIR.INSTALL_DIR, P.FILE.EXE.HD_ADB, text + "shell").Run();
			}
			catch (Exception e)
			{
				new LogCatch("Shell", e).Write();
			}
		}

		public static byte[] StringToByteArray(string hex)
		{
			return Enumerable.Range(0, hex.Length).Where((int x) => x % 2 == 0).Select((int x) => Convert.ToByte(hex.Substring(x, 2), 16))
				.ToArray();
		}

		public static DataTable ConvertToDataTable<T>(IList<T> data)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
			DataTable dataTable = new DataTable();
			foreach (PropertyDescriptor item in properties)
			{
				dataTable.Columns.Add(item.Name, Nullable.GetUnderlyingType(item.PropertyType) ?? item.PropertyType);
			}
			foreach (T datum in data)
			{
				DataRow dataRow = dataTable.NewRow();
				foreach (PropertyDescriptor item2 in properties)
				{
					dataRow[item2.Name] = item2.GetValue(datum) ?? DBNull.Value;
				}
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}

		public static bool SendText(string Text)
		{
			Text = Text.Replace("&", "\\&");
			bool flag = true;
			string[] array = Text.Split(' ', '\t');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				flag &= string.IsNullOrEmpty(new Adb("shell \"input text " + text + "\"", Adb.Redirect.RedirectStandardOutput).Run());
				if (i < array.Length - 1)
				{
					flag &= SendKey("SPACE");
				}
				if (!flag)
				{
					break;
				}
			}
			new Log(S.ACTION.SEND_TEXT, Text, flag, LogLevel.L_5).Write();
			return flag;
		}

		public static bool SendTap(int X, int Y, bool Invert)
		{
			int num = X;
			int num2 = Y;
			if (Invert)
			{
				num = Y;
				num2 = new Resolution().Read().GuestWidth - X;
			}
			string text = new Adb("shell input tap " + num.ToString() + " " + num2.ToString(), Adb.Redirect.RedirectStandardOutput).Run();
			new Log(S.ACTION.SEND_TEXT, text, string.IsNullOrEmpty(text), LogLevel.L_5).Write();
			return string.IsNullOrEmpty(text);
		}

		public static bool SendKey(string Keycode)
		{
			return string.IsNullOrEmpty(new Adb("shell input keyevent " + Keycode, Adb.Redirect.RedirectStandardOutput).Run());
		}
	}
}
