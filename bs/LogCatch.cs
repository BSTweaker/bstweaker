using System;
using System.IO;

namespace bs
{
	internal class LogCatch : LogBase
	{
		public LogCatch(object action, Exception e)
		{
			base.action = action;
			result = e.Message;
		}

		public LogCatch(object action, object comment, Exception e)
		{
			base.action = action;
			base.comment = comment;
			result = e.Message;
		}

		public override void Write()
		{
			SendStandartEvent();
			WriteToFile(Path.Combine(P.DIR.Log, string.Format("{0}.{1}", DateTime.UtcNow.ToString("yyyyMMdd"), P.FILE.LoggerCatch)));
		}
	}
}
