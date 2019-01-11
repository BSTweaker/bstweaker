using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace bs
{
	public class App : IComparable
	{
		private static long progressBytes = 0;

		public string Name { get; set; }

		public string FileName { get; set; }

		public string FullPath { get; set; }

		public string PackageName { get; set; }

		public string ActivityName { get; set; }

		public string AssociatedFile { get; set; }

		public bool IsInstalled
		{
			get
			{
				bool flag = Adb.AdbConnected() && AllInstalledApps().Contains(PackageName);
				Logs.L_1(S.Action.CHECK, PackageName, flag);
				return flag;
			}
		}

		public bool IsRunning
		{
			get
			{
				bool flag = Adb.AdbConnected() && AllRunningApps.Contains(PackageName.Substring(0, (PackageName.Length < 50) ? PackageName.Length : 50));
				Logs.L_1(S.Action.CHECK, PackageName, flag);
				return flag;
			}
		}

		private static string AllRunningApps
		{
			get
			{
				if (!Adb.AdbConnected())
				{
					return null;
				}
				return new Adb("shell \"" + Global.su0 + " ps | awk '{print $9}'\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
		}

		public string SizeApkInstalledAppsWindows
		{
			get
			{
				try
				{
					return new FileInfo(FullPath).Length.ToString();
				}
				catch
				{
					return "0";
				}
			}
		}

		public static List<App> GetAppListLocal()
		{
			List<App> list = new List<App>
			{
				new App
				{
					Name = "Browser",
					PackageName = "com.android.browser",
					ActivityName = "com.android.browser.BrowserActivity"
				},
				new App
				{
					Name = "com.android.vending",
					PackageName = "com.android.vending",
					ActivityName = "com.google.android.finsky.activities.MainActivity"
				}
			};
			try
			{
				if (Directory.Exists(P.DIR.ACCHANGER.Apps))
				{
					FileInfo[] files = new DirectoryInfo(P.DIR.ACCHANGER.Apps).GetFiles("*.apk", SearchOption.AllDirectories);
					List<App> list2 = Serialize.LoadUniversal<App>(Path.Combine(P.DIR.ACCHANGER.Apps, P.FILE.XML.Apps));
					bool flag = list2.Count == 0;
					FileInfo[] array = files;
					foreach (FileInfo fileInfo in array)
					{
						bool flag2 = false;
						foreach (App item in list2)
						{
							if (item.PackageName != "!!!NOT FOUND!!!" && item.ActivityName != "!!!NOT FOUND!!!" && item.FileName == fileInfo.Name)
							{
								flag2 = true;
								list.Add(item);
								break;
							}
						}
						if (!flag2)
						{
							list.Add(new App
							{
								Name = Path.GetFileNameWithoutExtension(fileInfo.FullName),
								FileName = fileInfo.Name,
								FullPath = fileInfo.FullName,
								PackageName = GetPackageName(fileInfo.FullName),
								ActivityName = GetActivityName(fileInfo.FullName)
							});
							flag = true;
						}
					}
					if (flag)
					{
						Serialize.SaveUniversal(list, Path.Combine(P.DIR.ACCHANGER.Apps, P.FILE.XML.Apps));
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.GET, P.DIR.ACCHANGER.Apps, e);
			}
			return list;
		}

		public static List<App> GetAppListBS(bool IsConnected, string param = "")
		{
			List<App> list = new List<App>();
			if (!IsConnected)
			{
				list = Serialize.LoadUniversal<App>(Path.Combine(P.DIR.ACCHANGER.Apps, P.FILE.XML.Apps));
			}
			else
			{
				try
				{
					List<string> list2 = new List<string> { "de.robv.android.xposed.installer", "com.lab.acchanger", "com.teslacoilsw.launcher" };
					foreach (string item in AllInstalledAppsWithPath(param))
					{
						if (item.Contains("="))
						{
							string text = item.Split('=')[1];
							if (!list2.Contains(text))
							{
								list.Add(new App
								{
									Name = text,
									PackageName = text,
									ActivityName = GetActivityNameUsingPmDumpsys(text),
									AssociatedFile = item.Split('=')[0]
								});
							}
						}
					}
					list.Sort((App a1, App a2) => a1.CompareTo(a2));
					Serialize.SaveUniversal(list, Path.Combine(P.DIR.ACCHANGER.Apps, P.FILE.XML.Apps));
				}
				catch (Exception e)
				{
					Logs.E(S.Action.GET, P.DIR.ACCHANGER.Apps, e);
				}
			}
			return list;
		}

		public bool Open()
		{
			bool flag = Adb.AdbConnected() && !new Adb("shell " + Global.su0 + " am start -n " + PackageName + "/" + ActivityName, Adb.Redirect.RedirectStandardOutput).Run().Contains("Error");
			Logs.L_5(S.Action.OPEN_APP, PackageName, flag);
			return flag;
		}

		public bool Open(string parameter)
		{
			bool flag = Adb.AdbConnected() && !new Adb("shell " + Global.su0 + " am start -n " + PackageName + "/" + ActivityName + " " + parameter, Adb.Redirect.RedirectStandardOutput).Run().Contains("Error");
			Logs.L_3(S.Action.OPEN_APP, PackageName + "/" + ActivityName + " " + parameter, flag);
			return flag;
		}

		public bool Close()
		{
			bool flag = Adb.AdbConnected() && !new Adb("shell " + Global.su0 + " am force-stop " + PackageName, Adb.Redirect.RedirectStandardOutput).Run().Contains("Error");
			Logs.L_2(S.Action.CLOSE_APP, PackageName, flag);
			return flag;
		}

		public bool Clean()
		{
			bool flag = IsInstalled && new Adb("shell " + Global.su0 + " pm clear " + PackageName, Adb.Redirect.RedirectStandardOutput).Run().Contains("Success");
			Logs.L_3(S.Action.CLEAN_APP, PackageName, flag);
			return flag;
		}

		public bool Hide()
		{
			string text = "";
			if (Adb.AdbConnected())
			{
				text = new Adb("shell " + Global.su0 + " pm hide " + PackageName, Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
			return text.Contains("new hidden state: true");
		}

		public bool Unhide()
		{
			string text = "";
			if (Adb.AdbConnected())
			{
				text = new Adb("shell " + Global.su0 + " pm unhide " + PackageName, Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
			return text.Contains("new hidden state: false");
		}

		public bool CleanCache()
		{
			bool flag = IsInstalled && string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " rm -rf /data/data/" + PackageName + "/cache/*", Adb.Redirect.RedirectStandardOutput).Run());
			Logs.L_2(S.Action.CLEAN_CACHE, PackageName, flag);
			return flag;
		}

		public bool Install()
		{
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				if (Global.BlueStacksAdbLocked | Global.BlueStacksAdb35Locked)
				{
					File.Copy(FullPath, Path.Combine(P.DIR.BS.SharedFolder, Name), true);
					string text = string.Format("{0}/{1}", P.DIR.ANDROID_DIR.BstSharedFolder, Name);
					string text2 = new Adb("shell \"" + Global.su0 + " pm install -r " + text + "\"", Adb.Redirect.RedirectStandardOutput).Run();
					if (File.Exists(text))
					{
						File.Delete(text);
					}
					flag = text2.Contains("Success");
					Logs.L_1(S.Action.ROOT, "Install SuperSu", text2, flag);
				}
				else
				{
					string text3 = new Adb("install -r \"" + FullPath, Adb.Redirect.RedirectStandardOutput).Run();
					flag = text3.Contains("Success");
					Logs.L_1(S.Action.ROOT, "Install SuperSu", text3, flag);
				}
			}
			Logs.L_5(S.Action.INSTALL_APP, PackageName, flag);
			return flag;
		}

		public void Uninstall()
		{
			bool flag = IsInstalled;
			if (flag)
			{
				flag = ((!Global.BlueStacksAdbLocked) ? new Adb("uninstall " + PackageName, Adb.Redirect.RedirectStandardOutput).Run().Contains("Success") : new Adb("shell \"" + Global.su0 + " pm uninstall " + PackageName + "\"", Adb.Redirect.RedirectStandardOutput).Run().Contains("Success"));
			}
			Logs.L_3(S.Action.UNINSTALL_APP, PackageName, flag);
		}

		private static string GetPackageName(string FullPath)
		{
			string findStr = "package: name=";
			return GetStringUsingAapt(FullPath, findStr);
		}

		private static string GetActivityName(string FullPath)
		{
			string findStr = "launchable-activity: name=";
			return GetStringUsingAapt(FullPath, findStr);
		}

		private static string GetStringUsingAapt(string FullPath, string FindStr)
		{
			string text = "";
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			text = Cmd.ProcessStartWithRedirectStandardOutput(Path.Combine(P.DIR.ACCHANGER.Utils, P.FILE.EXE.Aapt), "dump badging \"" + FullPath + "\"");
			num = text.IndexOf(FindStr);
			if (num == -1)
			{
				return "!!!NOT FOUND!!!";
			}
			num += FindStr.Length + 1;
			num2 = text.IndexOf("'", num);
			if (num2 == -1)
			{
				return "!!!NOT FOUND!!!";
			}
			num3 = num2 - num;
			if (num3 == 0)
			{
				return "!!!NOT FOUND!!!";
			}
			return text.Substring(num, num3);
		}

		public static string GetActivityNameUsingPmDump(string packageName)
		{
			string result = "!!!NOT FOUND!!!";
			string input = new Adb("shell \"" + Global.su0 + " pm dump " + packageName + " | grep -B 4 LAUNCHER \"", Adb.Redirect.RedirectStandardOutput).Run();
			Match match = new Regex("android.intent.action.MAIN[\\s|\\S]*" + packageName.Trim() + "\\/([\\s|\\S]*)\\sfilter[\\s|\\S]*android.intent.category.LAUNCHER").Match(input);
			if (match.Success)
			{
				result = match.Groups[1].Value;
			}
			return result;
		}

		public static string GetActivityNameUsingPmDumpsys(string packageName)
		{
			string result = "!!!NOT FOUND!!!";
			string input = new Adb("shell \"" + Global.su0 + " dumpsys package " + packageName + " | grep -A 1 MAIN\"", Adb.Redirect.RedirectStandardOutput).Run();
			Match match = new Regex("android.intent.action.MAIN[\\s|\\S]*" + packageName.Trim() + "\\/(.*)\\sfilter").Match(input);
			if (match.Success)
			{
				result = match.Groups[1].Value.Trim();
			}
			return result;
		}

		public string GetUidGuid()
		{
			string text = new Adb("shell \"" + Global.su0 + " cat /data/system/packages.list | grep " + PackageName + " | awk '{print $2}'\"", Adb.Redirect.RedirectStandardOutput).Run();
			if (!Regex.Match(text, "\\d{5}").Success)
			{
				return string.Empty;
			}
			return text;
		}

		public static List<string> AllInstalledApps(string Param = "")
		{
			List<string> list = new List<string>();
			if (!Adb.AdbConnected())
			{
				return list;
			}
			string[] array = new Adb("shell \"" + Global.su0 + " pm list packages " + Param + " | awk -F: '{print $2}'\"", Adb.Redirect.RedirectStandardOutput).RunWOLog().Split('\r', '\n');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					list.Add(text.Trim());
				}
			}
			return list;
		}

		public static List<string> AllInstalledAppsWithPath(string Param = "")
		{
			List<string> list = new List<string>();
			if (!Adb.AdbConnected())
			{
				return list;
			}
			string[] array = new Adb("shell \"" + Global.su0 + " pm list packages -f " + Param + " | awk -F: '{print $2}'\"", Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					list.Add(text.Trim());
				}
			}
			return list;
		}

		public static string SizeApkInstalledApps(string androidPathToApk)
		{
			string result = string.Empty;
			if (Adb.AdbConnected() && !string.IsNullOrEmpty(androidPathToApk))
			{
				result = new Adb("shell \"" + Global.su0 + " ls -l " + androidPathToApk + " | awk '{print $4}'\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
			return result;
		}

		public static string PathInstalledApps(string PackageName)
		{
			string result = string.Empty;
			if (Adb.AdbConnected())
			{
				result = new Adb("shell \"" + Global.su0 + " pm path " + PackageName + " | awk -F: '{print $2}'\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
			return result;
		}

		public bool BackupApp(string OrderFolderBackupName, string FolderName, string Random_Name)
		{
			bool flag = false;
			Logs.L_3("Need tar.gz archive", flag);
			Directory.CreateDirectory(Path.Combine(OrderFolderBackupName, FolderName));
			bool flag2 = Adb.AdbConnected() && IsInstalled;
			if (flag2)
			{
				flag2 = (flag ? BackupAppAb(OrderFolderBackupName, FolderName, Random_Name) : BackupAppTarGz(OrderFolderBackupName, FolderName, Random_Name));
			}
			Logs.L_3("Backup", PackageName, flag2);
			return flag2;
		}

		private bool BackupAppAb(string OrderFolderBackupName, string FolderName, string Random_Name)
		{
			string path = Random_Name + ".ab";
			try
			{
				if (File.Exists(Path.Combine(OrderFolderBackupName, FolderName, path)))
				{
					File.Delete(Path.Combine(OrderFolderBackupName, FolderName, path));
				}
			}
			catch (Exception e)
			{
				Logs.E("BackupAppAb", e);
			}
			new Adb("logcat -c", Adb.Redirect.RedirectStandardOutput).Run();
			Task task = new Task(LogReaderForBackupAppAb);
			task.Start();
			new Adb("backup " + PackageName + " -noapk -f " + Path.Combine(OrderFolderBackupName, FolderName, path), Adb.Redirect.RedirectStandardOutput).RunWORead();
			task.Wait();
			return File.Exists(Path.Combine(OrderFolderBackupName, FolderName, path));
		}

		private void LogReaderForBackupAppAb()
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = Path.Combine(P.DIR.BS.InstallDir, P.FILE.EXE.Hd_Adb),
				Arguments = "logcat d | grep BackupManager",
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			};
			try
			{
				Process process = Process.Start(startInfo);
				string empty = string.Empty;
				do
				{
					empty = process.StandardOutput.ReadLine();
					if (!string.IsNullOrEmpty(empty))
					{
						if (empty.Contains("Waiting for full backup completion"))
						{
							Thread.Sleep(5000);
							Resolution resolution = new Resolution();
							Actions.SendTap(resolution.GuestWidth / 3 * 2, resolution.GuestHeight - 70);
							Actions.SendTap(resolution.GuestWidth / 3 * 2, resolution.GuestHeight - 35);
						}
						if (empty.Contains("User rejected full backup/restore operation"))
						{
							Actions.SendKey("BACK");
							break;
						}
					}
				}
				while (!empty.Contains("Full backup processing complete"));
				Thread.Sleep(5000);
			}
			catch
			{
			}
		}

		private bool BackupAppTarGz(string OrderFolderBackupName, string FolderName, string Random_Name)
		{
			string text = Random_Name + ".tar.gz";
			try
			{
				foreach (string file in Utils.GetFiles(P.DIR.BS.SharedFolder, "*.tar.gz"))
				{
					File.Delete(Path.Combine(P.DIR.BS.SharedFolder, file));
				}
			}
			catch (Exception e)
			{
				Logs.E("BackupAppTarGz", e);
			}
			if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "su_c")))
			{
				new Adb("shell \"/system/xbin/bstk/su -c 'tar -zcvf /sdcard/windows/BstSharedFolder/" + text + " data/data/" + PackageName + " --exclude=*.dex'\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
			else
			{
				new Adb("shell \"" + Global.su0 + " busybox tar -zcvf /sdcard/windows/BstSharedFolder/" + text + " data/data/" + PackageName + " --exclude=*.dex\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
			if (File.Exists(Path.Combine(OrderFolderBackupName, FolderName, text)))
			{
				File.Delete(Path.Combine(OrderFolderBackupName, FolderName, text));
			}
			string text2 = new Adb("pull " + Global.anr + "/sdcard/windows/BstSharedFolder/" + text + " \"" + Path.Combine(OrderFolderBackupName, FolderName, text) + "\"", Adb.Redirect.RedirectStandardError).RunWOLog();
			Logs.L_3("Stage", "pull ended. answer: " + text2);
			return File.Exists(Path.Combine(OrderFolderBackupName, FolderName, text));
		}

		public static bool RestoreApp(string OrderFolderBackupName, string FolderName, string BackupName)
		{
			bool flag;
			if (File.Exists(Path.Combine(OrderFolderBackupName, FolderName, BackupName + ".ab")))
			{
				flag = true;
				Logs.L_3("Found ab", true);
			}
			else
			{
				if (!File.Exists(Path.Combine(OrderFolderBackupName, FolderName, BackupName + ".tar.gz")))
				{
					Logs.L_3(BackupName + ".ab/.tar.gz Not Found", false);
					return false;
				}
				flag = false;
				Logs.L_3("Found tar.gz", true);
			}
			try
			{
				foreach (string file in Utils.GetFiles(P.DIR.BS.SharedFolder, "*.gz"))
				{
					File.Delete(Path.Combine(P.DIR.BS.SharedFolder, file));
				}
			}
			catch (Exception e)
			{
				Logs.E("DeleteGz", e);
			}
			bool flag2 = Adb.AdbConnected();
			if (flag2)
			{
				flag2 = (flag ? RestoreAppAb(OrderFolderBackupName, FolderName, BackupName) : RestoreAppTarGz(OrderFolderBackupName, FolderName, BackupName));
			}
			Logs.L_3("Restore", BackupName, flag2);
			return flag2;
		}

		private static bool RestoreAppAb(string OrderFolderBackupName, string FolderName, string BackupName)
		{
			new Adb("logcat -c", Adb.Redirect.RedirectStandardOutput).Run();
			Task task = new Task(LogReaderForRestoreAppAb);
			task.Start();
			new Adb("restore " + Path.Combine(OrderFolderBackupName, FolderName, BackupName + ".ab"), Adb.Redirect.RedirectStandardOutput).RunWORead();
			task.Wait();
			return true;
		}

		private static void LogReaderForRestoreAppAb()
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = Path.Combine(P.DIR.BS.InstallDir, P.FILE.EXE.Hd_Adb),
				Arguments = "logcat d | grep BackupManager",
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			};
			try
			{
				Process process = Process.Start(startInfo);
				string empty = string.Empty;
				do
				{
					empty = process.StandardOutput.ReadLine();
					if (!string.IsNullOrEmpty(empty))
					{
						if (empty.Contains("Waiting for full restore completion"))
						{
							Thread.Sleep(5000);
							Resolution resolution = new Resolution();
							Actions.SendTap(resolution.GuestWidth / 3 * 2, resolution.GuestHeight - 70);
							Actions.SendTap(resolution.GuestWidth / 3 * 2, resolution.GuestHeight - 35);
						}
						if (empty.Contains("User rejected full backup/restore operation"))
						{
							Actions.SendKey("BACK");
							break;
						}
					}
				}
				while (!empty.Contains("Full restore processing complete"));
				Thread.Sleep(5000);
			}
			catch (Exception e)
			{
				Logs.E("LogReaderRestore", e);
			}
		}

		private static bool RestoreAppTarGz(string OrderFolderBackupName, string FolderName, string BackupName)
		{
			if (!Global.WorkerFC.IsBusy)
			{
				Global.WorkerFC = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.WorkerFC.DoWork += WorkerForProgressCopy_DoWork;
				Global.WorkerFC.ProgressChanged += WorkerForForProgressCopy_ProgressChanged;
			}
			bool flag = false;
			string text = BackupName + ".tar.gz";
			try
			{
				App app = new App();
				app.PackageName = BackupName.Split('-')[0];
				App app2 = app;
				if (File.Exists(Path.Combine(P.DIR.BS.SharedFolder, text)))
				{
					File.Delete(Path.Combine(P.DIR.BS.SharedFolder, text));
				}
				if (File.Exists(Path.Combine(OrderFolderBackupName, FolderName, text)))
				{
					Logs.L_3("Stage 1. Path", Path.Combine(OrderFolderBackupName, FolderName, text));
					Global.WorkerFC.RunWorkerAsync("/sdcard/windows/BstSharedFolder/" + text);
					flag = new Adb("push \"" + Path.Combine(OrderFolderBackupName, FolderName, text) + "\" " + Global.anr + "/sdcard/windows/BstSharedFolder/" + text, Adb.Redirect.RedirectStandardError).Run().Contains("bytes");
					Logs.L_3("Stage 2. push", Path.Combine(OrderFolderBackupName, FolderName, text));
					if (Global.WorkerFC.IsBusy)
					{
						Global.WorkerFC.CancelAsync();
					}
					if (flag)
					{
						flag = false;
						if (!new Adb("shell \"" + Global.su0 + " busybox tar -zxvf /sdcard/windows/BstSharedFolder/" + text + " data/data/" + app2.PackageName + "\"", Adb.Redirect.RedirectStandardOutput).Run().Contains("invalid tar magic"))
						{
							string uidGuid = app2.GetUidGuid();
							if (!string.IsNullOrEmpty(uidGuid))
							{
								flag = string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " busybox chown -h -R " + uidGuid + "." + uidGuid + " /data/data/" + app2.PackageName + "\"", Adb.Redirect.RedirectStandardOutput).Run());
							}
						}
					}
					File.Delete(Path.Combine(P.DIR.BS.SharedFolder, text));
				}
			}
			catch (Exception e)
			{
				Logs.E("RestoreApp", e);
			}
			if (Global.WorkerFC.IsBusy)
			{
				Global.WorkerFC.CancelAsync();
			}
			return flag;
		}

		private static void WorkerForProgressCopy_DoWork(object sender, DoWorkEventArgs e)
		{
			string fileName = (string)e.Argument;
			while (Global.WorkerCycle.IsBusy && !Global.WorkerFC.CancellationPending)
			{
				progressBytes = ProgressCopyWindowsToAndroid(fileName);
				Global.WorkerFC.ReportProgress(0);
				Thread.Sleep(500);
			}
		}

		private static void WorkerForForProgressCopy_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			Logs.L_3("Progress", progressBytes / 1024 / 1024 + "Mb", true);
		}

		private static long ProgressCopyWindowsToAndroid(string FileName)
		{
			long result = 0L;
			try
			{
				string text = new Adb("shell \"" + Global.su0 + " stat -t " + FileName + " | awk '{print $2}' \"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
				if (!text.Contains("No such file or directory"))
				{
					result = Convert.ToInt64(text);
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.READ, e);
			}
			return result;
		}

		public static bool OpenBrowserWithParams(string Link, string BrowserName = null, string BrowserVersion = null)
		{
			Link = Link.Replace("&", "\\&");
			string text = "android.intent.action.VIEW";
			BrowserName = (string.IsNullOrEmpty(BrowserName) ? null : (" --es browserName " + BrowserName));
			BrowserVersion = (string.IsNullOrEmpty(BrowserVersion) ? null : (" --es browserVersion " + BrowserVersion));
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				new Adb("shell \"" + Global.su0 + " am start -a " + text + " -d \"" + (Link + " " + BrowserName + " " + BrowserVersion).Trim() + "\"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			Logs.L_3("Open link: " + Link, flag);
			return flag;
		}

		public static bool GetScripts()
		{
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				string text = new Adb("shell \"" + Global.su0 + " ls /sdcard/windows/BstSharedFolder/ | grep script'[0-9]'\"", Adb.Redirect.RedirectStandardOutput).Run();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split('\r', '\n');
					foreach (string text2 in array)
					{
						if (!string.IsNullOrEmpty(text2))
						{
							string text3 = "/sdcard/windows/BstSharedFolder/" + text2;
							string text4 = "\"" + Path.Combine(P.DIR.ACCHANGER.Scripts, text2) + "\"";
							flag &= new Adb("pull -p " + Global.anr + text3 + " " + text4, Adb.Redirect.RedirectStandardError).Run().Contains("100%");
						}
					}
				}
			}
			Logs.L_3(S.Action.GetScripts, flag);
			return flag;
		}

		public static bool LoadScript(string ScriptName)
		{
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				flag = new Adb("push \"" + Path.Combine(P.DIR.ACCHANGER.Scripts, ScriptName) + "\" " + Global.anr + "/sdcard/windows/BstSharedFolder/script", Adb.Redirect.RedirectStandardError).Run().Contains("bytes");
				if (flag)
				{
					flag = new App
					{
						PackageName = "xwp.ham.fsw",
						ActivityName = "net.dinglisch.android.tasker.Kid"
					}.Open();
				}
			}
			Logs.L_3(S.Action.LoadScript, ScriptName, flag);
			return flag;
		}

		public int CompareTo(object obj)
		{
			App app = obj as App;
			if (app == null)
			{
				return 0;
			}
			return PackageName.CompareTo(app.PackageName);
		}

		public override bool Equals(object obj)
		{
			if (obj == null || !(obj is App))
			{
				return false;
			}
			return PackageName == ((App)obj).PackageName;
		}

		public override int GetHashCode()
		{
			return PackageName.GetHashCode();
		}
	}
}
