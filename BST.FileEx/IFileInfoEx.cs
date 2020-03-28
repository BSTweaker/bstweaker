using System.Threading;

namespace FileEx
{
	public interface IFileInfoEx : IFileDirInfoEx
	{
		string DirectoryName { get; }

		long Length { get; }

		void Open();

		bool CreateHardLink(string destFileName);

		bool CreateSymbolicLink(string destFileName);

		void CopyTo(string destFileName);

		void CopyTo(string destFileName, CancellationToken token);
	}
}
