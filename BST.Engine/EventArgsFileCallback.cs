using System;

namespace Engine
{
	public class EventArgsFileCallback : EventArgs
	{
		public Action ActionStop { get; }

		public EventArgsFileCallback(Action actionStop)
		{
			ActionStop = actionStop;
		}
	}
}
