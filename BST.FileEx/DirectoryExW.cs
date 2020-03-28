using System;
using System.IO;
using NLog;

namespace FileEx
{
	public static class DirectoryExW
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		public static void CreateDirectory(string path)
		{
			Directory.CreateDirectory(path);
		}

		public static bool TryToDelete(string path, bool recursive)
		{
			try
			{
				if (Directory.Exists(path))
				{
					Directory.Delete(path, recursive);
				}
				return true;
			}
			catch (Exception value)
			{
				log.Error(value);
				return false;
			}
		}
	}
}
