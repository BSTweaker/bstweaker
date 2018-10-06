using System.Collections.Generic;

namespace bs2
{
	internal interface IFileInfoExAndroid : IFileInfoEx
	{
		void Chown(string owner, string group, bool recursive);

		void Chmod(string mode, bool recursive, bool dontSetExecute);

		void RenameTo(string newFullName);

		List<string> GetSubFolders();
	}
}
