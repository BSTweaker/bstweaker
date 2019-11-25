using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using bs;

namespace bs2
{
	public class SuperSu
	{
		public string SUMOD { get; private set; } = "06755";

		public bool SUGOTE { get; private set; }

		public bool SUPOLICY { get; private set; }

		public string PIE { get; private set; } = "";

		public bool APPPROCESS { get; private set; }

		public bool APPPROCESS64 { get; private set; }

		public int API { get; private set; }

		public string ARCH { get; private set; } = "x86";

		public string BIN { get; private set; } = "/cache/recovery";

		public string COM { get; private set; } = "/cache/recovery";

		public string SYSTEMLIB { get; private set; } = "/system/lib";

		public string MKSH { get; private set; } = "/system/bin/sh";

		private List<string> ChattrList
		{
			get
			{
				return new List<string>
				{
					"/system/bin/su", "/system/xbin/su", "/system/bin/.ext/.su", "/system/sbin/su", "/vendor/sbin/su", "/vendor/bin/su", "/vendor/xbin/su", "/system/xbin/daemonsu", "/system/xbin/sugote", "/system/xbin/sugote_mksh",
					"/system/xbin/supolicy", "/system/xbin/ku.sud", "/system/xbin/.ku", "/system/xbin/.su", "/system/lib/libsupol.so", "/system/lib64/libsupol.so", "/system/etc/install-recovery.sh", "/system/bin/install-recovery.sh"
				};
			}
		}

		private List<string> RmfList
		{
			get
			{
				return new List<string>
				{
					"/system/bin/su", "/system/xbin/su", "/system/sbin/su", "/vendor/sbin/su", "/vendor/bin/su", "/vendor/xbin/su", "/system/xbin/daemonsu", "/system/xbin/sugote", "/system/xbin/sugote-mksh", "/system/xbin/supolicy",
					"/system/xbin/ku.sud", "/system/xbin/.ku", "/system/xbin/.su", "/system/lib/libsupol.so", "/system/lib64/libsupol.so", "/system/bin/.ext/.su", "/system/bin/install-recovery.sh", "/system/etc/install-recovery.sh", "/system/etc/init.d/99SuperSUDaemon", "/system/etc/.installed_su_daemon"
				};
			}
		}

		private List<string> RmrfList
		{
			get
			{
				return new List<string> { "/data/app/com.noshufou.android.su*", "/data/app/com.koushikdutta.superuser*", "/data/app/com.mgyun.shua.su*", "/data/app/com.m0narx.su*", "/data/app/com.kingroot.kinguser*", "/data/app/com.kingroot.master*" };
			}
		}

		private Dictionary<string, string> filesAssets
		{
			get
			{
				return new Dictionary<string, string>
				{
					{
						"chattr." + ARCH + PIE + ".png",
						"chattr"
					},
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
			}
		}

		public SuperSu()
		{
			int result;
			int.TryParse(AdbTcp.Instance.SendMessage("cat /system/build.prop | grep \"ro.build.version.sdk=\" | sed 's/ro.build.version.sdk=//'"), out result);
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
		}

		public string exec(string cmd)
		{
			return AdbTcp.Instance.SendMessage(cmd);
		}

		public string exec_nosu(string cmd)
		{
			return AdbTcp.Instance.SendMessageNoRoot(Global.Instance.anr + cmd);
		}

		public void RemoveOldFiles()
		{
			exec("chmod 0755 /cache/recovery/chattr");
			foreach (string chattr in ChattrList)
			{
				exec("/cache/recovery/chattr -ia " + chattr + " 2>/dev/null");
			}
			foreach (string rmf in RmfList)
			{
				exec("rm -f " + rmf + " 2>/dev/null");
			}
			foreach (string rmrf in RmrfList)
			{
				exec("rm -rf " + rmrf + " 2>/dev/null");
			}
		}

		public bool is_exists(string file)
		{
			return exec("stat " + file + " | grep Size | sed 's/Size.*/" + file.Replace("/", "\\/") + " exists/'") == file + " exists";
		}

		public void mkdir(string name)
		{
			exec("mkdir -p " + name);
		}

		public void ln_con(string fileSource, string fileTo)
		{
			string text = exec("ln -s " + fileSource + " " + fileTo);
			if (text.Contains("No such file"))
			{
				throw new Exception("Link error." + text);
			}
			ch_con_ext(fileTo, null);
		}

		public void set_perm(int uid, int grp, string perm, string file, string context)
		{
			string text = exec(string.Format("chown {0}.{1} {2}", uid, grp, file));
			if (text.Contains("No such file"))
			{
				throw new Exception("Permission error." + text);
			}
			text = exec("chmod " + perm + " " + file);
			if (text.Contains("No such file"))
			{
				throw new Exception("Permission error." + text);
			}
			ch_con_ext(file, context);
		}

		public void cp_perm(int uid, int grp, string perm, string fileSource, string fileTo, string context = null)
		{
			exec("rm " + fileTo + " 2>/dev/null");
			string text = exec("cp " + fileSource + " " + fileTo);
			if (text.Contains("No such file"))
			{
				throw new Exception("Copy error." + text);
			}
			set_perm(uid, grp, perm, fileTo, context);
		}

		public void ch_con_ext(string file, string context)
		{
			if (string.IsNullOrEmpty(context))
			{
				context = "u:object_r:system_file:s0";
			}
			exec("chcon " + context + " " + file);
		}

		public void remount()
		{
			if (exec("mount -o remount,rw /system").Contains("read-only"))
			{
				throw new Exception("read-only");
			}
		}

		public bool SuperSuUpdateBinary()
		{
			string text = "";
			bool flag = false;
			try
			{
				Logs.L_5(S.Action.SuUpdateBinary, "Please wait", true);
				FileCommander.Instance.UnlockAdb();
				if (!AdbTcp.Instance.AdbConnected)
				{
					throw new Exception("adb connect");
				}
				if (API == 0)
				{
					throw new Exception("API");
				}
				if (exec("dumpsys package " + Glob.Instance.AppSuperSu.PackageName + " | grep versionName") != "versionName=2.79")
				{
					throw new Exception("SuperSu 2.79 is not installed");
				}
				exec("pm clear " + Glob.Instance.AppSuperSu.PackageName);
				Logs.L_5(S.Action.SuUpdateBinary, "Please wait. Unzip files", true);
				new Zip().ExtractDictionary(Glob.Instance.AppSuperSu.FullPath, Path.Combine(P.DIR.BS.SharedFolder, "tmpsu"), filesAssets);
				using (StreamWriter streamWriter = new StreamWriter(new FileStream(Path.Combine(P.DIR.BS.SharedFolder, "tmpsu", ".installed_su_daemon"), FileMode.Create, FileAccess.Write)))
				{
					streamWriter.WriteLine("1");
				}
				if (!is_exists(BIN ?? ""))
				{
					mkdir(BIN ?? "");
				}
				foreach (string value in filesAssets.Values)
				{
					string text2 = string.Format(P.DIR.ANDROID_DIR.BstSharedFolder + "/tmpsu/" + value);
					text = exec(string.Format("dd bs={0} if={1} of={2}/{3}", Global.Instance.DDBlockSize, text2, BIN, value));
				}
				if (Directory.Exists(Path.Combine(P.DIR.BS.SharedFolder, "tmpsu")))
				{
					Directory.Delete(Path.Combine(P.DIR.BS.SharedFolder, "tmpsu"), true);
				}
				remount();
				Logs.L_5(S.Action.SuUpdateBinary, "Please wait. Remove old files", true);
				RemoveOldFiles();
				Logs.L_5(S.Action.SuUpdateBinary, "Please wait. Copy files", true);
				if (!is_exists("/system/bin/.ext"))
				{
					mkdir("/system/bin/.ext");
				}
				set_perm(0, 0, "0777", "/system/bin/.ext", null);
				cp_perm(0, 0, SUMOD, BIN + "/su", "/system/bin/.ext/.su");
				cp_perm(0, 0, SUMOD, BIN + "/su", "/system/xbin/su");
				cp_perm(0, 0, "0755", BIN + "/su", "/system/xbin/daemonsu");
				if (SUGOTE)
				{
					cp_perm(0, 0, "0755", BIN + "/su", "/system/xbin/sugote", "u:object_r:zygote_exec:s0");
					cp_perm(0, 0, "0755", MKSH ?? "", "/system/xbin/sugote-mksh");
				}
				if (SUPOLICY)
				{
					cp_perm(0, 0, "0755", BIN + "/supolicy", "/system/xbin/supolicy");
					cp_perm(0, 0, "0644", BIN + "/libsupol.so", SYSTEMLIB + "/libsupol.so");
				}
				cp_perm(0, 0, "0755", COM + "/install-recovery.sh", "/system/etc/install-recovery.sh");
				ln_con("/system/etc/install-recovery.sh", "/system/bin/install-recovery.sh");
				if (APPPROCESS)
				{
					exec("rm /system/bin/app_process");
					ln_con("/system/xbin/daemonsu", "/system/bin/app_process");
					if (!APPPROCESS64)
					{
						if (!is_exists("/system/bin/app_process32_original"))
						{
							exec("mv /system/bin/app_process32 /system/bin/app_process32_original");
						}
						else
						{
							exec("rm /system/bin/app_process32");
						}
						ln_con("/system/xbin/daemonsu", "/system/bin/app_process32");
						if (!is_exists("/system/bin/app_process_init"))
						{
							cp_perm(0, 2000, "0755", "/system/bin/app_process32_original", "/system/bin/app_process_init");
						}
					}
				}
				cp_perm(0, 0, "0644", COM + "/.installed_su_daemon", "/system/etc/.installed_su_daemon");
				text = exec_nosu("/system/xbin/su --install");
				Logs.L_5(S.Action.SuUpdateBinary, "Please wait. Install", true);
				flag = string.IsNullOrEmpty(text);
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			if (flag)
			{
				Thread.Sleep(1000);
				if (!Global.Instance.Refactoring)
				{
					Bs.FullStop();
				}
				text = "Success";
			}
			Logs.L_5(S.Action.SuUpdateBinary, text, flag);
			return flag;
		}

		public bool RootOn()
		{
			bool flag = false;
			string text = "";
			try
			{
				FileCommander.Instance.UnlockAdb();
				if (!AdbTcp.Instance.AdbConnected)
				{
					throw new Exception("adb connect");
				}
				if (!File.Exists(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86)))
				{
					throw new Exception(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86) + " is not exist.");
				}
				remount();
				File.Copy(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86), Path.Combine(P.DIR.BS.SharedFolder, P.FILE.SU_X86), true);
				string arg = string.Format("{0}/{1}", P.DIR.ANDROID_DIR.BstSharedFolder, P.FILE.SU_X86);
				text = exec(string.Format("dd bs={0} if={1} of=/system/xbin/su", Global.Instance.DDBlockSize, arg));
				if (File.Exists(Path.Combine(P.DIR.BS.SharedFolder, P.FILE.SU_X86)))
				{
					File.Delete(Path.Combine(P.DIR.BS.SharedFolder, P.FILE.SU_X86));
				}
				set_perm(0, 0, "06755", "/system/xbin/su", null);
				text = exec_nosu("/system/xbin/su -c 'ls -l /system/xbin/su'");
				flag = text.Contains("root");
				if (flag)
				{
					text = "Success";
				}
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			Logs.L_5(S.Action.ROOT, S.Action.PATCH, text, flag);
			return flag;
		}

		public bool RootOff()
		{
			bool flag = false;
			string obj = "";
			try
			{
				FileCommander.Instance.UnlockAdb();
				if (!AdbTcp.Instance.AdbConnected)
				{
					throw new Exception("adb connect");
				}
				remount();
				exec("rm -f /system/xbin/su");
				flag = !is_exists("/system/xbin/su");
				if (flag)
				{
					obj = "Success";
				}
			}
			catch (Exception ex)
			{
				obj = ex.Message;
			}
			Logs.L_5(S.Action.ROOT, S.Action.UNPATCH, obj, flag);
			return flag;
		}
	}
}
