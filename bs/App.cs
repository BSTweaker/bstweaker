using System;
using System.IO;

namespace bs
{
	public class App : IComparable
	{
		public string Name { get; set; }

		public string FileName { get; set; }

		public string FullPath { get; set; }

		public string PackageName { get; set; }

		public string ActivityName { get; set; }

		public string AssociatedFile { get; set; }

		public bool Open()
		{
			bool flag = Adb.AdbConnected() && !new Adb("shell " + Global.su0 + " am start -n " + PackageName + "/" + ActivityName, Adb.Redirect.RedirectStandardOutput).Run().Contains("Error");
			Logs.L_5(S.Action.OPEN_APP, PackageName, flag);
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
