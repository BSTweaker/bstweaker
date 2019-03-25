using System;
using System.Collections.Generic;

namespace bs
{
	public class Resolution
	{
		public class XY
		{
			public int X { get; set; }

			public int Y { get; set; }

			public string XYDisplay
			{
				get
				{
					return ToString();
				}
			}

			public XY(int X, int Y)
			{
				this.X = X;
				this.Y = Y;
			}

			public new string ToString()
			{
				return string.Format("{0}x{1}", X, Y);
			}
		}

		public int GuestWidth { get; set; }

		public int GuestHeight { get; set; }

		public static int DefaultGMWidth
		{
			get
			{
				int result;
				int.TryParse(BsRegistry.Read(BsRegistry.DEFAULT_GM_WIDTH).ToString(), out result);
				return result;
			}
		}

		public static int DefaultGMHeight
		{
			get
			{
				int result;
				int.TryParse(BsRegistry.Read(BsRegistry.DEFAULT_GM_HEIGHT).ToString(), out result);
				return result;
			}
		}

		public static List<XY> ResolutionList(bool Guest)
		{
			List<XY> list = new List<XY>();
			if (Guest)
			{
				list.AddRange(new List<XY>
				{
					new XY(1280, 720),
					new XY(1366, 768),
					new XY(1600, 900),
					new XY(1920, 1080),
					new XY(2560, 1440)
				});
			}
			else
			{
				list.AddRange(new List<XY>
				{
					new XY(1280, 720),
					new XY(1366, 768),
					new XY(1600, 900),
					new XY(1920, 1080),
					new XY(2560, 1440),
					new XY(DefaultGMWidth, DefaultGMHeight)
				});
			}
			return list;
		}

		public Resolution()
		{
		}

		public Resolution(int GuestWidth, int GuestHeight)
		{
			this.GuestWidth = GuestWidth;
			this.GuestHeight = GuestHeight;
		}

		public bool Write()
		{
			return BsRegistry.Write(BsRegistry.GUEST_WIDTH, GuestWidth) & BsRegistry.Write(BsRegistry.GUEST_HEIGHT, GuestHeight);
		}

		public Resolution Read()
		{
			Resolution resolution = new Resolution(0, 0);
			try
			{
				resolution.GuestWidth = (int)BsRegistry.Read(BsRegistry.GUEST_WIDTH);
				resolution.GuestHeight = (int)BsRegistry.Read(BsRegistry.GUEST_HEIGHT);
			}
			catch (Exception e)
			{
				Logs.E("ResolutionRead", e);
			}
			return resolution;
		}
	}
}
