using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using bs;

namespace bs2
{
	public class FcCopyEx_Android : IFcCopyEx
	{
		private FileInfoEx_Android _from;

		private CancellationToken _token;

		public event EventHandler<ProgressInfoTotalEventArgs> CopyFile_A_ProgressTotalChanged;

		public event EventHandler<ProgressInfoEventArgs> CopyFile_A_ProgressChanged;

		public event EventHandler<ReturnCodeEventArgs> CopyFile_A_WorkCompleted;

		public event EventHandler<ReturnCodeEventArgs> CopyDirectory_A_WorkCompleted;

		public FcCopyEx_Android(FileInfoEx_Android from, CancellationToken token)
		{
			new FileCommander().CreateTmp();
			_from = from;
			_token = token;
		}

		public ReturnCode CopyDirectoryToAndroidTo(FileInfoEx_Android to)
		{
			throw new NotImplementedException();
		}

		public ReturnCode CopyDirectoryToWindowsTo(FileInfoEx_Windows to)
		{
			ReturnCode returnCode = ReturnCode.OK;
			try
			{
				new FileCommander().CleanTmp();
				FileInfoEx_Android fileInfoEx_Android = _from;
				List<string> subFolders = new FileCommander().GetSubFolders(_from);
				int result = 1;
				int num = 0;
				int.TryParse(new Adb(string.Format("shell \"/system/xbin/bstk/su 0 find \\\"{0}\\\" -type f | wc -l \"", _from.FullName), Adb.Redirect.RedirectStandardOutput).Run(), out result);
				foreach (string item in subFolders)
				{
					_token.ThrowIfCancellationRequested();
					string text = ((item.Length > fileInfoEx_Android.FullName.Length) ? item.Substring(fileInfoEx_Android.FullName.Length) : "");
					string text2 = Path.Combine(to.FullName, text.Replace("/", "\\"));
					string folder = string.Format("{0}/{1}", _from.FullName, text.Replace("//", "/"));
					Directory.CreateDirectory(text2);
					foreach (FileInfoEx_Android item2 in new FcPanel().GetListDirectoryAndFileAndroid(folder))
					{
						_token.ThrowIfCancellationRequested();
						FileInfoEx_Android fileInfoEx_Android2 = item2;
						if (item2.Type == FileInfoEx_TypeEnums.Folder)
						{
							continue;
						}
						string fullName = Path.Combine(text2, item2.Name);
						FileInfoEx_Windows to2 = new FileInfoEx_Windows(FileInfoEx_TypeEnums.File, fullName)
						{
							Length = item2.Length
						};
						FcCopyEx_Android fcCopyEx_Android = new FcCopyEx_Android(fileInfoEx_Android2, _token);
						fcCopyEx_Android.CopyFile_A_ProgressChanged += (object sender, ProgressInfoEventArgs progressInfo) =>
						{
							progressInfo.FileName = _from.Name;
							EventHandler<ProgressInfoEventArgs> eventHandler2 = this.CopyFile_A_ProgressChanged;
							if (eventHandler2 != null)
							{
								eventHandler2(sender, progressInfo);
							}
						};
						returnCode = fcCopyEx_Android.CopyFileToWindowsTo(to2);
						this.CopyFile_A_ProgressTotalChanged(this, new ProgressInfoTotalEventArgs(++num, result));
						if (returnCode != ReturnCode.OK)
						{
							throw new ExceptionWithCode(returnCode);
						}
					}
				}
			}
			catch (ExceptionWithCode exceptionWithCode)
			{
				returnCode = exceptionWithCode.ErrorCode;
			}
			catch (OperationCanceledException)
			{
				returnCode = ReturnCode.Cancelled;
			}
			catch (Exception e)
			{
				returnCode = ReturnCode.Error;
				Logs.E(S.Action.Copy, e);
			}
			Logs.L_5(S.Action.COPY, _from.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler = this.CopyDirectory_A_WorkCompleted;
			if (eventHandler != null)
			{
				eventHandler(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode CopyFileToWindowsTo(FileInfoEx_Windows to)
		{
			ReturnCode returnCode = ReturnCode.Error;
			try
			{
				if (_from.Length > new FileCommander().GetFreeSpace(true, to.GetPathRoot()))
				{
					throw new ExceptionWithCode(ReturnCode.Not_Enough_Free_Space);
				}
				EventHandler<ProgressInfoEventArgs> eventHandler = this.CopyFile_A_ProgressChanged;
				if (eventHandler != null)
				{
					eventHandler(this, new ProgressInfoEventArgs(_from.Name, 0L, 0L));
				}
				string text = ".tmp." + Utils.RandomHEX(6);
				string fullName = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, text);
				FileInfoEx_Windows fileInfoEx_Windows = new FileInfoEx_Windows(to.Type, fullName);
				string fullPath = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, text);
				FileInfoEx_Android to2 = new FileInfoEx_Android(FileInfoEx_TypeEnums.File, fullPath, "0", "0")
				{
					Length = _from.Length
				};
				FcCopyEx_Android fcCopyEx_Android = new FcCopyEx_Android(_from, _token);
				fcCopyEx_Android.CopyFile_A_ProgressChanged += (object sender, ProgressInfoEventArgs progressInfo) =>
				{
					progressInfo.FileName = _from.Name;
					EventHandler<ProgressInfoEventArgs> eventHandler3 = this.CopyFile_A_ProgressChanged;
					if (eventHandler3 != null)
					{
						eventHandler3(sender, progressInfo);
					}
				};
				returnCode = fcCopyEx_Android.CopyFileToAndroidTo(to2);
				if (returnCode == ReturnCode.OK)
				{
					try
					{
						if (File.Exists(fileInfoEx_Windows.FullName))
						{
							to.Delete();
							File.Move(fileInfoEx_Windows.FullName, to.FullName);
						}
					}
					catch (Exception e)
					{
						returnCode = ReturnCode.Error;
						Logs.E(S.Action.MOVE, e);
					}
				}
				fileInfoEx_Windows.Delete();
			}
			catch (ExceptionWithCode exceptionWithCode)
			{
				returnCode = exceptionWithCode.ErrorCode;
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.Copy, e2);
			}
			Logs.L_5(S.Action.COPY, _from.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler2 = this.CopyFile_A_WorkCompleted;
			if (eventHandler2 != null)
			{
				eventHandler2(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode CopyFileToAndroidTo(FileInfoEx_Android to)
		{
			ReturnCode returnCode = ReturnCode.Error;
			if (Global.Refactoring)
			{
				Global.DDBlockSize = 64L;
			}
			Task<string> task = null;
			try
			{
				to.Delete();
				EventHandler<ProgressInfoEventArgs> eventHandler = this.CopyFile_A_ProgressChanged;
				if (eventHandler != null)
				{
					eventHandler(this, new ProgressInfoEventArgs(_from.Name, 0L, 0L));
				}
				task = Task<string>.Factory.StartNew(() => new Adb(string.Format("shell \"/system/xbin/bstk/su 0 dd bs={0} if=\\\"{1}\\\" of=\\\"{2}\\\" \"", Global.DDBlockSize, _from.FullName, to.FullName), Adb.Redirect.RedirectStandardOutput).Run(), _token);
				while (!task.IsCompleted)
				{
					_token.ThrowIfCancellationRequested();
					long fileSizeInAndroid = new FileCommander().GetFileSizeInAndroid(to.FullName);
					ProgressInfoEventArgs e = new ProgressInfoEventArgs(_from.Name, fileSizeInAndroid, _from.Length);
					EventHandler<ProgressInfoEventArgs> eventHandler2 = this.CopyFile_A_ProgressChanged;
					if (eventHandler2 != null)
					{
						eventHandler2(this, e);
					}
					for (int num = 0; num < 100; num++)
					{
						if (task.IsCompleted)
						{
							break;
						}
						Thread.Sleep(1);
					}
				}
				string[] array = task.Result.Split('\r', '\n');
				foreach (string text in array)
				{
					if (text.Contains("Read-only"))
					{
						throw new ExceptionWithCode(ReturnCode.Read_Only_Filesystem);
					}
					if ((text.Contains("bytes transferred") | text.Contains("copied")) && text.Contains(_from.Length.ToString()))
					{
						to.Chown(to.Owner, to.Group);
						to.Chmod("644");
						returnCode = ReturnCode.OK;
						break;
					}
				}
			}
			catch (ExceptionWithCode exceptionWithCode)
			{
				returnCode = exceptionWithCode.ErrorCode;
			}
			catch (OperationCanceledException)
			{
				new Adb("shell \"/system/xbin/bstk/su 0 kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell \"/system/xbin/bstk/su 0 kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
				if (task != null)
				{
					task.Wait();
					TaskStatus status = task.Status;
				}
				returnCode = ReturnCode.Cancelled;
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.Copy, e2);
			}
			EventHandler<ReturnCodeEventArgs> eventHandler3 = this.CopyFile_A_WorkCompleted;
			if (eventHandler3 != null)
			{
				eventHandler3(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}
	}
}
