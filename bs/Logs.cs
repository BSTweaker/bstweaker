using System;

namespace bs
{
	public class Logs
	{
		public static void D(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			if (Global.Instance.Debug)
			{
				Go(LogLevel.L_3, action, obj1, obj2, obj3);
			}
		}

		public static void L_00(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			Go(LogLevel.L_00, action, obj1, obj2, obj3);
		}

		public static void L_0(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			Go(LogLevel.L_0, action, obj1, obj2, obj3);
		}

		public static void L_1(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			Go(LogLevel.L_1, action, obj1, obj2, obj3);
		}

		public static void L_2(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			Go(LogLevel.L_2, action, obj1, obj2, obj3);
		}

		public static void L_3(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			Go(LogLevel.L_3, action, obj1, obj2, obj3);
		}

		public static void L_4(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			Go(LogLevel.L_4, action, obj1, obj2, obj3);
		}

		public static void L_5(object action, object obj1, object obj2 = null, object obj3 = null)
		{
			Go(LogLevel.L_5, action, obj1, obj2, obj3);
		}

		public static void E(object action, object obj1, Exception e)
		{
			new LogCatch(action, obj1, e).Write();
		}

		public static void E(object action, Exception e)
		{
			new LogCatch(action, e).Write();
		}

		private static void Go(LogLevel logLevel, object action, object obj1, object obj2 = null, object obj3 = null)
		{
			if (obj3 != null)
			{
				new Log(action, obj1, obj2, obj3, logLevel).Write();
			}
			else if (obj2 != null)
			{
				new Log(action, obj1, obj2, logLevel).Write();
			}
			else if (obj1 != null)
			{
				new Log(action, obj1, logLevel).Write();
			}
		}
	}
}
