using System.IO;

namespace bs2
{
	public class FileInfoEx_Windows : FileInfoEx, IFileInfoExBoth
	{
		public override string Name
		{
			get
			{
				if (base.Type == FileInfoEx_TypeEnums.File)
				{
					return Path.GetFileName(base.FullName);
				}
				return new DirectoryInfo(base.FullName).Name;
			}
		}

		public FileInfoEx_Windows(FileInfoEx_TypeEnums type, string fullName)
		{
			base.Type = type;
			base.FullName = fullName;
		}

		public override void Delete()
		{
			try
			{
				if (base.Type == FileInfoEx_TypeEnums.Folder)
				{
					if (Directory.Exists(base.FullName))
					{
						Directory.Delete(base.FullName, true);
					}
				}
				else if (File.Exists(base.FullName))
				{
					File.Delete(base.FullName);
				}
			}
			catch
			{
			}
		}

		public override string GetPathRoot()
		{
			return Path.GetPathRoot(base.FullName);
		}
	}
}
