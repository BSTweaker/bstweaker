using FileEx;

namespace FileManager
{
	public class FileManagerDataSet
	{
		private readonly object _syncObject = new object();

		private string fullName;

		private string name;

		private long length;

		private string owner;

		private string group;

		private string attribute;

		public string FullName
		{
			get
			{
				return fullName;
			}
			internal set
			{
				lock (_syncObject)
				{
					fullName = value;
				}
			}
		}

		public string Name
		{
			get
			{
				return name;
			}
			internal set
			{
				lock (_syncObject)
				{
					name = value;
				}
			}
		}

		public long Length => length;

		public string Owner => owner;

		public string Group => group;

		public string Attribute => attribute;

		internal FileManagerDataSet(IListInfo info)
		{
			fullName = info.FullName;
			name = info.Name;
			length = info.Length;
			owner = info.Owner;
			group = info.Group;
			attribute = info.Attribute;
		}
	}
}
