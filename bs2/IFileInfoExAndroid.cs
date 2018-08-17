using System.Collections.Generic;

namespace bs2
{
	internal interface IFileInfoExAndroid : IFileInfoEx
	{
		bool IsExist { get; }

		bool IsNotExist { get; }

		void Chown(string owner, string group, bool recursive);

		void Chmod(string mode, bool recursive, bool dontSetExecute);

		void RenameTo(string newFullName);

		List<string> GetSubFolders();
	}
}
