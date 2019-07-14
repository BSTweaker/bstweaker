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
				if (Global.Instance.WorkerFC != null && Global.Instance.WorkerFC.IsBusy)
				{
					Global.Instance.WorkerFC.CancelAsync();
				}
				if (Global.Instance.Worker != null && Global.Instance.Worker.IsBusy)
				{
					Global.Instance.Worker.CancelAsync();
				}
				if (Global.Instance.TokenSource != null)
				{
					Global.Instance.TokenSource.Cancel();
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
