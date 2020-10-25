using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using FileEx;
using Helpers;
using Helpers.Adb;
using NLog;
using VirtualMachines;
using VmBlueStacksBase.Properties;

namespace VmBlueStacksBase.Internal
{
	public class SuperSu
	{
		private readonly string name;

		private readonly Actions actions;

		private List<string> rmfList;

		private List<string> rmrfList;

		private List<string> chattrList;

		private Dictionary<string, string> fileAssets;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		private string tmpDirWindows;

		private string tmpDirAndroid;

		public string SUMOD { get; private set; } = "06755";

		public string PIE { get; private set; } = "";

		public string ARCH { get; private set; } = "x86";

		public bool SUGOTE { get; private set; }

		public bool SUPOLICY { get; private set; }

		public string BIN { get; private set; } = "/cache/recovery";

		public bool APPPROCESS { get; private set; }

		public bool APPPROCESS64 { get; private set; }

		public int API { get; private set; }

		public string COM { get; private set; } = "/cache/recovery";

		public string SYSTEMLIB { get; private set; } = "/system/lib";

		public string MKSH { get; private set; } = "/system/bin/sh";

		private string CONTEXT_DEFAULT = "u:object_r:system_file:s0";

		private string PACKAGE_NAME = "eu.chainfire.supersu";

		private Dictionary<string, string> FileAssets
		{
			get
			{
				if (fileAssets == null)
				{
					fileAssets = new Dictionary<string, string>
					{
						{
							"supersu." + ARCH + PIE + ".png",
							"su"
						},
						{
							"supolicy." + ARCH + ".png",
							"supolicy"
						},
						{
							"libsupol." + ARCH + ".png",
							"libsupol.so"
						},
						{ "install-recovery.sh", "install-recovery.sh" },
						{ ".installed_su_daemon", ".installed_su_daemon" }
					};
					if (ARCH != "x64")
					{
						fileAssets.Add("chattr." + ARCH + PIE + ".png", "chattr");
					}
				}
				return fileAssets;
			}
		}

		private List<string> ChattrList
		{
			get
			{
				List<string> list = chattrList;
				if (list == null)
				{
					List<string> obj = new List<string>
					{
						"/system/bin/su", "/system/xbin/su", "/system/bin/.ext/.su", "/system/sbin/su", "/vendor/sbin/su", "/vendor/bin/su", "/vendor/xbin/su", "/system/xbin/daemonsu", "/system/xbin/sugote", "/system/xbin/sugote_mksh",
						"/system/xbin/supolicy", "/system/xbin/ku.sud", "/system/xbin/.ku", "/system/xbin/.su", "/system/lib/libsupol.so", "/system/lib64/libsupol.so", "/system/etc/install-recovery.sh", "/system/bin/install-recovery.sh"
					};
					List<string> list2 = obj;
					chattrList = obj;
					list = list2;
				}
				return list;
			}
		}

		private List<string> RmfList
		{
			get
			{
				List<string> list = rmfList;
				if (list == null)
				{
					List<string> obj = new List<string>
					{
						"/system/bin/su", "/system/xbin/su", "/system/sbin/su", "/vendor/sbin/su", "/vendor/bin/su", "/vendor/xbin/su", "/system/xbin/daemonsu", "/system/xbin/sugote", "/system/xbin/sugote-mksh", "/system/xbin/supolicy",
						"/system/xbin/ku.sud", "/system/xbin/.ku", "/system/xbin/.su", "/system/lib/libsupol.so", "/system/lib64/libsupol.so", "/system/bin/.ext/.su", "/system/bin/install-recovery.sh", "/system/etc/install-recovery.sh", "/system/etc/init.d/99SuperSUDaemon", "/system/etc/.installed_su_daemon"
					};
					List<string> list2 = obj;
					rmfList = obj;
					list = list2;
				}
				return list;
			}
		}

		private List<string> RmrfList
		{
			get
			{
				List<string> list = rmrfList;
				if (list == null)
				{
					List<string> obj = new List<string> { "/data/app/com.noshufou.android.su*", "/data/app/com.koushikdutta.superuser*", "/data/app/com.mgyun.shua.su*", "/data/app/com.m0narx.su*", "/data/app/com.kingroot.kinguser*", "/data/app/com.kingroot.master*" };
					List<string> list2 = obj;
					rmrfList = obj;
					list = list2;
				}
				return list;
			}
		}

		public SuperSu(string name, Actions actions)
		{
			this.name = name;
			this.actions = actions;
			actions.RunAsRoot("cat /system/build.prop | grep \"ro.build.version.sdk=\" | sed 's/ro.build.version.sdk=//'", out var answer);
			int.TryParse(answer, out var result);
			actions.RunAsRoot("cat /system/build.prop | grep \"ro.product.cpu.abi=\" | sed 's/ro.product.cpu.abi=//'", out var answer2);
			API = result;
			if (API >= 17)
			{
				SUGOTE = true;
				PIE = ".pie";
			}
			if (API >= 18)
			{
				SUMOD = "0755";
			}
			if (API >= 19)
			{
				SUPOLICY = true;
			}
			if (API >= 21)
			{
				APPPROCESS = true;
			}
			if (API >= 23)
			{
				SUGOTE = false;
			}
			if (answer2 == "x86_64")
			{
				ARCH = "x64";
				APPPROCESS64 = true;
				SYSTEMLIB = "/system/lib64";
				PIE = "";
			}
			string text = Utils.RandomHEX(6);
			tmpDirWindows = Path.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderWindows(SharedFolders.BstSharedFolder), ".tmp.bst." + text);
			tmpDirAndroid = PathExA.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderAndroid(SharedFolders.BstSharedFolder), ".tmp.bst." + text);
		}

		private bool exec(string cmd, out string answer)
		{
			return actions.RunAsRoot(cmd, out answer);
		}

		private bool exec_nosu(string cmd, out string answer)
		{
			return actions.RunAsNoRoot(cmd, out answer);
		}

		private void RemoveOldFiles()
		{
			if (ARCH != "x64")
			{
				FileExA.Chmod("/cache/recovery/chattr", "0755", actions);
				foreach (string chattr in ChattrList)
				{
					FileExA.Chattr(chattr, "-ia", actions);
				}
			}
			foreach (string rmf in RmfList)
			{
				rm(rmf);
			}
			foreach (string rmrf in RmrfList)
			{
				rmdir(rmrf);
			}
		}

		private bool is_exists(string file)
		{
			return FileExA.Exists(file, actions);
		}

		private void mkdir(string name)
		{
			DirectoryExA.CreateDirectory(name, actions);
		}

		private void ln_con(string fileSource, string fileTo)
		{
			FileExA.CreateSymbolicLink(fileSource, fileTo, actions);
			FileExA.Chcon(fileTo, CONTEXT_DEFAULT, actions);
		}

		private void set_perm(int uid, int grp, string perm, string file, string context)
		{
			FileExA.Chown(file, uid, grp, actions);
			FileExA.Chmod(file, perm, actions);
			FileExA.Chcon(file, context, actions);
		}

		private void cp(string fileSource, string fileTo)
		{
			FileExA.Delete(fileTo, actions);
			FileExA.Copy(fileSource, fileTo, actions);
		}

		private void cp_perm(int uid, int grp, string perm, string fileSource, string fileTo, string context)
		{
			cp(fileSource, fileTo);
			set_perm(uid, grp, perm, fileTo, context);
		}

		private void remount()
		{
			FileExA.Remount(actions);
		}

		private void rm(string file)
		{
			FileExA.Delete(file, actions);
		}

		private void rmdir(string dirName)
		{
			DirectoryExA.Delete(dirName, actions);
		}

		private void mv(string fileSource, string fileTo)
		{
			FileExA.Move(fileSource, fileTo, actions);
		}

		private void touch(string file)
		{
			FileExA.Create(file, actions);
		}

		private long get_length(string file)
		{
			return new FileInfoExA(file, actions).Length;
		}

		private int get_uid()
		{
			actions.RunAsRoot("busybox ls -n /data/data/ | grep eu.chainfire.supersu | busybox awk '{print $3}'", out var answer);
			int.TryParse(answer, out var result);
			return result;
		}

		public bool SuperSuUpdateBinary(string pathToSuperSuApk)
		{
			bool result = false;
			try
			{
				log.Info("Root.Update SuperSu.Start:{0}", name);
				if (actions.GetState() != AdbState.device || !actions.RunAsNoRoot("echo chk", out var _, false))
				{
					throw new Exception("adb connect");
				}
				if (API == 0)
				{
					throw new Exception("API");
				}
				log.Info("Root.Update SuperSu.Remount:{0}", name);
				remount();
				log.Info("Root.Update SuperSu.Check:{0}", name);
				string file = "/system/chk." + Utils.RandomHEX(4);
				touch(file);
				if (!is_exists(file))
				{
					throw new Exception("system access");
				}
				rm(file);
				log.Info("Root.Update SuperSu.Check version:{0}", name);
				exec("dumpsys package " + PACKAGE_NAME + " | grep versionName", out var answer2);
				if (answer2 != "versionName=2.79")
				{
					throw new Exception("SuperSu 2.79 is not installed");
				}
				actions.Clean(PACKAGE_NAME);
				log.Info("Root.Update SuperSu.Extract files:{0}", name);
				new Zip().ExtractDictionary(pathToSuperSuApk, tmpDirWindows, FileAssets);
				using (StreamWriter streamWriter = new StreamWriter(new FileStream(Path.Combine(tmpDirWindows, ".installed_su_daemon"), FileMode.Create, FileAccess.Write)))
				{
					streamWriter.WriteLine("1");
				}
				log.Info("Root.Update SuperSu.Create dir:{0}", name);
				if (!is_exists(BIN ?? ""))
				{
					mkdir(BIN ?? "");
				}
				log.Info("Root.Update SuperSu.Copy files:{0}", name);
				foreach (string value in FileAssets.Values)
				{
					cp(PathExA.Combine(tmpDirAndroid, value), PathExA.Combine(BIN, value));
					if (get_length(PathExA.Combine(BIN, value)) == 0L)
					{
						throw new Exception("copy file " + value + " error");
					}
				}
				log.Info("Root.Update SuperSu.Remove old:{0}", name);
				RemoveOldFiles();
				log.Info("Root.Update SuperSu.Copy new files:{0}", name);
				mkdir("/system/bin/.ext");
				set_perm(0, 0, "0777", "/system/bin/.ext", CONTEXT_DEFAULT);
				cp_perm(0, 0, SUMOD, BIN + "/su", "/system/bin/.ext/.su", CONTEXT_DEFAULT);
				cp_perm(0, 0, SUMOD, BIN + "/su", "/system/xbin/su", CONTEXT_DEFAULT);
				cp_perm(0, 0, "0755", BIN + "/su", "/system/xbin/daemonsu", CONTEXT_DEFAULT);
				if (SUGOTE)
				{
					cp_perm(0, 0, "0755", BIN + "/su", "/system/xbin/sugote", "u:object_r:zygote_exec:s0");
					cp_perm(0, 0, "0755", MKSH ?? "", "/system/xbin/sugote-mksh", CONTEXT_DEFAULT);
				}
				if (SUPOLICY)
				{
					cp_perm(0, 0, "0755", BIN + "/supolicy", "/system/xbin/supolicy", CONTEXT_DEFAULT);
					cp_perm(0, 0, "0644", BIN + "/libsupol.so", SYSTEMLIB + "/libsupol.so", CONTEXT_DEFAULT);
				}
				cp_perm(0, 0, "0755", COM + "/install-recovery.sh", "/system/etc/install-recovery.sh", CONTEXT_DEFAULT);
				ln_con("/system/etc/install-recovery.sh", "/system/bin/install-recovery.sh");
				if (APPPROCESS)
				{
					rm("/system/bin/app_process");
					ln_con("/system/xbin/daemonsu", "/system/bin/app_process");
					if (APPPROCESS64)
					{
						if (!is_exists("/system/bin/app_process64_original"))
						{
							mv("/system/bin/app_process64", "/system/bin/app_process64_original");
						}
						else
						{
							rm("/system/bin/app_process64");
						}
						ln_con("/system/xbin/daemonsu", "/system/bin/app_process64");
						if (!is_exists("/system/bin/app_process_init"))
						{
							cp_perm(0, 2000, "0755", "/system/bin/app_process64_original", "/system/bin/app_process_init", CONTEXT_DEFAULT);
						}
					}
					else
					{
						if (!is_exists("/system/bin/app_process32_original"))
						{
							mv("/system/bin/app_process32", "/system/bin/app_process32_original");
						}
						else
						{
							rm("/system/bin/app_process32");
						}
						ln_con("/system/xbin/daemonsu", "/system/bin/app_process32");
						if (!is_exists("/system/bin/app_process_init"))
						{
							cp_perm(0, 2000, "0755", "/system/bin/app_process32_original", "/system/bin/app_process_init", CONTEXT_DEFAULT);
						}
					}
				}
				cp_perm(0, 0, "0644", COM + "/.installed_su_daemon", "/system/etc/.installed_su_daemon", CONTEXT_DEFAULT);
				log.Info("Root.Update SuperSu.Remove temp files:{0}", name);
				foreach (string value2 in FileAssets.Values)
				{
					rm(PathExA.Combine(BIN, value2));
				}
				log.Info("Root.Update SuperSu.Check:{0}", name);
				if (get_length("/system/xbin/su") == 0L)
				{
					throw new Exception("/system/xbin/su length error");
				}
				CreatePreferences();
				result = exec_nosu("/system/xbin/su --install", out var answer3) && string.IsNullOrEmpty(answer3);
				log.Info("Root.Update SuperSu.Sleep 5s:{0}", name);
				Thread.Sleep(5000);
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			finally
			{
				DirectoryExW.TryToDelete(tmpDirWindows, true);
			}
			return result;
		}

		private void CreatePreferences()
		{
			DirectoryExW.CreateDirectory(tmpDirWindows);
			using (StreamWriter streamWriter = new StreamWriter(new FileStream(Path.Combine(tmpDirWindows, "1.xml"), FileMode.Create, FileAccess.Write)))
			{
				streamWriter.Write(Resources.eu_chainfire_supersu_preferences);
			}
			using (StreamWriter streamWriter2 = new StreamWriter(new FileStream(Path.Combine(tmpDirWindows, "2.xml"), FileMode.Create, FileAccess.Write)))
			{
				streamWriter2.Write(Resources.user_info);
			}
			mkdir("/data/data/eu.chainfire.supersu/shared_prefs");
			int uid = get_uid();
			string context = "u:object_r:app_data_file:s0:c512,c768";
			set_perm(uid, uid, "0771", "/data/data/eu.chainfire.supersu/shared_prefs", context);
			cp_perm(uid, uid, "660", PathExA.Combine(tmpDirAndroid, "1.xml"), "/data/data/eu.chainfire.supersu/shared_prefs/eu.chainfire.supersu_preferences.xml", context);
			cp_perm(uid, uid, "660", PathExA.Combine(tmpDirAndroid, "2.xml"), "/data/data/eu.chainfire.supersu/shared_prefs/user_info.xml", context);
		}
	}
}
