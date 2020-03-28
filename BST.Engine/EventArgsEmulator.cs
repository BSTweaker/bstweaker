using System;
using VirtualMachines;

namespace Engine
{
	public class EventArgsEmulator : EventArgs
	{
		public Emulator Emulator { get; private set; }

		public EventArgsEmulator(Emulator emulator)
		{
			Emulator = emulator;
		}
	}
}
