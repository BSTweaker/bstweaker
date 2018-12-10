using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Threading;
using bs;

namespace bs2
{
	public class GZip
	{
		public event EventHandler<ProgressInfoEventArgs> ProgressChanged;

		public event EventHandler<VdiEventArgs> WorkCompleted;

		public bool DecompressVdi(VdiEnum vdi, FileInfo fileToDecompress, string outputFile, CancellationToken token)
		{
			bool result = false;
			try
			{
				using (FileStream stream = fileToDecompress.OpenRead())
				{
					string fullName = fileToDecompress.FullName;
					using (FileStream fileStream = File.Create(outputFile))
					{
						using (GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress))
						{
							byte[] buffer = new byte[4096];
							Stopwatch stopwatch = new Stopwatch();
							stopwatch.Start();
							long num = 0L;
							while (gZipStream.Read(buffer, 0, 4096) > 0 && !token.IsCancellationRequested)
							{
								fileStream.Write(buffer, 0, 4096);
								if (stopwatch.ElapsedMilliseconds - num > 50)
								{
									num = stopwatch.ElapsedMilliseconds;
									this.ProgressChanged(this, new ProgressInfoEventArgs(vdi.ToString(), fileStream.Position, 0L));
								}
							}
							stopwatch.Stop();
							this.ProgressChanged(this, new ProgressInfoEventArgs(vdi.ToString(), fileStream.Position, 0L));
							if (!token.IsCancellationRequested)
							{
								result = true;
							}
						}
					}
				}
			}
			catch (Exception e)
			{
				Logs.E("Decompress", e);
			}
			EventHandler<VdiEventArgs> eventHandler = this.WorkCompleted;
			if (eventHandler != null)
			{
				eventHandler(this, new VdiEventArgs(result, vdi));
			}
			return result;
		}
	}
}
