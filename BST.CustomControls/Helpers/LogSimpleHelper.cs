using DevExpress.XtraBars;
using Engine;

namespace CustomControls.Helpers
{
	public class LogSimpleHelper
	{
		private readonly BarItem barItem;

		public LogSimpleHelper(BarItem barItem)
		{
			this.barItem = barItem;
			LogBase.Instance.MessageReceived += Log_MessageReceived;
		}

		private void Log_MessageReceived(object sender, EventArgsLogs e)
		{
			if (!(e.Level != "Info"))
			{
				barItem.Caption = e.Date.ToString() + ":" + e.Message;
			}
		}
	}
}
