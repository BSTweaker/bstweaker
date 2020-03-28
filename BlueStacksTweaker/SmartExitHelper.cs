using System;
using System.Windows.Forms;
using Engine;

namespace BlueStacksTweaker
{
	internal class SmartExitHelper
	{
		internal void Instance_EmulatorChanged(object sender, EventArgsEmulator e)
		{
			RestartMeSmartly();
		}

		private void RestartMeSmartly()
		{
			Application.ApplicationExit += BeforeExiting;
			Application.Exit();
		}

		private void BeforeExiting(object sender, EventArgs args)
		{
			Application.Restart();
		}
	}
}
