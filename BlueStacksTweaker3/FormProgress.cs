using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker3
{
	public partial class FormProgress : Form
	{
		public FormProgress()
		{
			InitializeComponent();
		}

		private void buttonFCCancelCopy_Click(object sender, EventArgs e)
		{
			if (Global.WorkerFC != null && Global.WorkerFC.IsBusy)
			{
				Global.WorkerFC.CancelAsync();
			}
			Global.Worker.CancelAsync();
		}
	}
}
