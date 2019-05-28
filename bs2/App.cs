using System;
using System.IO;
using bs;

namespace bs2
{
	public class App : IComparable
	{
		public string Name { get; set; }

		public string FileName { get; set; }

		public string FullPath { get; set; }

		public string PackageName { get; set; }

		public string ActivityName { get; set; }

		public string AssociatedFile { get; set; }

		public App(string packageName)
		{
			PackageName = packageName;
		}

		public bool Open()
		{
			bool flag = AdbTcp.Instance.AdbConnected;
			if (flag)
			{
				flag = !AdbTcp.Instance.SendMessage("am start -n " + PackageName + "/" + ActivityName).Contains("Error");
			}
			Logs.L_5(S.Action.OPEN_APP, PackageName, flag);
			return flag;
		}

		public bool Stop()
		{
			bool adbConnected = AdbTcp.Instance.AdbConnected;
			if (adbConnected)
			{
				AdbTcp.Instance.SendMessage("am force-stop " + PackageName, false);
			}
			return adbConnected;
		}

		public bool Clean()
		{
			bool adbConnected = AdbTcp.Instance.AdbConnected;
			if (adbConnected)
			{
				AdbTcp.Instance.SendMessage("pm clear " + PackageName, false);
			}
			return adbConnected;
		}

		public bool Block()
		{
			string text = "";
			if (AdbTcp.Instance.AdbConnected)
			{
				text = AdbTcp.Instance.SendMessage("pm block " + PackageName, false);
			}
			return text.Contains("new blocked state: true");
		}

		public bool Unblock()
		{
			string text = "";
			if (AdbTcp.Instance.AdbConnected)
			{
				text = AdbTcp.Instance.SendMessage("pm unblock " + PackageName, false);
			}
			return text.Contains("new blocked state: false");
		}

		public bool Disable()
		{
			string text = "";
			if (AdbTcp.Instance.AdbConnected)
			{
				text = AdbTcp.Instance.SendMessage("pm disable " + PackageName, false);
			}
			return text.Contains("new state: disabled");
		}

		public bool Enable()
		{
			string text = "";
			if (AdbTcp.Instance.AdbConnected)
			{
				text = AdbTcp.Instance.SendMessage("pm enable " + PackageName, false);
			}
			return text.Contains("new state: enabled");
		}

		public bool Hide()
		{
			string text = "";
			if (AdbTcp.Instance.AdbConnected)
			{
				text = AdbTcp.Instance.SendMessage("pm hide " + PackageName, false);
			}
			return text.Contains("new hidden state: true");
		}

		public bool Unhide()
		{
			string text = "";
			if (AdbTcp.Instance.AdbConnected)
			{
				text = AdbTcp.Instance.SendMessage("pm unhide " + PackageName, false);
			}
			return text.Contains("new hidden state: false");
		}

		public bool Install()
		{
			bool flag = AdbTcp.Instance.AdbConnected;
			if (flag)
			{
				File.Copy(FullPath, Path.Combine(P.DIR.BS.SharedFolder, Name), true);
				string text = string.Format("{0}/{1}", P.DIR.ANDROID_DIR.BstSharedFolder, Name);
				string text2 = AdbTcp.Instance.SendMessage("pm install -r " + text);
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				flag = text2.Contains("Success");
				Logs.L_1(S.Action.ROOT, "Install " + PackageName, text2, flag);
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
