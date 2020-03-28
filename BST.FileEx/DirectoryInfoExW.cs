using System.IO;
using System.Linq;
using Microsoft.VisualBasic.FileIO;

namespace FileEx
{
	public class DirectoryInfoExW : IFileDirInfoEx, IDirectoryInfoEx
	{
		private string path;

		public string Name => new DirectoryInfo(path).Name;

		public string FullName => new DirectoryInfo(path).FullName;

		public bool Exists => new DirectoryInfo(path).Exists;

		public DirectoryInfoExW(string path)
		{
			this.path = path;
		}

		public void Delete()
		{
			new DirectoryInfo(path).Delete(true);
		}

		public IFileInfoEx[] GetFiles()
		{
			return new DirectoryInfo(path).GetFiles().Select((FileInfo f) => new FileInfoExW(f.FullName)).ToArray();
		}

		public IDirectoryInfoEx[] GetDirectories()
		{
			return new DirectoryInfo(path).GetDirectories().Select((DirectoryInfo f) => new DirectoryInfoExW(f.FullName)).ToArray();
		}

		public void Create()
		{
			new DirectoryInfo(path).Create();
		}

		public void MoveTo(string destDirName)
		{
			new DirectoryInfo(path).MoveTo(destDirName);
		}

		public IListInfo GetHomeDir()
		{
			return new ListInfoW(Path.GetDirectoryName(path) ?? Path.GetPathRoot(path), "..", -1L);
		}

		public IListInfo[] GetListInfos()
		{
			return new DirectoryInfo(path).GetDirectories().Select((DirectoryInfo f) => new ListInfoW(f.FullName, f.Name, -1L)).Concat(new DirectoryInfo(path).GetFiles().Select((FileInfo f) => new ListInfoW(f.FullName, f.Name, f.Length)))
				.ToArray();
		}

		public int GetFilesCount(System.IO.SearchOption searchOption)
		{
			return new DirectoryInfo(path).GetFiles("*.*", searchOption).Length;
		}

		public void DeleteToRecycle()
		{
			FileSystem.DeleteDirectory(path, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
		}
	}
}
