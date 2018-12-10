using System;
using System.Collections.Generic;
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
				return new Adb("shell " + Global.su0 + " getprop bst.imei", Adb.Redirect.RedirectStandardOutput).Run();
			}
			set
			{
				string text = "";
				string text2 = new Adb("shell \"" + Global.su0 + " cat /system/etc/init.sh | grep -c 'bst.imei'\"", Adb.Redirect.RedirectStandardOutput).Run();
				new FileCommander().RemountSystem();
				if (!(text2 == "0"))
				{
					if (!(text2 == "1"))
					{
					}
					text = new Adb("shell \"" + Global.su0 + " sed -i 's/setprop bst.imei.*/setprop bst.imei " + value + "/g' /system/etc/init.sh\"", Adb.Redirect.RedirectStandardOutput).Run();
				}
				else
				{
					text = new Adb("shell \"" + Global.su0 + " sed -i '1s/^/setprop bst.imei " + value + "\n/' /system/etc/init.sh\"", Adb.Redirect.RedirectStandardOutput).Run();
				}
				text = new Adb("shell " + Global.su0 + " setprop bst.imei " + value, Adb.Redirect.RedirectStandardOutput).Run();
				Logs.L_4(S.Action.SET, "IMEI", value, string.IsNullOrEmpty(text));
			}
		}

		public string RandomImei()
		{
			List<string> list = new List<string>
			{
				"35", "01", "33", "44", "45", "49", "50", "51", "52", "53",
				"54", "86", "91", "98", "99"
			};
			string text = Utils.Random09(15);
			for (int i = 0; i < 1000; i++)
			{
				text = list[new Random().Next(list.Count)] + Utils.Random09(13);
				if (checkIMEI(text))
				{
					break;
				}
			}
			return text;
		}

		private bool checkIMEI(string source)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < source.Length - 1; i++)
			{
				if (i % 2 == 0)
				{
					num += Convert.ToInt32(source.Substring(i, 1));
					continue;
				}
				num2 = Convert.ToInt32(source.Substring(i, 1)) * 2;
				num += ((num2 < 10) ? num2 : (num2 / 10 + num2 % 10));
			}
			return ((num % 10 != 0) ? (10 - num % 10) : 0).ToString() == source.Substring(source.Length - 1, 1);
		}

		public bool FrameworkPatch(string sourceFileName)
		{
			bool flag = false;
			if (Info.IsRootUnlocked == RootState.Unlocked)
			{
				try
				{
					ReturnCode returnCode = ReturnCode.OK;
					new FileCommander().RemountSystem();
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

		public bool FrameworkUnPatch()
		{
			bool flag = false;
			if (Info.IsRootUnlocked == RootState.Unlocked)
			{
				try
				{
					new FileCommander().RemountSystem();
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
