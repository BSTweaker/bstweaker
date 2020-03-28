using System;
using System.Resources;
using System.Windows.Forms;
using CustomControls;
using NLog;

namespace BlueStacksTweaker
{
	public static class ControlHelper
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		public static void LanguageTranslator(this Control control, ResXResourceSet set)
		{
			CustomControls.ControlHelper.LanguageTranslator(control, set);
		}

		public static void InvokeEx(this Control control, Action action)
		{
			try
			{
				if (control != null && action != null && control.InvokeRequired)
				{
					control.Invoke(action);
				}
				else
				{
					action();
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
