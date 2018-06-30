using System;
using System.IO;
using System.Threading;
using bs;

namespace BS2
{
	public class R_FileCommander_WindowsToAndroid
	{
		public event Action<ProgressInfo> ProgressChanged;

		public event Action<bool> WorkCompleted;

		public bool CopyFileWindowsToAndroid(FileInfoExtend SumFileInfoInWindows_From, FileInfoExtend SumFileInfoInAndroid_To, CancellationToken token)
		{
			bool flag = false;
			FileInfoExtend fileInfoExtend = new FileInfoExtend
			{
				Name = SumFileInfoInWindows_From.Name,
				FullName = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, SumFileInfoInWindows_From.Name),
				Length = SumFileInfoInWindows_From.Length
			};
			fileInfoExtend.FullName = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, SumFileInfoInWindows_From.Name);
			CreateCleanTmp();
			if (Utils.ProcessStartWithRedirectStandardOutput("cmd", string.Format("/C MKLINK /H \"{0}\" \"{1}\"", Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, SumFileInfoInWindows_From.Name), SumFileInfoInWindows_From.FullName)).Contains("<<===>>") && File.Exists(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, SumFileInfoInWindows_From.Name)))
			{
				R_FileCommander_AndroidToAndroid r_FileCommander_AndroidToAndroid = new R_FileCommander_AndroidToAndroid();
				r_FileCommander_AndroidToAndroid.ProgressChanged += InnerCopy_ProgressChanged;
				flag = r_FileCommander_AndroidToAndroid.CopyFile(fileInfoExtend, SumFileInfoInAndroid_To, token);
			}
			Logs.L_5(S.Action.COPY, fileInfoExtend.Name, flag);
			this.WorkCompleted(true);
			return flag;
		}

		private void InnerCopy_ProgressChanged(ProgressInfo progressInfo)
		{
			this.ProgressChanged(progressInfo);
		}

		private void CreateCleanTmp()
		{
			if (Directory.Exists(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp)))
			{
				FileInfo[] files = new DirectoryInfo(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp)).GetFiles();
				foreach (FileInfo fileInfo in files)
				{
					try
					{
						File.Delete(fileInfo.FullName);
					}
					catch (Exception e)
					{
						Logs.E(S.Action.DELETE, e);
					}
				}
				return;
			}
			try
			{
				Directory.CreateDirectory(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp));
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.CREATE_FOLDER, e2);
			}
		}
	}
}
