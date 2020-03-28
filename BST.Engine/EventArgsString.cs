using System;

namespace Engine
{
	public class EventArgsString : EventArgs
	{
		public string Value { get; private set; }

		public EventArgsString(string value)
		{
			Value = value;
		}
	}
}
