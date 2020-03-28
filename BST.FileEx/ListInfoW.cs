namespace FileEx
{
	public class ListInfoW : IListInfo
	{
		public string FullName { get; }

		public string Name { get; }

		public long Length { get; }

		public string Owner => null;

		public string Group => null;

		public string Attribute => null;

		public ListInfoW(string fullName, string name, long length)
		{
			FullName = fullName;
			Name = name;
			Length = length;
		}
	}
}
