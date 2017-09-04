using System;
using System.IO;
using System.IO.Compression;

namespace bs
{
	public static class Zip
	{
		public static bool Decompress(FileInfo fileToDecompress, string outputFile)
		{
			try
			{
				using (FileStream stream = fileToDecompress.OpenRead())
				{
					string fullName = fileToDecompress.FullName;
					using (FileStream destination = File.Create(outputFile))
					{
						using (GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress))
						{
							gZipStream.CopyTo(destination);
						}
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch("Decompress", e);
				return false;
			}
			return true;
		}
	}
}
