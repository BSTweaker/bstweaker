using System;

namespace Engine
{
	public class EventArgsParamsString : EventArgs
	{
		public string[] Value { get; private set; }

		public EventArgsParamsString(params string[] value)
		{
			Value = value;
		}
	}
}
