using System;
using System.IO;
using System.Threading;
using bs;

namespace bs2
{
	public class ManualSettings
	{
		public string IMEI
		{
			get
			{
				return getProp("bst.imei");
			}
			set
			{
				bool flag = setProp("setprop", "bst.imei", value);
				Logs.L_4(S.Action.SET, "IMEI", value, flag);
			}
		}

		public string AndroidId
		{
			get
			{
				return getProp("ro.bst.device.android_id");
			}
			set
			{
				bool flag = setProp("settings put secure", "android_id", value);
				flag &= setProp("setprop", "ro.bst.device.android_id", value);
				Logs.L_4(S.Action.SET, "Android Id", value, flag);
			}
		}

		private string getProp(string propName)
		{
			return new Adb("shell " + Global.su0 + " getprop " + propName, Adb.Redirect.RedirectStandardOutput).Run();
		}

		private bool setProp(string cmd, string propName, string value)
		{
			string text = new Adb("shell \"" + Global.su0 + " cat /system/etc/init.sh | grep -c '" + propName + "'\"", Adb.Redirect.RedirectStandardOutput).Run();
			FileCommander.Instance.RemountSystem();
			if (!(text == "0"))
			{
				if (!(text == "1"))
				{
				}
				new Adb("shell \"" + Global.su0 + " sed -i 's/" + cmd + " " + propName + ".*/" + cmd + " " + propName + " " + value + "/g' /system/etc/init.sh\"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			else
			{
				new Adb("shell \"" + Global.su0 + " sed -i '1s/^/" + cmd + " " + propName + " " + value + "\n/' /system/etc/init.sh\"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			return string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " " + cmd + " " + propName + " " + value, Adb.Redirect.RedirectStandardOutput).Run());
		}

		public static bool FrameworkPatch(string sourceFileName)
		{
			bool flag = false;
			if (Info.IsRootUnlocked == RootState.Unlocked)
			{
				try
				{
					ReturnCode returnCode = ReturnCode.OK;
					FileCommander.Instance.RemountSystem();
					File.Copy(Path.Combine(P.DIR.Tweaker.Utils, sourceFileName), Path.Combine(P.DIR.BS.SharedFolder, P.FILE.ServicesJar), true);
					FileInfoEx_Windows fileInfoEx_Windows = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.File, Path.Combine(P.DIR.BS.SharedFolder, P.FILE.ServicesJar));
					FileInfoEx_Android fileInfoEx_Android = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, "/system/framework/services.jar");
					FileInfoEx_Android fileInfoEx_Android2 = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, "/system/framework/services.jar.bak");
					if (!fileInfoEx_Android2.IsExist())
					{
						returnCode = new FcCopyEx_Android(fileInfoEx_Android, CancellationToken.None).CopyFileToAndroidTo(fileInfoEx_Android2);
					}
					if (returnCode == ReturnCode.OK)
					{
						returnCode = new FcCopyEx_Windows(fileInfoEx_Windows, CancellationToken.None).CopyFileToAndroidTo(fileInfoEx_Android);
						fileInfoEx_Windows.Delete();
						flag = returnCode == ReturnCode.OK;
					}
				}
				catch (Exception e)
				{
					Logs.E(S.Action.PATCH, e);
				}
			}
			Logs.L_4(S.Action.PATCH, "framework", flag);
			return flag;
		}

		public static bool FrameworkUnPatch()
		{
			bool flag = false;
			if (Info.IsRootUnlocked == RootState.Unlocked)
			{
				try
				{
					FileCommander.Instance.RemountSystem();
					FileInfoEx_Android to = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, "/system/framework/services.jar");
					FileInfoEx_Android fileInfoEx_Android = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, "/system/framework/services.jar.bak");
					if (fileInfoEx_Android.IsExist() && (flag = new FcCopyEx_Android(fileInfoEx_Android, CancellationToken.None).CopyFileToAndroidTo(to) == ReturnCode.OK))
					{
						fileInfoEx_Android.Delete();
					}
				}
				catch (Exception e)
				{
					Logs.E(S.Action.PATCH, e);
				}
			}
			Logs.L_4(S.Action.UNPATCH, "framework", flag);
			return flag;
		}
	}
}
