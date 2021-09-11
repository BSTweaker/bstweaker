using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ionic.Zip;

namespace Helpers
{
	public class Zip
	{
		public void ExtractDictionary(string sourceFile, string outputFolder, Dictionary<string, string> dict)
		{
			ZipFile zipFile = ZipFile.Read(sourceFile);
			zipFile.FlattenFoldersOnExtract = true;
			Directory.CreateDirectory(outputFolder);
			foreach (ZipEntry item in zipFile.ToList())
			{
				if (dict.ContainsKey(Path.GetFileName(item.FileName)))
				{
					item.FileName = dict[Path.GetFileName(item.FileName)];
					item.Extract(outputFolder, ExtractExistingFileAction.OverwriteSilently);
				}
			}
			zipFile.Dispose();
		}

		public void Extract(string sourceFile, string outputFolder)
		{
			ZipFile zipFile = ZipFile.Read(sourceFile);
			zipFile.FlattenFoldersOnExtract = false;
			Directory.CreateDirectory(outputFolder);
			foreach (ZipEntry item in zipFile.ToList())
			{
				item.Extract(outputFolder, ExtractExistingFileAction.OverwriteSilently);
			}
			zipFile.Dispose();
		}
	}
}
