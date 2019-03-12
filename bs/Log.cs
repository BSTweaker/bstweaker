using System;
using System.IO;

namespace bs
{
	internal class Log : LogBase
	{
		public Log(object action, object result, LogLevel logLevel)
		{
			base.action = action;
			base.result = result;
			base.logLevel = logLevel;
		}

		public Log(object action, object comment, object result, LogLevel logLevel)
		{
			base.action = action;
			base.comment = comment;
			base.result = result;
			base.logLevel = logLevel;
		}

		public Log(object action, object comment, object value, object result, LogLevel logLevel)
		{
			base.action = action;
			base.comment = comment;
			base.value = value;
			base.result = result;
			base.logLevel = logLevel;
		}

		public override void Write()
		{
			if (logLevel >= Global.Instance.LogLevelMessage)
			{
				SendImportantEvent();
			}
			if (logLevel >= Global.Instance.LogLevelCurrent)
			{
				SendStandartEvent();
				WriteToFile(Path.Combine(P.DIR.Log, string.Format("{0}.{1}", DateTime.UtcNow.ToString("yyyyMMdd"), P.FILE.Logger)));
			}
		}
	}
}
