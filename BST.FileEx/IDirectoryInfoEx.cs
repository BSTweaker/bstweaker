using System.IO;

namespace FileEx
{
	public interface IDirectoryInfoEx : IFileDirInfoEx
	{
		IFileInfoEx[] GetFiles();

		IDirectoryInfoEx[] GetDirectories();

		IListInfo GetHomeDir();

		IListInfo[] GetListInfos();

		int GetFilesCount(SearchOption searchOption);
	}
}
