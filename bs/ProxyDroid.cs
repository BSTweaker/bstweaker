using System;
using System.IO;
using System.Text.RegularExpressions;

namespace bs
{
	public class ProxyDroid
	{
		private string IP;

		private string Port;

		public ProxyDroid()
		{
		}

		public ProxyDroid(string IP, string Port)
		{
			this.IP = IP;
			this.Port = Port;
		}

		public bool Run(bool NeedCreateSharedPrefs)
		{
			bool flag = false;
			try
			{
				string path = Path.Combine(P.DIR.ACCHANGER.Utils, P.FILE.XML.Org_proxydroid_preferences);
				string text = Path.Combine(P.DIR.NoSync, P.FILE.XML.Org_proxydroid_preferences);
				Directory.CreateDirectory(P.DIR.NoSync);
				File.WriteAllText(text, Regex.Replace(File.ReadAllText(path), "99.99.99.99", IP));
				File.WriteAllText(text, Regex.Replace(File.ReadAllText(text), "9999", Port));
				if (Adb.AdbConnected())
				{
					App app = new App
					{
						PackageName = "org.proxydroid",
						ActivityName = "org.proxydroid.ProxyDroid",
						Name = "ProxyDroid"
					};
					app.Close();
					new Adb("shell /system/xbin/bstk/su 0 rm -rf /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run();
					new Adb("shell /system/xbin/bstk/su 0 mkdir /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run();
					new Adb("shell /system/xbin/bstk/su 0 busybox chmod -R 777  /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run();
					new Adb("shell /system/xbin/bstk/su 0 busybox chown -R 2000.2000 /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run();
					string text2 = new Adb("push \"" + text + "\" /data/data/tmp/" + P.FILE.XML.Org_proxydroid_preferences, Adb.Redirect.RedirectStandardError).Run();
					flag = text2.Contains("bytes");
					if (NeedCreateSharedPrefs)
					{
						string uidGuid = app.GetUidGuid();
						text2 = new Adb("shell /system/xbin/bstk/su 0 mkdir -p /data/data/org.proxydroid/shared_prefs", Adb.Redirect.RedirectStandardOutput).Run();
						text2 = new Adb("shell /system/xbin/bstk/su 0 cp /data/data/tmp/" + P.FILE.XML.Org_proxydroid_preferences + " /data/data/org.proxydroid/shared_prefs/" + P.FILE.XML.Org_proxydroid_preferences, Adb.Redirect.RedirectStandardOutput).Run();
						text2 = new Adb("shell /system/xbin/bstk/su 0 busybox chown -R " + uidGuid + "." + uidGuid + " /data/data/org.proxydroid/", Adb.Redirect.RedirectStandardOutput).Run();
					}
					else
					{
						text2 = new Adb("shell /system/xbin/bstk/su 0 cp /data/data/tmp/" + P.FILE.XML.Org_proxydroid_preferences + " /data/data/org.proxydroid/shared_prefs/" + P.FILE.XML.Org_proxydroid_preferences, Adb.Redirect.RedirectStandardOutput).Run();
					}
					flag &= string.IsNullOrEmpty(text2);
					flag &= app.Open();
				}
			}
			catch (Exception e)
			{
				new LogCatch("Create proxydroid: ", e).Write();
			}
			new Log(S.ACTION.RUN_PROXY, flag, flag ? S.RESULT.PROXY_OK : S.RESULT.PROXY_ERR, LogLevel.L_3).Write();
			return flag;
		}

		public bool Stop()
		{
			bool flag = false;
			try
			{
				if (Adb.AdbConnected())
				{
					App obj = new App
					{
						PackageName = "org.proxydroid",
						ActivityName = "org.proxydroid.ProxyDroid",
						Name = "ProxyDroid"
					};
					flag = obj.Open();
					new Adb("shell system/xbin/bstk/su 0 /data/data/org.proxydroid/proxy.sh stop", Adb.Redirect.RedirectStandardOutput).Run();
					flag &= new Adb("shell /system/xbin/bstk/su 0 am stopservice org.proxydroid/.ProxyDroidService", Adb.Redirect.RedirectStandardOutput).Run().Contains("Service");
					obj.Close();
				}
			}
			catch (Exception e)
			{
				new LogCatch("Close proxydroid: ", e).Write();
			}
			new Log(S.ACTION.STOP_PROXY, flag, flag ? S.RESULT.PROXY_OK : S.RESULT.PROXY_ERR, LogLevel.L_5).Write();
			return flag;
		}
	}
}
