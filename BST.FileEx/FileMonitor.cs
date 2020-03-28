using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Helpers;
using NLog;
using VirtualMachines;

namespace FileEx
{
	public class FileMonitor
	{
		private Logger log = LogManager.GetCurrentClassLogger();

		private int percent;

		private IAnyVMMainInfoPath infoPath;

		private SharedFolders? optimalSFKey;

		private int stage = 1;

		private int Percent
		{
			get
			{
				return percent;
			}
			set
			{
				if (value != 100)
				{
					percent = value;
					log.Debug("Percent:{0}", percent);
					OnProgressChanged(this, new EventArgsProgress(percent));
				}
			}
		}

		public event EventHandler<EventArgsProgress> ProgressChanged;

		private void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public FileMonitor()
		{
		}

		public FileMonitor(IAnyVMMainInfoPath mainInfoPath)
		{
			infoPath = mainInfoPath;
		}

		public void Copy(IFileInfoEx sourceFileInfoEx, IFileInfoEx destFileInfoEx, CancellationToken token)
		{
			if (sourceFileInfoEx is FileInfoExW fileInfoExWFrom && destFileInfoEx is FileInfoExW fileInfoExWTo)
			{
				CopyInternal(fileInfoExWFrom, fileInfoExWTo, token);
				return;
			}
			if (sourceFileInfoEx is FileInfoExW fileInfoExWFrom2 && destFileInfoEx is FileInfoExA fileInfoExATo)
			{
				CopyInternal(fileInfoExWFrom2, fileInfoExATo, token);
				return;
			}
			if (sourceFileInfoEx is FileInfoExA fileInfoExAFrom && destFileInfoEx is FileInfoExW fileInfoExWTo2)
			{
				CopyInternal(fileInfoExAFrom, fileInfoExWTo2, token);
				return;
			}
			if (sourceFileInfoEx is FileInfoExA fileInfoExAFrom2 && destFileInfoEx is FileInfoExA fileInfoExATo2)
			{
				CopyInternal(fileInfoExAFrom2, fileInfoExATo2, token);
				return;
			}
			throw new InvalidDataException();
		}

		private void CopyMain(IFileInfoEx sourceFileInfoEx, IFileInfoEx destFileInfoEx, CancellationToken token)
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			Monitoring(sourceFileInfoEx, destFileInfoEx, cancellationTokenSource).Start();
			try
			{
				sourceFileInfoEx.CopyTo(destFileInfoEx.FullName, token);
			}
			finally
			{
				cancellationTokenSource.Cancel();
			}
		}

		private void CopyInternal(FileInfoExW fileInfoExWFrom, FileInfoExW fileInfoExWTo, CancellationToken token)
		{
			CopyMain(fileInfoExWFrom, fileInfoExWTo, token);
		}

		private void CopyInternal(FileInfoExA fileInfoExAFrom, FileInfoExA fileInfoExATo, CancellationToken token)
		{
			if (fileInfoExAFrom.Actions.Host == fileInfoExATo.Actions.Host)
			{
				CopyMain(fileInfoExAFrom, fileInfoExATo, token);
				return;
			}
			string text = ".tmp.bst." + Utils.RandomHEX(8);
			SharedFolders key = (optimalSFKey.HasValue ? optimalSFKey.Value : GetOptimalSharedFolderWindows(Path.GetPathRoot(fileInfoExAFrom.FullName)));
			string sharedFolderAndroid = infoPath.GetSharedFolderAndroid(key);
			FileInfoExA fileInfoExA = new FileInfoExA(PathExA.Combine(sharedFolderAndroid, text), fileInfoExATo.Actions);
			try
			{
				stage = 0;
				CopyMain(fileInfoExAFrom, fileInfoExA, token);
				stage = 1;
				if (!token.IsCancellationRequested)
				{
					CopyMain(fileInfoExA, fileInfoExATo, token);
				}
			}
			finally
			{
				fileInfoExA.Delete();
			}
		}

		private void CopyInternal(FileInfoExA fileInfoExAFrom, FileInfoExW fileInfoExWTo, CancellationToken token)
		{
			string text = ".tmp.bst." + Utils.RandomHEX(8);
			SharedFolders key = (optimalSFKey.HasValue ? optimalSFKey.Value : GetOptimalSharedFolderWindows(Path.GetPathRoot(fileInfoExWTo.FullName)));
			FileInfoExW fileInfoExW = new FileInfoExW(Path.Combine(infoPath.GetSharedFolderWindows(key), text));
			FileInfoExA destFileInfoEx = new FileInfoExA(PathExA.Combine(infoPath.GetSharedFolderAndroid(key), text), fileInfoExAFrom.Actions);
			bool flag = Path.GetPathRoot(fileInfoExW.FullName) != Path.GetPathRoot(fileInfoExWTo.FullName);
			stage = ((!flag) ? 1 : 0);
			try
			{
				CopyMain(fileInfoExAFrom, destFileInfoEx, token);
				stage = 1;
				if (!token.IsCancellationRequested)
				{
					if (flag)
					{
						CopyMain(fileInfoExW, fileInfoExWTo, token);
						return;
					}
					FileExW.TryToDelete(fileInfoExWTo.FullName);
					fileInfoExW.MoveTo(fileInfoExWTo.FullName);
				}
			}
			finally
			{
				FileExW.TryToDelete(fileInfoExW.FullName);
			}
		}

		private void CopyInternal(FileInfoExW fileInfoExWFrom, FileInfoExA fileInfoExATo, CancellationToken token)
		{
			string text = ".tmp.bst." + Utils.RandomHEX(8);
			SharedFolders key = (optimalSFKey.HasValue ? optimalSFKey.Value : GetOptimalSharedFolderWindows(Path.GetPathRoot(fileInfoExWFrom.FullName)));
			FileInfoExW fileInfoExW = new FileInfoExW(Path.Combine(infoPath.GetSharedFolderWindows(key), text));
			FileInfoExA sourceFileInfoEx = new FileInfoExA(PathExA.Combine(infoPath.GetSharedFolderAndroid(key), text), fileInfoExATo.Actions);
			bool flag = Path.GetPathRoot(fileInfoExWFrom.FullName) != Path.GetPathRoot(fileInfoExW.FullName);
			try
			{
				if (flag)
				{
					stage = 0;
					CopyMain(fileInfoExWFrom, fileInfoExW, token);
				}
				else
				{
					fileInfoExWFrom.CreateHardLink(fileInfoExW.FullName);
				}
				stage = 1;
				if (!token.IsCancellationRequested)
				{
					CopyMain(sourceFileInfoEx, fileInfoExATo, token);
				}
			}
			finally
			{
				FileExW.TryToDelete(fileInfoExW.FullName);
			}
		}

		private Task Monitoring(IFileInfoEx sourceFileInfoEx, IFileInfoEx destFileInfoEx, CancellationTokenSource cts)
		{
			return new Task(() =>
			{
				long num = sourceFileInfoEx.Length;
				if (num == 0L)
				{
					num = 1L;
				}
				while (!cts.Token.IsCancellationRequested)
				{
					Percent = (int)(destFileInfoEx.Length * 50 / num + 50 * stage);
					cts.Token.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(100.0));
				}
				cts.Dispose();
			}, cts.Token);
		}

		private SharedFolders GetOptimalSharedFolderWindows(string rootPath)
		{
			foreach (SharedFolders value in Enum.GetValues(typeof(SharedFolders)))
			{
				if (!string.IsNullOrEmpty(infoPath.GetSharedFolderWindows(value)) && rootPath == Path.GetPathRoot(infoPath.GetSharedFolderWindows(value)))
				{
					optimalSFKey = value;
					break;
				}
			}
			if (!optimalSFKey.HasValue)
			{
				foreach (SharedFolders value2 in Enum.GetValues(typeof(SharedFolders)))
				{
					if (!string.IsNullOrEmpty(infoPath.GetSharedFolderWindows(value2)))
					{
						optimalSFKey = value2;
						break;
					}
				}
			}
			return optimalSFKey.Value;
		}
	}
}
