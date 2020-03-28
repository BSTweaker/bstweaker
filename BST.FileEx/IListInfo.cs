namespace FileEx
{
	public interface IListInfo
	{
		string FullName { get; }

		string Name { get; }

		long Length { get; }

		string Owner { get; }

		string Group { get; }

		string Attribute { get; }
	}
}
