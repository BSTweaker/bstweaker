using System;
using System.IO;
using System.Threading;
using bs;

namespace bs2
{
	public class FcCopyEx_Windows : IFcCopyEx
	{
		private FileInfoEx_Windows _from;

		private CancellationToken _token;

		public event EventHandler<ProgressInfoTotalEventArgs> CopyFile_W_ProgressTotalChanged;

		public event EventHandler<ProgressInfoEventArgs> CopyFile_W_ProgressChanged;

		public event EventHandler<ReturnCodeEventArgs> CopyFile_W_WorkCompleted;

		public event EventHandler<ReturnCodeEventArgs> CopyDirectory_W_WorkCompleted;

		public FcCopyEx_Windows(FileInfoEx_Windows from, CancellationToken token)
		{
			FileCommander.Instance.CreateTmp();
			_from = from;
			_token = token;
		}

		public ReturnCode CopyFileToWindowsTo(FileInfoEx_Windows to)
		{
			throw new NotImplementedException();
		}

		public ReturnCode CopyDirectoryToAndroidTo(FileInfoEx_Android to)
		{
			ReturnCode returnCode = ReturnCode.OK;
			try
			{
				FileCommander.Instance.CleanTmp();
				DirectoryInfo directoryInfo = new DirectoryInfo(_from.FullName);
				string fullName = to.FullName;
				if (FileCommander.Instance.CreateFolderBS(fullName).Contains("Read-only"))
				{
					throw new ExceptionWithCode(ReturnCode.Read_Only_Filesystem);
				}
				DirectoryInfo[] directories = directoryInfo.GetDirectories("*", SearchOption.AllDirectories);
				foreach (DirectoryInfo directoryInfo2 in directories)
				{
					_token.ThrowIfCancellationRequested();
					string fullFolderName = string.Format("{0}/{1}", fullName, directoryInfo2.FullName.Replace(directoryInfo.FullName, "")).Replace("\\", "/").Replace("//", "/");
					if (FileCommander.Instance.CreateFolderBS(fullFolderName).Contains("Read-only"))
					{
						throw new ExceptionWithCode(ReturnCode.Read_Only_Filesystem);
					}
				}
				to.Chown(to.Owner, to.Group, true);
				FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
				int totalFilesCount = files.Length;
				int num = 0;
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					_token.ThrowIfCancellationRequested();
					FileInfoEx_Windows obj = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.File, fileInfo.FullName)
					{
						FullName = fileInfo.FullName,
						Length = fileInfo.Length
					};
					string fullPath = string.Format("{0}/{1}/{2}", fullName, Path.GetDirectoryName(fileInfo.FullName).Replace(directoryInfo.FullName, ""), fileInfo.Name).Replace("\\", "/").Replace("//", "/");
					FileInfoEx_Android to2 = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, fullPath, to.Owner, to.Group);
					FcCopyEx_Windows fcCopyEx_Windows = new FcCopyEx_Windows(obj, _token);
					fcCopyEx_Windows.CopyFile_W_ProgressChanged += (object sender, ProgressInfoEventArgs progressInfo) =>
					{
						progressInfo.FileName = _from.Name;
						EventHandler<ProgressInfoEventArgs> eventHandler3 = this.CopyFile_W_ProgressChanged;
						if (eventHandler3 != null)
						{
							eventHandler3(sender, progressInfo);
						}
					};
					returnCode = fcCopyEx_Windows.CopyFileToAndroidTo(to2);
					EventHandler<ProgressInfoTotalEventArgs> eventHandler = this.CopyFile_W_ProgressTotalChanged;
					if (eventHandler != null)
					{
						eventHandler(this, new ProgressInfoTotalEventArgs(++num, totalFilesCount));
					}
					if (returnCode != ReturnCode.OK)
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
			Logs.L_5(S.Action.COPY, _from.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler2 = this.CopyDirectory_W_WorkCompleted;
			if (eventHandler2 != null)
			{
				eventHandler2(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode CopyFileToAndroidTo(FileInfoEx_Android to)
		{
			ReturnCode returnCode = ReturnCode.OK;
			if (_from.Length != FileCommander.Instance.GetFileSizeInAndroid(to.FullName))
			{
				returnCode = ReturnCode.Error;
				EventHandler<ProgressInfoEventArgs> eventHandler = this.CopyFile_W_ProgressChanged;
				if (eventHandler != null)
				{
					eventHandler(this, new ProgressInfoEventArgs(_from.Name, 0L, 0L));
				}
				FileInfoEx_Windows fileInfoEx_Windows = new FileInfoEx_Windows(_from.Type, _from.FullName);
				string text = ".tmp." + Utils.RandomHEX(6);
				fileInfoEx_Windows.FullName = Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp, text);
				string fullPath = string.Format("{0}/{1}/{2}", P.DIR.ANDROID_DIR.BstSharedFolder, P.DIR.Tweaker.Tmp, text);
				FileInfoEx_Android fileInfoEx_Android = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, fullPath)
				{
					Length = _from.Length
				};
				try
				{
					if (_from.Length > FileCommander.Instance.GetFreeSpace(FileInfoEx_WindowsAndroid_Enums.Android, to.GetPathRoot()))
					{
						throw new ExceptionWithCode(ReturnCode.Not_Enough_Free_Space);
					}
					try
					{
						using (new FileStream(_from.FullName, FileMode.Open, FileAccess.Read))
						{
						}
					}
					catch
					{
						throw new ExceptionWithCode(ReturnCode.Can_Not_Read);
					}
					if (!NativeMethods.CreateHardLink(fileInfoEx_Windows.FullName, _from.FullName) | !File.Exists(fileInfoEx_Windows.FullName))
					{
						throw new ExceptionWithCode(ReturnCode.Link_Error);
					}
					FcCopyEx_Android fcCopyEx_Android = new FcCopyEx_Android(fileInfoEx_Android, _token);
					if (this.CopyFile_W_ProgressChanged != null)
					{
						fcCopyEx_Android.CopyFile_A_ProgressChanged += (object sender, ProgressInfoEventArgs progressInfo) =>
						{
							progressInfo.FileName = _from.Name;
							EventHandler<ProgressInfoEventArgs> eventHandler3 = this.CopyFile_W_ProgressChanged;
							if (eventHandler3 != null)
							{
								eventHandler3(sender, progressInfo);
							}
						};
					}
					returnCode = fcCopyEx_Android.CopyFileToAndroidTo(to);
				}
				catch (ExceptionWithCode exceptionWithCode)
				{
					returnCode = exceptionWithCode.ErrorCode;
				}
				catch (Exception e)
				{
					Logs.E(S.Action.Copy, e);
				}
				fileInfoEx_Windows.Delete();
			}
			Logs.L_5(S.Action.COPY, _from.Name, returnCode, returnCode == ReturnCode.OK);
			EventHandler<ReturnCodeEventArgs> eventHandler2 = this.CopyFile_W_WorkCompleted;
			if (eventHandler2 != null)
			{
				eventHandler2(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode CopyDirectoryToWindowsTo(FileInfoEx_Windows to)
		{
			throw new NotImplementedException();
		}
	}
}
