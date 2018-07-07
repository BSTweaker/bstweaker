using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using bs;
using bs2;

namespace BS2
{
	public class FcCopyEx
	{
		private FileCommander _main;

		public event EventHandler<ProgressInfoEventArgs> CopyFile_ProgressChanged;

		public event EventHandler<ReturnCodeEventArgs> CopyFile_WorkCompleted;

		public event EventHandler<ReturnCodeEventArgs> CopyDirectory_WorkCompleted;

		public FcCopyEx()
		{
			_main = new FileCommander();
			_main.CreateTmp();
		}

		public ReturnCode CopyDirectoryWindowsToAndroid(FileInfoExtend SumFileInfoInWindows_From, FileInfoExtend SumFileInfoInAndroid_To, CancellationToken token = default(CancellationToken))
		{
			ReturnCode returnCode = ReturnCode.OK;
			try
			{
				_main.CleanTmp();
				DirectoryInfo directoryInfo = new DirectoryInfo(SumFileInfoInWindows_From.FullName);
				string fullName = SumFileInfoInAndroid_To.FullName;
				_main.CreateFolderBS(fullName);
				DirectoryInfo[] directories = directoryInfo.GetDirectories("*", SearchOption.AllDirectories);
				foreach (DirectoryInfo directoryInfo2 in directories)
				{
					token.ThrowIfCancellationRequested();
					string fullFolderName = string.Format("{0}/{1}", fullName, directoryInfo2.FullName.Replace(directoryInfo.FullName, "")).Replace("\\", "/").Replace("//", "/");
					_main.CreateFolderBS(fullFolderName);
				}
				new FcFileEx(SumFileInfoInAndroid_To).Chown(SumFileInfoInAndroid_To.Owner, SumFileInfoInAndroid_To.Group, true);
				FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
				foreach (FileInfo fileInfo in files)
				{
					token.ThrowIfCancellationRequested();
					FileInfoExtend sumFileInfoInWindows_From = new FileInfoExtend
					{
						Name = fileInfo.Name,
						FullName = fileInfo.FullName,
						Length = fileInfo.Length,
						Type = FileInfoExtend.TypeEnums.File,
						LeftRigth = FileInfoExtend.LeftRightEnums.Windows
					};
					FileInfoExtend sumFileInfoInAndroid_To = new FileInfoExtend
					{
						Name = fileInfo.Name,
						FullName = string.Format("{0}/{1}/{2}", fullName, Path.GetDirectoryName(fileInfo.FullName).Replace(directoryInfo.FullName, ""), fileInfo.Name).Replace("\\", "/").Replace("//", "/"),
						Owner = SumFileInfoInAndroid_To.Owner,
						Group = SumFileInfoInAndroid_To.Group,
						LeftRigth = FileInfoExtend.LeftRightEnums.Android,
						Type = FileInfoExtend.TypeEnums.File
					};
					returnCode = CopyFileWindowsToAndroid(sumFileInfoInWindows_From, sumFileInfoInAndroid_To, token);
					if (returnCode == ReturnCode.NotEnoughFreeSpace || returnCode == ReturnCode.LinkError)
					{
						throw new ExceptionWithCode(returnCode);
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
			Logs.L_5(S.Action.COPY, SumFileInfoInWindows_From.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler = this.CopyDirectory_WorkCompleted;
			if (eventHandler != null)
			{
				eventHandler(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode CopyFileWindowsToAndroid(FileInfoExtend SumFileInfoInWindows_From, FileInfoExtend SumFileInfoInAndroid_To, CancellationToken token = default(CancellationToken))
		{
			ReturnCode returnCode = ReturnCode.Error;
			EventHandler<ProgressInfoEventArgs> eventHandler = this.CopyFile_ProgressChanged;
			if (eventHandler != null)
			{
				eventHandler(this, new ProgressInfoEventArgs(SumFileInfoInWindows_From.Name, 0L, 0L));
			}
			FileInfoExtend fileInfoExtend = (FileInfoExtend)SumFileInfoInWindows_From.Clone();
			fileInfoExtend.Name = ".tmp." + Utils.RandomHEX(6);
			fileInfoExtend.FullName = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name);
			FileInfoExtend sumFileInfoInAndroid_From = new FileInfoExtend
			{
				Name = fileInfoExtend.Name,
				FullName = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name),
				Length = SumFileInfoInWindows_From.Length
			};
			try
			{
				if (SumFileInfoInWindows_From.Length > _main.GetFreeSpace(SumFileInfoInAndroid_To))
				{
					throw new ExceptionWithCode(ReturnCode.NotEnoughFreeSpace);
				}
				if (!Utils.ProcessStartWithRedirectStandardOutput("cmd", string.Format("/C MKLINK /H \"{0}\" \"{1}\"", fileInfoExtend.FullName, SumFileInfoInWindows_From.FullName)).Contains("<<===>>") | !File.Exists(fileInfoExtend.FullName))
				{
					throw new ExceptionWithCode(ReturnCode.LinkError);
				}
				FcCopyEx fcCopyEx = new FcCopyEx();
				fcCopyEx.CopyFile_ProgressChanged += (object sender, ProgressInfoEventArgs progressInfo) =>
				{
					progressInfo.FileName = SumFileInfoInWindows_From.Name;
					EventHandler<ProgressInfoEventArgs> eventHandler3 = this.CopyFile_ProgressChanged;
					if (eventHandler3 != null)
					{
						eventHandler3(sender, progressInfo);
					}
				};
				returnCode = fcCopyEx.CopyFileAndroidToAndroid(sumFileInfoInAndroid_From, SumFileInfoInAndroid_To, token);
			}
			catch (ExceptionWithCode exceptionWithCode)
			{
				returnCode = exceptionWithCode.ErrorCode;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.Copy, e);
			}
			new FcFileEx(fileInfoExtend).Delete();
			Logs.L_5(S.Action.COPY, SumFileInfoInWindows_From.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler2 = this.CopyFile_WorkCompleted;
			if (eventHandler2 != null)
			{
				eventHandler2(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode CopyDirectoryAndroidToWindows(FileInfoExtend sumFileInfoInAndroid_From, FileInfoExtend sumFileInfoInWindows_To, CancellationToken token)
		{
			ReturnCode returnCode = ReturnCode.OK;
			try
			{
				_main.CleanTmp();
				foreach (string subFolder in _main.GetSubFolders(sumFileInfoInAndroid_From))
				{
					string text = ((subFolder.Length > sumFileInfoInAndroid_From.FullName.Length) ? subFolder.Substring(sumFileInfoInAndroid_From.FullName.Length) : "");
					string text2 = Path.Combine(sumFileInfoInWindows_To.FullName, text.Replace("/", "\\"));
					string folder = string.Format("{0}/{1}", sumFileInfoInAndroid_From.FullName, text.Replace("//", "/"));
					Directory.CreateDirectory(text2);
					foreach (FileInfoExtend item in new FcPanel().GetListDirectoryAndFileAndroid(folder))
					{
						FileInfoExtend sumFileInfoInAndroid_From2 = item;
						if (item.Type != FileInfoExtend.TypeEnums.Folder)
						{
							FileInfoExtend sumFileInfoInWindows_To2 = new FileInfoExtend
							{
								Name = item.Name,
								FullName = Path.Combine(text2, item.Name),
								Length = item.Length
							};
							returnCode = CopyFileAndroidToWindows(sumFileInfoInAndroid_From2, sumFileInfoInWindows_To2, token);
							if (returnCode == ReturnCode.NotEnoughFreeSpace)
							{
								throw new ExceptionWithCode(returnCode);
							}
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
			Logs.L_5(S.Action.COPY, sumFileInfoInAndroid_From.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler = this.CopyDirectory_WorkCompleted;
			if (eventHandler != null)
			{
				eventHandler(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode CopyFileAndroidToWindows(FileInfoExtend SumFileInfoInAndroid_From, FileInfoExtend SumFileInfoInWindows_To, CancellationToken token = default(CancellationToken))
		{
			ReturnCode returnCode = ReturnCode.Error;
			try
			{
				if (SumFileInfoInAndroid_From.Length > _main.GetFreeSpace(SumFileInfoInWindows_To))
				{
					throw new ExceptionWithCode(ReturnCode.NotEnoughFreeSpace);
				}
				EventHandler<ProgressInfoEventArgs> eventHandler = this.CopyFile_ProgressChanged;
				if (eventHandler != null)
				{
					eventHandler(this, new ProgressInfoEventArgs(SumFileInfoInAndroid_From.Name, 0L, 0L));
				}
				FileInfoExtend fileInfoExtend = (FileInfoExtend)SumFileInfoInWindows_To.Clone();
				fileInfoExtend.Name = ".tmp." + Utils.RandomHEX(6);
				fileInfoExtend.FullName = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name);
				FileInfoExtend sumFileInfoInAndroid_To = new FileInfoExtend
				{
					Name = fileInfoExtend.Name,
					FullName = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, fileInfoExtend.Name),
					Length = SumFileInfoInAndroid_From.Length
				};
				FcCopyEx fcCopyEx = new FcCopyEx();
				fcCopyEx.CopyFile_ProgressChanged += (object sender, ProgressInfoEventArgs progressInfo) =>
				{
					progressInfo.FileName = SumFileInfoInAndroid_From.Name;
					EventHandler<ProgressInfoEventArgs> eventHandler3 = this.CopyFile_ProgressChanged;
					if (eventHandler3 != null)
					{
						eventHandler3(sender, progressInfo);
					}
				};
				returnCode = fcCopyEx.CopyFileAndroidToAndroid(SumFileInfoInAndroid_From, sumFileInfoInAndroid_To, token);
				if (returnCode == ReturnCode.OK)
				{
					try
					{
						if (File.Exists(fileInfoExtend.FullName))
						{
							if (File.Exists(SumFileInfoInWindows_To.FullName))
							{
								File.Delete(SumFileInfoInWindows_To.FullName);
							}
							File.Move(fileInfoExtend.FullName, SumFileInfoInWindows_To.FullName);
						}
					}
					catch (Exception e)
					{
						returnCode = ReturnCode.Error;
						Logs.E(S.Action.MOVE, e);
					}
				}
				new FcFileEx(fileInfoExtend).Delete();
			}
			catch (ExceptionWithCode exceptionWithCode)
			{
				returnCode = exceptionWithCode.ErrorCode;
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.Copy, e2);
			}
			Logs.L_5(S.Action.COPY, SumFileInfoInAndroid_From.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler2 = this.CopyFile_WorkCompleted;
			if (eventHandler2 != null)
			{
				eventHandler2(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		private ReturnCode CopyFileAndroidToAndroid(FileInfoExtend SumFileInfoInAndroid_From, FileInfoExtend SumFileInfoInAndroid_To, CancellationToken token)
		{
			ReturnCode returnCode = ReturnCode.Error;
			if (Global.Refactoring)
			{
				Global.DDBlockSize = 64L;
			}
			Task<string> task = null;
			try
			{
				new FcFileEx(SumFileInfoInAndroid_To).Delete();
				EventHandler<ProgressInfoEventArgs> eventHandler = this.CopyFile_ProgressChanged;
				if (eventHandler != null)
				{
					eventHandler(this, new ProgressInfoEventArgs(SumFileInfoInAndroid_From.Name, 0L, 0L));
				}
				task = Task<string>.Factory.StartNew(() => new Adb(string.Format("shell \"/system/xbin/bstk/su 0 dd bs={0} if=\\\"{1}\\\" of=\\\"{2}\\\" \"", Global.DDBlockSize, SumFileInfoInAndroid_From.FullName, SumFileInfoInAndroid_To.FullName), Adb.Redirect.RedirectStandardOutput).Run(), token);
				while (!task.IsCompleted)
				{
					token.ThrowIfCancellationRequested();
					long fileSizeInAndroid = _main.GetFileSizeInAndroid(SumFileInfoInAndroid_To.FullName);
					ProgressInfoEventArgs e = new ProgressInfoEventArgs(SumFileInfoInAndroid_From.Name, fileSizeInAndroid, SumFileInfoInAndroid_From.Length);
					EventHandler<ProgressInfoEventArgs> eventHandler2 = this.CopyFile_ProgressChanged;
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
					if ((text.Contains("bytes transferred") | text.Contains("copied")) && text.Contains(SumFileInfoInAndroid_From.Length.ToString()))
					{
						new FcFileEx(SumFileInfoInAndroid_To).Chown(SumFileInfoInAndroid_To.Owner, SumFileInfoInAndroid_To.Group);
						new FcFileEx(SumFileInfoInAndroid_To).Chmod("664", false);
						returnCode = ReturnCode.OK;
						break;
					}
				}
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
			EventHandler<ReturnCodeEventArgs> eventHandler3 = this.CopyFile_WorkCompleted;
			if (eventHandler3 != null)
			{
				eventHandler3(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}
	}
}
