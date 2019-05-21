using System.Collections.Generic;
using System.IO;
using System.Linq;
using bs;
using Ionic.Zip;

namespace bs2
{
	public class Zip
	{
		public void ExtractDictionary(string sourceFile, string outputFolder, Dictionary<string, string> dict)
		{
			ZipFile zipFile = ZipFile.Read(sourceFile);
			zipFile.FlattenFoldersOnExtract = true;
			if (!Directory.Exists(outputFolder))
			{
				Directory.CreateDirectory(outputFolder);
			}
			foreach (ZipEntry item in zipFile.ToList())
			{
				if (dict.ContainsKey(Path.GetFileName(item.FileName)))
				{
					Logs.L_1("unzip", item.FileName, true);
					item.FileName = dict[Path.GetFileName(item.FileName)];
					item.Extract(outputFolder, ExtractExistingFileAction.OverwriteSilently);
				}
			}
			zipFile.Dispose();
		}
	}
}
