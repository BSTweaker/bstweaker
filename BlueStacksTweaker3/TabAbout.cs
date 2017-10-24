using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker3
{
	internal class TabAbout
	{
		private static MainForm main;

		public TabAbout(MainForm Main)
		{
			main = Main;
			main.tabPageAbout.Enter += TabPageAbout_Enter;
		}

		private void TabPageAbout_Enter(object sender, EventArgs e)
		{
			main.labelResultUpdate.Text = string.Empty;
		}

		internal void ButtonCheckUpd_Click(int Pause)
		{
			main.labelResultUpdate.Text = "Please wait ...";
			UniversalMethods.WorkerUpd(WorkerForButtonCheckUpd_DoWork, WorkerForButtonCheckUpd_RunWorkerCompleted, Pause);
		}

		private void WorkerForButtonCheckUpd_DoWork(object sender, DoWorkEventArgs e)
		{
			Thread.Sleep((int)e.Argument);
			string result = new Http(S.LINK.CHECK_UPDATE).Get(false);
			e.Result = result;
		}

		private void WorkerForButtonCheckUpd_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			string text = e.Result.ToString();
			string empty = string.Empty;
			string text2 = Assembly.GetExecutingAssembly().GetName().Version.ToString();
			if (!string.IsNullOrEmpty(text) && text.Contains("Latest version:"))
			{
				if (text.Split(':')[1] != text2)
				{
					FormNewVersion formNewVersion = new FormNewVersion();
					Label labelResultUpdate = main.labelResultUpdate;
					labelResultUpdate.Text = formNewVersion.labelNewVersion.Text = S.INFO.NEW_VERSION;
					formNewVersion.buttonGoTo.Text = main.buttonOpenFolderBS.Text;
					formNewVersion.buttonClose.Text = main.buttonClose.Text;
					formNewVersion.Text = "BSTweaker. " + S.INFO.NEW_VERSION;
					formNewVersion.ShowDialog();
					if (formNewVersion.DialogResult == DialogResult.OK)
					{
						Process.Start(S.LINK.GOOGLE);
					}
				}
				else
				{
					main.labelResultUpdate.Text = S.INFO.NO_UPDATES;
				}
			}
			else
			{
				main.labelResultUpdate.Text = S.INFO.NO_UPDATES;
			}
			BSTweakerReg.WriteLastCheckUpdate(DateTime.UtcNow);
		}
	}
}
