using System;
using System.IO;

namespace bs
{
	public static class Logs
	{
		private class Log : LogBase
		{
			public Log(object action, object result, LogLevel logLevel)
			{
				base.action = action.ToString();
				base.result = result.ToString();
				base.logLevel = logLevel;
			}

			public Log(object action, object comment, object result, LogLevel logLevel)
			{
				base.action = action.ToString();
				base.comment = comment.ToString();
				base.result = result.ToString();
				base.logLevel = logLevel;
			}

			public Log(object action, object comment, object value, object result, LogLevel logLevel)
			{
				base.action = action.ToString();
				base.comment = comment.ToString();
				base.value = ((value == null) ? null : value.ToString());
				base.result = result.ToString();
				base.logLevel = logLevel;
			}

			public new void Write()
			{
				if (logLevel >= Global.LogLevelMessage)
				{
					WriteToQueueMessage();
				}
				if (logLevel >= Global.LogLevelCurrent)
				{
					WriteToQueue();
					WriteToFile(Path.Combine(P.DIR.Log, string.Format("{0}.{1}", DateTime.UtcNow.ToString("yyyyMMdd"), P.FILE.Logger)));
				}
			}
		}

		private class LogCatch : LogBase
		{
			public LogCatch(object action, Exception e)
			{
				base.action = action.ToString();
				result = e.Message;
			}

			public LogCatch(object action, object comment, Exception e)
			{
				base.action = action.ToString();
				base.comment = comment.ToString();
				result = e.Message;
			}

			public new void Write()
			{
				WriteToQueue();
				WriteToFile(Path.Combine(P.DIR.Log, string.Format("{0}.{1}", DateTime.UtcNow.ToString("yyyyMMdd"), P.FILE.LoggerCatch)));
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
