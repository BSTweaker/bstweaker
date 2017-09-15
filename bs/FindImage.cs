using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace bs
{
	public class FindImage
	{
		public int X { get; set; }

		public int Y { get; set; }

		public Rectangle Rect { get; set; }

		public bool IsFound { get; set; }

		public FindImage()
		{
			X = 0;
			Y = 0;
			Rect = default(Rectangle);
			IsFound = false;
		}

		private unsafe static Rectangle searchBitmap(Bitmap smallBmp, Bitmap bigBmp, double tolerance, long MaxSearchTime)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			BitmapData bitmapData = smallBmp.LockBits(new Rectangle(0, 0, smallBmp.Width, smallBmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
			BitmapData bitmapData2 = bigBmp.LockBits(new Rectangle(0, 0, bigBmp.Width, bigBmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
			int stride = bitmapData.Stride;
			int stride2 = bitmapData2.Stride;
			int width = bigBmp.Width;
			int num = bigBmp.Height - smallBmp.Height + 1;
			int num2 = smallBmp.Width * 3;
			int height = smallBmp.Height;
			Rectangle empty = Rectangle.Empty;
			int num3 = Convert.ToInt32(255.0 * tolerance);
			byte* ptr = (byte*)(void*)bitmapData.Scan0;
			byte* ptr2 = (byte*)(void*)bitmapData2.Scan0;
			int width2 = smallBmp.Width;
			int num4 = stride2 - bigBmp.Width * 3;
			bool flag = true;
			for (int i = 0; i < num; i++)
			{
				if (stopwatch.ElapsedMilliseconds >= MaxSearchTime)
				{
					break;
				}
				for (int j = 0; j < width; j++)
				{
					byte* ptr3 = ptr2;
					byte* ptr4 = ptr;
					for (int k = 0; k < height; k++)
					{
						int num5 = 0;
						flag = true;
						for (num5 = 0; num5 < num2; num5++)
						{
							int num6 = *ptr2 - num3;
							if (*ptr2 + num3 < *ptr || num6 > *ptr)
							{
								flag = false;
								break;
							}
							ptr2++;
							ptr++;
						}
						if (!flag)
						{
							break;
						}
						ptr = ptr4;
						ptr2 = ptr3;
						ptr += stride * (1 + k);
						ptr2 += stride2 * (1 + k);
					}
					if (flag)
					{
						empty.X = j;
						empty.Y = i;
						empty.Width = smallBmp.Width;
						empty.Height = smallBmp.Height;
						break;
					}
					ptr2 = ptr3;
					ptr = ptr4;
					ptr2 += 3;
				}
				if (flag)
				{
					break;
				}
				ptr2 += num4;
			}
			bigBmp.UnlockBits(bitmapData2);
			smallBmp.UnlockBits(bitmapData);
			stopwatch.Stop();
			new Log("Search Time", stopwatch.ElapsedMilliseconds + "ms", LogLevel.L_0).Write();
			return empty;
		}

		public FindImage Find(string fileNameSmallBmp, double tolerance = 0.0, long MaxSearchTime = 10000L)
		{
			try
			{
				if (File.Exists(Path.Combine(P.DIR.Images, fileNameSmallBmp)) && File.Exists(Path.Combine(P.DIR.NoSync, P.FILE.Screenshot)))
				{
					FileStream fileStream = new FileStream(Path.Combine(P.DIR.Images, fileNameSmallBmp), FileMode.Open, FileAccess.Read);
					Bitmap smallBmp = new Bitmap(Image.FromStream(fileStream));
					fileStream.Close();
					FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.NoSync, P.FILE.Screenshot), FileMode.Open, FileAccess.Read);
					Bitmap bigBmp = new Bitmap(Image.FromStream(fileStream2));
					fileStream2.Close();
					Rectangle rect = searchBitmap(smallBmp, bigBmp, tolerance, MaxSearchTime);
					if ((rect.X != 0) | (rect.Y != 0))
					{
						X = rect.X + rect.Width / 2;
						Y = rect.Y + rect.Height / 2;
						X *= 4;
						IsFound = true;
						Rect = rect;
					}
					new Log("Find Result", fileNameSmallBmp + (IsFound ? " is found" : " is not found"), IsFound, LogLevel.L_0).Write();
				}
				else
				{
					new Log("Find Err", P.FILE.Screenshot + " or " + fileNameSmallBmp + " not found", LogLevel.L_0).Write();
				}
			}
			catch (Exception e)
			{
				new LogCatch("FindImage", e).Write();
			}
			return this;
		}
	}
}
