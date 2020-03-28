using System;
using System.IO;
using System.Linq;
using System.Threading;
using Engine;
using FileEx;
using Helpers;
using NLog;

namespace FileManager
{
	public class FileManagerEngineCopy
	{
		private FileMonitor fm;

		private string currentFile;

		private int? owner;

		private int? group;

		private int currentIndex;

		private int totalCount;

		private bool overwriteExist = true;

		private Logger log = LogManager.GetCurrentClassLogger();

		public bool OverwriteExist
		{
			get
			{
				return overwriteExist;
			}
			set
			{
				overwriteExist = value;
			}
		}

		public event EventHandler<EventArgsTotalFileProgress> TotalProgressChanged;

		private void OnTotalProgressChanged(object sender, EventArgsTotalFileProgress e)
		{
			this.TotalProgressChanged?.Invoke(sender, e);
		}

		public FileManagerEngineCopy()
		{
			fm = new FileMonitor(MainEngine.Instance.AnyVMMainInfoPath.InfoPath);
			fm.ProgressChanged += Fm_ProgressChanged;
		}

		private void Fm_ProgressChanged(object sender, Helpers.EventArgsProgress e)
		{
			OnTotalProgressChanged(sender, new EventArgsTotalFileProgress(e.Percent, currentFile, currentIndex, totalCount));
		}

		private int GetOwner(DirectoryInfoExA dir)
		{
			if (!owner.HasValue)
			{
				owner = dir.Owner;
			}
			return owner.GetValueOrDefault();
		}

		private int GetGroup(DirectoryInfoExA dir)
		{
			if (!group.HasValue)
			{
				group = dir.Group;
			}
			return group.GetValueOrDefault();
		}

		public void Copy(IFileDirInfoEx[] fileDirInfoEx, IDirectoryInfoEx dirTo, CancellationToken token)
		{
			if (fileDirInfoEx == null || fileDirInfoEx.Length == 0 || token.IsCancellationRequested)
			{
				return;
			}
			try
			{
				foreach (IFileDirInfoEx fileDirInfoEx2 in fileDirInfoEx)
				{
					if (fileDirInfoEx2 is IDirectoryInfoEx directoryInfoEx)
					{
						DirectoryInfoExA dirFromA = directoryInfoEx as DirectoryInfoExA;
						IFileDirInfoEx[] fileDirInfoEx3 = ((dirFromA == null) ? directoryInfoEx.GetListInfos().Select((IListInfo d) => (d.Length != -1) ? ((IFileDirInfoEx)new FileInfoExW(d.FullName)) : ((IFileDirInfoEx)new DirectoryInfoExW(d.FullName))).ToArray() : dirFromA.GetListInfos().Select((IListInfo d) => (d.Length != -1) ? ((IFileDirInfoEx)new FileInfoExA(d.FullName, dirFromA.Actions)) : ((IFileDirInfoEx)new DirectoryInfoExA(d.FullName, dirFromA.Actions))).ToArray());
						IDirectoryInfoEx directoryInfoEx2;
						if (dirTo is DirectoryInfoExA directoryInfoExA)
						{
							owner = null;
							group = null;
							directoryInfoEx2 = new DirectoryInfoExA(PathExA.Combine(dirTo.FullName, directoryInfoEx.Name), directoryInfoExA.Actions);
							if (!directoryInfoEx2.Exists)
							{
								directoryInfoEx2.Create();
								((IFileDirInfoExA)directoryInfoEx2).Chown(GetOwner(directoryInfoExA), GetGroup(directoryInfoExA));
								((IFileDirInfoExA)directoryInfoEx2).Chmod("771");
							}
						}
						else
						{
							directoryInfoEx2 = new DirectoryInfoExW(Path.Combine(dirTo.FullName, Utils.CleanFileName(directoryInfoEx.Name)));
							directoryInfoEx2.Create();
						}
						Copy(fileDirInfoEx3, directoryInfoEx2, token);
					}
					if (fileDirInfoEx2 is IFileInfoEx fileInfoEx)
					{
						currentFile = fileInfoEx.FullName;
						OnTotalProgressChanged(this, new EventArgsTotalFileProgress(0, fileInfoEx.FullName, currentIndex, totalCount));
						if (dirTo is DirectoryInfoExA directoryInfoExA2)
						{
							IFileInfoEx fileInfoEx2 = new FileInfoExA(PathExA.Combine(dirTo.FullName, fileInfoEx.Name), directoryInfoExA2.Actions);
							if (OverwriteExist || fileInfoEx.Length != fileInfoEx2.Length)
							{
								fm.Copy(fileInfoEx, fileInfoEx2, token);
								((IFileDirInfoExA)fileInfoEx2).Chown(GetOwner(directoryInfoExA2), GetGroup(directoryInfoExA2));
								((IFileDirInfoExA)fileInfoEx2).Chmod("664");
							}
						}
						else
						{
							IFileInfoEx fileInfoEx2 = new FileInfoExW(Path.Combine(dirTo.FullName, Utils.CleanFileName(fileInfoEx.Name)));
							if (OverwriteExist || fileInfoEx.Length != fileInfoEx2.Length)
							{
								fm.Copy(fileInfoEx, fileInfoEx2, token);
							}
						}
						currentIndex++;
						OnTotalProgressChanged(this, new EventArgsTotalFileProgress(100, fileInfoEx.FullName, currentIndex, totalCount));
						log.Info("File.Copy {0}:{1}. {2}/{3}", fileInfoEx.Name, true, currentIndex, totalCount);
					}
					if (token.IsCancellationRequested)
					{
						break;
					}
				}
			}
			catch (Exception value)
			{
				log.Info("File.Copy {0}:{1}", currentFile, false);
				log.Error(value);
			}
		}

		internal void SetTotalCount(int totalCount)
		{
			currentIndex = 0;
			this.totalCount = totalCount;
			OnTotalProgressChanged(this, new EventArgsTotalFileProgress(0, currentFile, currentIndex, totalCount));
			log.Info("File.Copy start. Count:{0}", totalCount);
		}
	}
}
