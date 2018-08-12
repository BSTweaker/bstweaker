using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker5
{
	public partial class FormProgress : Form
	{
		public FormProgress()
		{
			InitializeComponent();
			base.ControlBox = false;
		}

		private void buttonFCCancelCopy_Click(object sender, EventArgs e)
		{
			try
			{
				if (Global.WorkerFC != null && Global.WorkerFC.IsBusy)
				{
					Global.WorkerFC.CancelAsync();
				}
				if (Global.Worker != null && Global.Worker.IsBusy)
				{
					Global.Worker.CancelAsync();
				}
				if (Global.tokenSource != null)
				{
					Global.tokenSource.Cancel();
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.CancelTask, e2);
			}
		}

		private void panelInfo_Paint(object sender, PaintEventArgs e)
		{
		}
	}
}
