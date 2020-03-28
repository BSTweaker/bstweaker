using System;
using System.IO;
using Helpers;
using NLog;

namespace FileEx
{
	public static class FileExW
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		public static bool Exists(string path)
		{
			return File.Exists(path);
		}

		public static void Delete(string path)
		{
			File.Delete(path);
		}

		public static void Copy(string sourceFileName, string destFileName)
		{
			File.Copy(sourceFileName, destFileName);
			File.SetAttributes(destFileName, FileAttributes.Normal);
		}

		public static void Create(string path)
		{
			File.Create(path)?.Dispose();
		}

		public static void Move(string sourceFileName, string destFileName)
		{
			File.Move(sourceFileName, destFileName);
		}

		public static bool TryToDelete(string path)
		{
			try
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				return true;
			}
			catch (Exception value)
			{
				log.Error(value);
				return false;
			}
		}

		public static bool CreateHardLink(string sourceFileName, string destFileName)
		{
			return NativeMethods.CreateHardLink(destFileName, sourceFileName);
		}
	}
}
