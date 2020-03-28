using System;

namespace Engine
{
	public class LogBase
	{
		private static Lazy<LogBase> _lazy = new Lazy<LogBase>(() => new LogBase());

		public static LogBase Instance => _lazy.Value;

		public event EventHandler<EventArgsLogs> MessageReceived;

		private void OnMessageReceived(object sender, EventArgsLogs e)
		{
			this.MessageReceived?.Invoke(sender, e);
		}

		private LogBase()
		{
		}

		public static void LogMethod(string date, string level, string message)
		{
			DateTime.TryParse(date, out var result);
			Instance.OnMessageReceived("nlog", new EventArgsLogs(result, level, message));
		}
	}
}
