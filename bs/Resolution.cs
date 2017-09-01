using System;
using System.Collections.Generic;

namespace bs
{
	public class Resolution
	{
		public class XY
		{
			private int x;

			private int y;

			public int X
			{
				get
				{
					return x;
				}
				set
				{
					x = value;
				}
			}

			public int Y
			{
				get
				{
					return y;
				}
				set
				{
					y = value;
				}
			}

			public string XYDisplay
			{
				get
				{
					return string.Format("{0}x{1}", X, Y);
				}
			}

			public XY(int X, int Y)
			{
				x = X;
				y = Y;
			}

			public new string ToString()
			{
				return string.Format("{0}x{1}", X, Y);
			}
		}

		private int guestWidth;

		private int guestHeight;

		private int windowWidth;

		private int windowHeight;

		public int GuestWidth
		{
			get
			{
				return guestWidth;
			}
			set
			{
				guestWidth = value;
			}
		}

		public int GuestHeight
		{
			get
			{
				return guestHeight;
			}
			set
			{
				guestHeight = value;
			}
		}

		public static int DefaultGMWidth
		{
			get
			{
				int result = 0;
				int.TryParse(BsRegistry.Read(BsRegistry.DEFAULT_GM_WIDTH).ToString(), out result);
				return result;
			}
		}

		public static int DefaultGMHeight
		{
			get
			{
				int result = 0;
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

		public Resolution(int GuestWidth, int GuestHeight, int WindowWidth, int WindowHeight)
		{
			guestWidth = GuestWidth;
			guestHeight = GuestHeight;
			windowWidth = WindowWidth;
			windowHeight = WindowHeight;
		}

		public Resolution(int GuestWidth, int GuestHeight)
		{
			guestWidth = GuestWidth;
			guestHeight = GuestHeight;
		}

		public bool Write()
		{
			return BsRegistry.Write(BsRegistry.GUEST_WIDTH, guestWidth) & BsRegistry.Write(BsRegistry.GUEST_HEIGHT, guestHeight);
		}

		public Resolution Read()
		{
			Resolution resolution = new Resolution(0, 0);
			try
			{
				resolution.guestWidth = (int)BsRegistry.Read(BsRegistry.GUEST_WIDTH);
				resolution.guestHeight = (int)BsRegistry.Read(BsRegistry.GUEST_HEIGHT);
			}
			catch (Exception e)
			{
				new LogCatch("ResolutionRead", e).Write();
			}
			return resolution;
		}
	}
}
