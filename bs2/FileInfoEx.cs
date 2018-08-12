namespace bs2
{
	public abstract class FileInfoEx : IFileInfoExBoth
	{
		public abstract string Name { get; }

		public string FullName { get; set; }

		public long Length { get; set; }

		public string SLength
		{
			get
			{
				if (Type == FileInfoEx_TypeEnums.File)
				{
					return Length.ToString("#,0");
				}
				return "Folder";
			}
		}

		public FileInfoEx Parent { get; set; }

		public FileInfoEx_TypeEnums Type { get; protected set; }

		public abstract void Delete();

		public abstract string GetPathRoot();
	}
}
