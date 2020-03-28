using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace CustomControls
{
	public static class ImageExtensions
	{
		public static byte[] ToByteArray(this Image image, ImageFormat format)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				image.Save(memoryStream, format);
				return memoryStream.ToArray();
			}
		}

		public static Image ToImage(this byte[] byteArrayIn)
		{
			return Image.FromStream(new MemoryStream(byteArrayIn));
		}

		public static Bitmap ChangeColor(this Bitmap image, Color color)
		{
			return image.ChangeColor(color.R, color.G, color.B);
		}

		public static Bitmap ChangeColor(this Bitmap image, int r, int g, int b)
		{
			Bitmap bitmap = new Bitmap(image);
			for (int i = 0; i < bitmap.Width; i++)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					Color pixel = bitmap.GetPixel(i, j);
					if (pixel.A != 0)
					{
						Color color = Color.FromArgb(pixel.A, pixel.R + r, pixel.G + g, pixel.B + b);
						bitmap.SetPixel(i, j, color);
					}
				}
			}
			return bitmap;
		}
	}
}
