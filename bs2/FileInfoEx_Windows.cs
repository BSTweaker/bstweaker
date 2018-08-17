using System.IO;

namespace bs2
{
	public class FileInfoEx_Windows : FileInfoEx, IFileInfoEx
	{
		public override string Name
		{
			get
			{
				if (base.Type == FileInfoEx_FolderFile_Enums.File)
				{
					return Path.GetFileName(base.FullName);
				}
				return new DirectoryInfo(base.FullName).Name;
			}
		}

		public FileInfoEx_Windows(FileInfoEx_FolderFile_Enums type, string fullName)
		{
			base.Type = type;
			base.FullName = fullName;
		}

		public override void Delete()
		{
			try
			{
				if (base.Type == FileInfoEx_FolderFile_Enums.Folder)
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
