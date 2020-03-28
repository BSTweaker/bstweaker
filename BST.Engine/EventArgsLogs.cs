using System;

namespace Engine
{
	public class EventArgsLogs : EventArgs
	{
		public DateTime Date { get; set; }

		public string Level { get; set; }

		public string Message { get; set; }

		public EventArgsLogs(DateTime date, string level, string message)
		{
			Date = date;
			Level = level;
			Message = message;
		}
	}
}
