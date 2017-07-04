namespace bs
{
	public class Phone
	{
		private string name;

		private string fullPath;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public string FullPath
		{
			get
			{
				return fullPath;
			}
			set
			{
				fullPath = value;
			}
		}

		public Phone(string Name, string FullPath)
		{
			this.Name = Name;
			this.FullPath = FullPath;
		}
	}
}
