using System;
using System.Windows.Forms;

namespace BlueStacksTweaker5
{
	public static class ControlHelper
	{
		public static void InvokeEx(this Control control, Action action)
		{
			if (control.InvokeRequired)
			{
				if (control != null)
				{
					control.Invoke(action);
				}
			}
			else
			{
				action();
			}
		}
	}
}
