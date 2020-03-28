using System;
using Engine.Sub;

namespace Engine
{
	public class EventArgsAdbServerState : EventArgs
	{
		public AdbServerState AdbServerState { get; private set; }

		public EventArgsAdbServerState(AdbServerState adbServerState)
		{
			AdbServerState = adbServerState;
		}
	}
}
