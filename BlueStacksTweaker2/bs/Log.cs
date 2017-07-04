using System;
using System.IO;

namespace bs
{
	public class Log : LogBase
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
				WriteToFile(Path.Combine(P.DIR.LOG, string.Format("{0}.{1}", DateTime.UtcNow.ToString("yyyyMMdd"), P.FILE.LOGGER)));
			}
		}
	}
}
