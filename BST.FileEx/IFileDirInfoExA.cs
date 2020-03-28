namespace FileEx
{
	public interface IFileDirInfoExA
	{
		int Owner { get; }

		int Group { get; }

		void Chmod(string mode);

		void Chown(string owner, string group);

		void Chown(int uid, int guid);
	}
}
