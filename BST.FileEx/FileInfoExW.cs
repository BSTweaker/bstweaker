using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Microsoft.VisualBasic.FileIO;
using NLog;

namespace FileEx
{
	public class FileInfoExW : IFileDirInfoEx, IFileInfoEx
	{
		private const int BLOCK_SIZE_DEFAULT = 16777216;

		private readonly string fileName;

		private Logger log = LogManager.GetCurrentClassLogger();

		public long Length
		{
			get
			{
				FileInfo fileInfo = new FileInfo(fileName);
				if (!fileInfo.Exists)
				{
					return 0L;
				}
				return fileInfo.Length;
			}
		}

		public bool Exists => new FileInfo(fileName).Exists;

		public string DirectoryName => new FileInfo(fileName).DirectoryName;

		public string FullName => new FileInfo(fileName).FullName;

		public string Name => new FileInfo(fileName).Name;

		public FileInfoExW(string fileName)
		{
			this.fileName = fileName;
		}

		public void Open()
		{
			Process.Start(fileName);
		}

		public void Create()
		{
			new FileInfo(fileName).Create();
		}

		public void Delete()
		{
			new FileInfo(fileName).Delete();
		}

		public void MoveTo(string destFileName)
		{
			new FileInfo(fileName).MoveTo(destFileName);
		}

		public void CopyTo(string destFileName)
		{
			using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
			{
				using (FileStream destination = new FileStream(destFileName, FileMode.Create, FileAccess.Write))
				{
					fileStream.CopyTo(destination);
				}
			}
			File.SetAttributes(destFileName, FileAttributes.Normal);
		}

		public void CopyTo(string destFileName, CancellationToken token)
		{
			using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
			{
				using (FileStream destination = new FileStream(destFileName, FileMode.Create, FileAccess.Write))
				{
					fileStream.CopyToAsync(destination).Wait(token);
				}
			}
			File.SetAttributes(destFileName, FileAttributes.Normal);
		}

		public bool CreateHardLink(string destFileName)
		{
			return FileExW.CreateHardLink(fileName, destFileName);
		}

		public bool CreateSymbolicLink(string destFileName)
		{
			throw new NotImplementedException();
		}

		public void DeleteToRecycle()
		{
			FileSystem.DeleteFile(fileName, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
		}
	}
}
