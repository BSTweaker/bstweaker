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

		public event EventHandler<ProgressInfoFreeSpaceEventArgs> ZeroAdd_ProgressChanged;

		public event EventHandler<ProgressInfoTotalEventArgs> CopyFile_A_ProgressTotalChanged;

		public event EventHandler<ProgressInfoEventArgs> CopyFile_A_ProgressChanged;

		public event EventHandler<ReturnCodeEventArgs> CopyFile_A_WorkCompleted;

		public event EventHandler<ReturnCodeEventArgs> CopyDirectory_A_WorkCompleted;

		public FcCopyEx_Android(FileInfoEx_Android from, CancellationToken token)
		{
			FileCommander.Instance.CreateTmp();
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
				FileCommander.Instance.CleanTmp();
				FileInfoEx_Android fileInfoEx_Android = _from;
				List<string> subFolders = _from.GetSubFolders();
				int result = 1;
				int num = 0;
				int.TryParse(new Adb("shell \"" + Global.su0 + " find \\\"" + _from.FullName + "\\\" -type f | wc -l \"", Adb.Redirect.RedirectStandardOutput).Run(), out result);
				foreach (string item in subFolders)
				{
					_token.ThrowIfCancellationRequested();
					string text = ((item.Length > fileInfoEx_Android.Name.Length) ? item.Substring(fileInfoEx_Android.Name.Length + 1) : "");
					string text2 = Path.Combine(to.FullName, text.Replace("/", "\\"));
					string folder = string.Format("{0}/{1}", _from.FullName, text.Replace("//", "/"));
					Directory.CreateDirectory(text2);
					foreach (FileInfoEx_Android item2 in FcPanel.Instance.GetListDirectoryAndFileAndroid(folder))
					{
						_token.ThrowIfCancellationRequested();
						FileInfoEx_Android fileInfoEx_Android2 = item2;
						if (item2.Type == FileInfoEx_FolderFile_Enums.Folder)
						{
							continue;
						}
						string fullName = Path.Combine(text2, Usefull.CleanFileName(item2.Name));
						FileInfoEx_Windows to2 = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.File, fullName)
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
				if (_from.Length > FileCommander.Instance.GetFreeSpace(FileInfoEx_WindowsAndroid_Enums.Windows, to.GetPathRoot()))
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
				FileInfoEx_Android to2 = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, fullPath)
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
			Task<string> task = null;
			try
			{
				to.Delete();
				EventHandler<ProgressInfoEventArgs> eventHandler = this.CopyFile_A_ProgressChanged;
				if (eventHandler != null)
				{
					eventHandler(this, new ProgressInfoEventArgs(_from.Name, 0L, 0L));
				}
				task = Task<string>.Factory.StartNew(() => new Adb(string.Format("shell \"{0} dd bs={1} if=\\\"{2}\\\" of=\\\"{3}\\\" \"", Global.su0, Global.Instance.DDBlockSize, _from.FullName, to.FullName), Adb.Redirect.Both).Run(), _token);
				while (!task.IsCompleted)
				{
					_token.ThrowIfCancellationRequested();
					if (this.CopyFile_A_ProgressChanged != null)
					{
						long fileSizeInAndroid = FileCommander.Instance.GetFileSizeInAndroid(to.FullName);
						ProgressInfoEventArgs e = new ProgressInfoEventArgs(_from.Name, fileSizeInAndroid, _from.Length);
						this.CopyFile_A_ProgressChanged(this, e);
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
				new Adb("shell \"" + Global.su0 + " kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
				new Adb("shell \"" + Global.su0 + " kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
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
			EventHandler<ReturnCodeEventArgs> eventHandler2 = this.CopyFile_A_WorkCompleted;
			if (eventHandler2 != null)
			{
				eventHandler2(this, new ReturnCodeEventArgs(returnCode));
			}
			return returnCode;
		}

		public ReturnCode ZeroAdd(string partition, CancellationToken token)
		{
			ReturnCode result = ReturnCode.Error;
			if (partition == "/system")
			{
				FileCommander.Instance.RemountSystem();
			}
			FileCommander.Instance.CreateFolderBS(partition + "/Tmp");
			long totalSpace = FileCommander.Instance.GetTotalSpace(false, partition);
			int countOfIteration = (int)(totalSpace / (20 * Global.Instance.DDBlockSize));
			Logs.L_3(S.Action.COMPRESS, "Iteration count for " + partition, countOfIteration);
			Task<ReturnCode> task = null;
			string answer;
			try
			{
				task = new Task<ReturnCode>(() =>
				{
					for (int i = 0; i <= countOfIteration; i++)
					{
						string arg = partition + "/Tmp/zero_" + i + "_" + Utils.RandomHEX(4);
						string arguments = string.Format("shell \"{0} dd count=20 bs={1} if=/dev/zero of={2} \"", Global.su0, Global.Instance.DDBlockSize, arg);
						answer = new Adb(arguments, Adb.Redirect.Both).Run();
						if (answer.Contains("No space"))
						{
							result = ReturnCode.OK;
							break;
						}
						if (token.IsCancellationRequested)
						{
							break;
						}
					}
					return result;
				});
				task.Start();
				while (!task.IsCompleted)
				{
					token.ThrowIfCancellationRequested();
					if (this.ZeroAdd_ProgressChanged != null)
					{
						ProgressInfoFreeSpaceEventArgs e = new ProgressInfoFreeSpaceEventArgs(FileCommander.Instance.GetFreeSpace(FileInfoEx_WindowsAndroid_Enums.Android, partition), totalSpace);
						this.ZeroAdd_ProgressChanged(this, e);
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
			}
			catch (OperationCanceledException)
			{
				if (task != null)
				{
					task.Wait();
					TaskStatus status = task.Status;
				}
				result = ReturnCode.Cancelled;
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.COMPRESS, e2);
			}
			answer = new Adb("shell \"" + Global.su0 + " kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			answer = new Adb("shell \"" + Global.su0 + " kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			return result;
		}
	}
}
