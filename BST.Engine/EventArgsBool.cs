using System;

namespace Engine
{
	public class EventArgsBool : EventArgs
	{
		public bool Value { get; private set; }

		public EventArgsBool(bool value)
		{
			Value = value;
		}
	}
}
