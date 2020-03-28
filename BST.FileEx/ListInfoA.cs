namespace FileEx
{
	public class ListInfoA : IListInfo
	{
		public string FullName { get; }

		public string Name { get; }

		public long Length { get; }

		public string Owner { get; }

		public string Group { get; }

		public string Attribute { get; }

		public ListInfoA(string fullName, string name, long length, string owner, string group, string attribute)
		{
			FullName = fullName;
			Name = name;
			Length = length;
			Owner = owner;
			Group = group;
			Attribute = attribute;
		}
	}
}
