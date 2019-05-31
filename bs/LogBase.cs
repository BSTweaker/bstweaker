using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace bs
{
	public abstract class LogBase
	{
		public static bool Log_ToFile;

		protected object action;

		protected object comment;

		protected object value;

		protected object result;

		protected LogLevel logLevel;

		private static readonly object thisLockStandartEvent = new object();

		private static readonly object thisLockImportantEvent = new object();

		private static readonly object thisLockToFileEvent = new object();

		public static event EventHandler<LogEventArgs> LogEvent_Standart;

		public static event EventHandler<LogEventArgs> LogEvent_Important;

		internal LogBase()
		{
		}

		public abstract void Write();

		protected void SendStandartEvent()
		{
			lock (thisLockStandartEvent)
			{
				EventHandler<LogEventArgs> logEvent_Standart = LogBase.LogEvent_Standart;
				if (logEvent_Standart != null)
				{
					logEvent_Standart(this, new LogEventArgs(ToString()));
				}
			}
		}

		protected void SendImportantEvent()
		{
			lock (thisLockImportantEvent)
			{
				EventHandler<LogEventArgs> logEvent_Important = LogBase.LogEvent_Important;
				if (logEvent_Important != null)
				{
					logEvent_Important(this, new LogEventArgs((result != null) ? result.ToString() : ""));
				}
			}
		}

		protected void WriteToFile(string outputFile)
		{
			if (!Log_ToFile)
			{
				return;
			}
			lock (thisLockToFileEvent)
			{
				try
				{
					Directory.CreateDirectory(P.DIR.Log);
					using (StreamWriter streamWriter = new StreamWriter(new FileStream(outputFile, FileMode.Append, FileAccess.Write)))
					{
						if (this != null)
						{
							streamWriter.WriteLine(ToString());
						}
					}
				}
				catch
				{
				}
			}
		}

		public sealed override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.UtcNow).Append(":");
			if (Task.CurrentId.HasValue)
			{
				stringBuilder.Append(Task.CurrentId).Append(":");
			}
			if (action != null)
			{
				stringBuilder.Append(action).Append(":");
			}
			if (comment != null)
			{
				stringBuilder.Append(comment).Append(":");
			}
			if (value != null)
			{
				stringBuilder.Append(value).Append(":");
			}
			stringBuilder.Append(result);
			if (!string.IsNullOrEmpty(Global.Instance.anr))
			{
				stringBuilder.Replace(Global.Instance.anr, "");
			}
			return stringBuilder.ToString();
		}
	}
}
