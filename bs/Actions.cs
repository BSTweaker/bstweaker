using System.Drawing;
using System.Text.RegularExpressions;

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

		public static bool SendTap(int X = 0, int Y = 0)
		{
			int num = X;
			int num2 = Y;
			int num3 = Orientation();
			bool flag = num3 == 1 || num3 == 3;
			if (flag)
			{
				num = Y;
				num2 = Global.X - X;
			}
			bool flag2 = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell input tap " + num.ToString() + " " + num2.ToString(), Adb.Redirect.RedirectStandardOutput).Run());
			new Log(string.Format("Send tap X:{0} Y:{1} Inv:{2}", num, num2, flag), flag2, LogLevel.L_0).Write();
			return flag2;
		}

		public static int Orientation()
		{
			int result = 0;
			if (Adb.AdbConnected())
			{
				string input = new Adb("shell \"dumpsys input | grep 'SurfaceOrientation' | awk '{ print $2 }'\"", Adb.Redirect.RedirectStandardOutput).Run();
				input = Regex.Replace(input, "[^\\d]", "", RegexOptions.Compiled);
				if (input.Length > 1)
				{
					input = input.Substring(0, 1);
				}
				int.TryParse(input, out result);
			}
			return result;
		}

		public static bool SendText(string Text)
		{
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

		public static bool SendSwipe(string Direction, bool CheckConnect = true)
		{
			Point point = new Point
			{
				X = Global.X,
				Y = Global.Y
			};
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
					num = (int)((double)point.X * 0.8);
					num3 = 0;
					num2 = num4 = point.Y / 8;
					break;
				case "RIGHT":
					num = 0;
					num3 = (int)((double)point.X * 0.8);
					num2 = num4 = point.Y / 3;
					break;
				case "UP":
					num = num3 = point.X / 2;
					num2 = (int)((double)point.Y * 0.8);
					num4 = (int)((double)point.Y * 0.2);
					break;
				case "DOWN":
					num = num3 = point.X / 2;
					num2 = (int)((double)point.Y * 0.2);
					num4 = (int)((double)point.Y * 0.8);
					break;
				}
				flag = string.IsNullOrEmpty(new Adb(string.Format("shell input swipe {0} {1} {2} {3}", num, num2, num3, num4), Adb.Redirect.RedirectStandardOutput).Run());
			}
			new Log(string.Format("Send swipe:{0}", Direction), flag, LogLevel.L_0).Write();
			return flag;
		}
	}
}
