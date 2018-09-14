namespace bs
{
	public class Phone
	{
		public string Name { get; private set; }

		public string FullPath { get; private set; }

		public Phone(string Name, string FullPath)
		{
			this.Name = Name;
			this.FullPath = FullPath;
		}
	}
}
