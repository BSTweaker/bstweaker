using System;
using System.IO;

namespace bs
{
	public class LogCatch : LogBase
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
			WriteToFile(Path.Combine(P.DIR.LOG, string.Format("{0}.{1}", DateTime.UtcNow.ToString("yyyyMMdd"), P.FILE.LOGGER_CATCH)));
		}
	}
}
