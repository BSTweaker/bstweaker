using System.Diagnostics;
using System.Drawing;

namespace bs
{
	public class Actions
	{
		public static bool SendPress()
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell input press", Adb.Redirect.RedirectStandardOutput).Run());
			new Log("Send press", flag, LogLevel.L_0).Write();
			return flag;
		}

		public static bool SendRoll(int X = 0, int Y = 0)
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell input roll " + X.ToString() + " " + Y.ToString(), Adb.Redirect.RedirectStandardOutput).Run());
			new Log(string.Format("Send roll X:{0} Y:{1}", X, Y), flag, LogLevel.L_0).Write();
			return flag;
		}

		public static bool SendTap(int X = 0, int Y = 0, bool Invert = false)
		{
			int num = X;
			int num2 = Y;
			if (Invert)
			{
				num = Y;
				num2 = new Resolution().GuestWidth - X;
			}
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell input tap " + num.ToString() + " " + num2.ToString(), Adb.Redirect.RedirectStandardOutput).Run());
			new Log(string.Format("Send tap X:{0} Y:{1} Inv:{2}", num, num2, Invert), flag, LogLevel.L_0).Write();
			return flag;
		}

		public static bool SendText(string Text)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				string[] array = Text.Split(' ', '\t');
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					if (!(flag = string.IsNullOrEmpty(new Adb("shell input text \"" + text + "\"", Adb.Redirect.RedirectStandardOutput).Run())))
					{
						break;
					}
					if (i < array.Length - 1)
					{
						SendKey("SPACE", false);
					}
				}
			}
			new Log(string.Format("Send text:{0}", Text), flag, LogLevel.L_0).Write();
			stopwatch.Stop();
			return flag;
		}

		public static bool SendKey(string Keycode, bool CheckConnect = true)
		{
			bool flag = !CheckConnect || Adb.AdbConnected();
			if (flag)
			{
				flag = string.IsNullOrEmpty(new Adb("shell input keyevent " + Keycode, Adb.Redirect.RedirectStandardOutput).Run());
				if (Keycode != "SPACE")
				{
					new Log(string.Format("Send key:{0}", Keycode), flag, LogLevel.L_0).Write();
				}
			}
			return flag;
		}

		public static bool SendSwipe(string Direction, Point size, bool CheckConnect = true)
		{
			bool flag = !CheckConnect || Adb.AdbConnected();
			if (flag)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				switch (Direction)
				{
				case "LEFT":
					num = size.X - 1;
					num3 = 0;
					num2 = num4 = size.Y / 3;
					break;
				case "RIGHT":
					num = 0;
					num3 = size.X - 1;
					num2 = num4 = size.Y / 3;
					break;
				case "UP":
					num = num3 = size.X / 2;
					num2 = size.Y - 1;
					num4 = size.Y / 4;
					break;
				case "DOWN":
					num = num3 = size.X / 2;
					num2 = size.Y / 4;
					num4 = size.Y - 1;
					break;
				}
				flag = string.IsNullOrEmpty(new Adb(string.Format("shell input swipe {0} {1} {2} {3}", num, num2, num3, num4), Adb.Redirect.RedirectStandardOutput).Run());
			}
			new Log(string.Format("Send swipe:{0}", Direction), flag, LogLevel.L_0).Write();
			return flag;
		}
	}
}
