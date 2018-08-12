namespace bs2
{
	public interface IFileInfoExAndroid : IFileInfoExBoth
	{
		void Chown(string owner, string group, bool recursive);

		void Chmod(string mode, bool recursive, bool dontSetExecute);

		void RenameTo(string newFullName);
	}
}
