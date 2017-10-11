using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace bs
{
	public class Helpers
	{
		public static void UnlockRoot()
		{
			bool flag = false;
			Bs.ForceKillAll();
			Global.QueueLog.Clear();
			List<Instance> list = Instance.GetList();
			foreach (Instance item in list)
			{
				new VirtualBox("unregistervm " + item.Name, VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
			}
			new VirtualBox(" modifyhd \"" + Path.Combine(P.DIR.ANDROID, P.FILE.ROOT_VDI) + "\" --type Normal", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
			flag = MakeRootNormal();
			foreach (Instance item2 in list)
			{
				new VirtualBox("registervm \"" + Path.Combine(Info.DataDir, item2.Name, item2.Name + ".bstk") + "\"", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
			}
			new Log("Unlock", flag, LogLevel.L_4).Write();
		}

		private static bool MakeRootNormal()
		{
			bool result = false;
			string path = Path.Combine(P.DIR.ANDROID, P.FILE.XML.Android_bstk);
			string empty = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					empty = File.ReadAllText(path);
					empty = empty.Replace("location=\"Root.vdi\" format=\"VDI\" type=\"Readonly\"", "location=\"Root.vdi\" format=\"VDI\" type=\"Normal\"");
					File.WriteAllText(Path.Combine(P.DIR.ANDROID, P.FILE.XML.Android_bstk_orig), empty);
					File.WriteAllText(Path.Combine(P.DIR.ANDROID, P.FILE.XML.Android_bstk), empty);
					result = true;
				}
				catch (Exception e)
				{
					new LogCatch(S.ACTION.CREATE_ANDROID_BSTK, e).Write();
				}
			}
			return result;
		}

		public static bool PreinstalledShortcuts(bool Patch)
		{
			bool flag = Adb.AdbConnected();
			if (Patch)
			{
				new Adb("shell \"/system/xbin/bstk/su 0 rm -f /data/data/com.bluestacks.gamepophome/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run();
				flag &= string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 touch /data/data/com.bluestacks.gamepophome/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
				flag &= string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 chmod 440 /data/data/com.bluestacks.gamepophome/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
				flag &= string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 sqlite3 /data/data/com.bluestacks.gamepophome/databases/launcher.db 'DELETE from favorites;'\"", Adb.Redirect.RedirectStandardOutput).Run());
				new Adb("shell \"/system/xbin/bstk/su 0 rm -rf /data/data/com.bluestacks.gamepophome/shared_prefs/com.uncube.launcher3.pref.shortcut.xml \"", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell \"/system/xbin/bstk/su 0 killall -KILL com.bluestacks.gamepophome \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			else
			{
				new Adb("shell \"/system/xbin/bstk/su 0 pm clear com.bluestacks.gamepophome \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			new Log(S.ACTION.PREINSTALLED_SHORTCUTS, Patch ? S.ACTION.PATCH : S.ACTION.UNPATCH, flag, LogLevel.L_5).Write();
			return flag;
		}

		public static bool FrontendBanner(bool Patch)
		{
			bool flag = Adb.AdbConnected();
			if (Patch)
			{
				new Adb("shell \"/system/xbin/bstk/su 0 rm -f /data/data/com.bluestacks.home/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run();
				flag &= string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 touch /data/data/com.bluestacks.home/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
				flag &= string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 chmod 440 /data/data/com.bluestacks.home/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
			}
			else
			{
				new Adb("shell \"/system/xbin/bstk/su 0 pm clear com.bluestacks.home \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			new Log(S.ACTION.FRONTEND_BANNER, Patch ? S.ACTION.PATCH : S.ACTION.UNPATCH, flag, LogLevel.L_5).Write();
			return flag;
		}

		public static bool DisablePurchase(bool Patch)
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell am force-stop " + S.APP.S2P, Adb.Redirect.RedirectStandardOutput).Run());
			new Adb("shell am force-stop " + S.APP.UncubeAccount, Adb.Redirect.RedirectStandardOutput).Run();
			if (Patch)
			{
				bool num = new Adb("shell /system/xbin/bstk/su -c pm block " + S.APP.UncubeAccount, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: true");
				bool flag2 = new Adb("shell /system/xbin/bstk/su -c pm block " + S.APP.S2P, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: true");
				flag = num || flag2;
			}
			else
			{
				bool num2 = new Adb("shell /system/xbin/bstk/su -c pm unblock " + S.APP.UncubeAccount, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: false");
				bool flag3 = new Adb("shell /system/xbin/bstk/su -c pm unblock " + S.APP.S2P, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: false");
				flag = num2 || flag3;
			}
			new Log(S.ACTION.WINDOW_OF_PURCHASE, Patch ? S.ACTION.PATCH : S.ACTION.UNPATCH, flag, LogLevel.L_5).Write();
			return flag;
		}

		public static bool GoogleSignin(bool Patch)
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell am force-stop " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run());
			flag = ((!Patch) ? (flag & new Adb("shell /system/xbin/bstk/su 0 pm unblock " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: false")) : (flag & new Adb("shell /system/xbin/bstk/su 0 pm block " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: true")));
			new Log(S.ACTION.GOOGLE_SIGN_IN, Patch ? S.ACTION.PATCH : S.ACTION.UNPATCH, flag, LogLevel.L_5).Write();
			return flag;
		}

		public static bool Root(bool Patch)
		{
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				if (Patch)
				{
					if (!File.Exists(Path.Combine(P.DIR.UTILS, P.FILE.SU_X86)))
					{
						flag = false;
						MessageBox.Show(Path.Combine(P.DIR.UTILS, P.FILE.SU_X86) + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
					}
					else
					{
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 mount -o remount rw /", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 mount -o remount rw /system", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 touch /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 chown 2000.2000 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							string text = new Adb("push \"" + Path.Combine(P.DIR.UTILS, P.FILE.SU_X86) + "\" /system/xbin/su", Adb.Redirect.RedirectStandardError).Run();
							if (text.Contains("No such file or directory"))
							{
								try
								{
									File.Copy(Path.Combine(P.DIR.UTILS, P.FILE.SU_X86), Path.Combine(P.DIR.BST_SHARED_FOLDER, P.FILE.SU_X86), true);
									string text2 = string.Format("{0}/{1}", P.ANDROID_DIR.BST_SHARED_FOLDER, P.FILE.SU_X86);
									text = new Adb("shell \"/system/xbin/bstk/su 0 dd bs=" + Global.DDBlockSize + " if=" + text2 + " of=/system/xbin/su\"", Adb.Redirect.RedirectStandardOutput).Run();
									if (!File.Exists(Path.Combine(P.DIR.BST_SHARED_FOLDER, P.FILE.SU_X86)))
									{
										File.Delete(Path.Combine(P.DIR.BST_SHARED_FOLDER, P.FILE.SU_X86));
									}
								}
								catch
								{
								}
							}
							if (text.Contains("bytes"))
							{
								flag = true;
							}
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 chown 0.0 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 chmod 06755 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/su -c \"touch /system/Check\"", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = new Adb("shell \"/system/xbin/su -c 'ls -l /system/Check' | awk '{print $7}'\"", Adb.Redirect.RedirectStandardOutput).Run() == "Check";
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell \"/system/xbin/su -c 'rm -f /system/Check'\"", Adb.Redirect.RedirectStandardOutput).Run());
						}
					}
				}
				else
				{
					new Adb("shell \"/system/xbin/bstk/su 0 rm -f /system/Check'\"", Adb.Redirect.RedirectStandardOutput).Run();
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 rm -f /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
					}
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 rm -f /system/bin/su", Adb.Redirect.RedirectStandardOutput).Run());
					}
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 mount -o remount ro /system", Adb.Redirect.RedirectStandardOutput).Run());
					}
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 mount -o remount ro /", Adb.Redirect.RedirectStandardOutput).Run());
					}
					new Adb("shell /system/xbin/su -c \"touch /system/Check\"", Adb.Redirect.RedirectStandardOutput).Run();
					if (flag)
					{
						flag = new Adb("shell \"/system/xbin/su -c 'ls -l /system/Check' | awk '{print $7}'\"", Adb.Redirect.RedirectStandardOutput).Run() != "Check";
					}
				}
			}
			new Log(S.ACTION.ROOT, Patch ? S.ACTION.PATCH : S.ACTION.UNPATCH, flag, LogLevel.L_5).Write();
			return flag;
		}
	}
}
