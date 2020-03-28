using System;

namespace Engine
{
	public class EventArgsInt : EventArgs
	{
		public int Value { get; private set; }

		public EventArgsInt(int value)
		{
			Value = value;
		}
	}
}
