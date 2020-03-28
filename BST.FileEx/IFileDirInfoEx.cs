namespace FileEx
{
	public interface IFileDirInfoEx
	{
		string Name { get; }

		string FullName { get; }

		bool Exists { get; }

		void Create();

		void Delete();

		void DeleteToRecycle();

		void MoveTo(string destFileName);
	}
}
