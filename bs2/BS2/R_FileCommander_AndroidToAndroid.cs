using System;
using System.Threading;
using System.Threading.Tasks;
using bs;

namespace BS2
{
	internal class R_FileCommander_AndroidToAndroid
	{
		private long EmuLength;

		public event Action<ProgressInfo> ProgressChanged;

		public bool CopyFile(FileInfoExtend SumFileInfoInAndroid_From, FileInfoExtend SumFileInfoInAndroid_To, CancellationToken token)
		{
			bool result = false;
			Global.DDBlockSize = 64L;
			Task<string> task = Task<string>.Factory.StartNew(() => new Adb("shell \"/system/xbin/bstk/su 0 dd bs=" + Global.DDBlockSize + " if=" + SumFileInfoInAndroid_From.FullName + " of=" + SumFileInfoInAndroid_To.FullName + "\"", Adb.Redirect.RedirectStandardOutput).Run());
			while (!task.IsCompleted)
			{
				Console.WriteLine(string.Format("Token State: CancelRequested: {0}. ", Global.tokenSource.IsCancellationRequested));
				if (token.IsCancellationRequested)
				{
					new Adb("shell \"/system/xbin/bstk/su 0 kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
					new Adb("shell \"/system/xbin/bstk/su 0 kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
					task.Wait();
					TaskStatus status = task.Status;
					break;
				}
				ProgressInfo obj = new ProgressInfo(ProgressCopyWindowsToAndroid(SumFileInfoInAndroid_To.FullName), SumFileInfoInAndroid_From.Length)
				{
					FileName = SumFileInfoInAndroid_From.Name
				};
				this.ProgressChanged(obj);
				Thread.Sleep(100);
			}
			string[] array = task.Result.Split('\r', '\n');
			foreach (string text in array)
			{
				if (text.Contains("bytes") && text.Contains(SumFileInfoInAndroid_From.Length.ToString()))
				{
					SumFileInfoInAndroid_To.Chown(SumFileInfoInAndroid_To.Owner, SumFileInfoInAndroid_To.Group);
					SumFileInfoInAndroid_To.Chmod("664");
					result = true;
					break;
				}
			}
			return result;
		}

		private long ProgressCopyWindowsToAndroid(string FileName)
		{
			long result = 0L;
			try
			{
				string text = new Adb("shell \"/system/xbin/bstk/su 0 stat -t " + FileName + " | awk '{print $2}' \"", Adb.Redirect.RedirectStandardOutput).Run();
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
	}
}
