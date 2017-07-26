using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using bs;

namespace BlueStacksTweaker2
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

		internal void ButtonCheckUpd_Click(object sender, EventArgs e)
		{
			main.labelResultUpdate.Text = "Please wait ...";
			UniversalMethods.WorkerUniversal(WorkerForButtonCheckUpd_DoWork, WorkerForButtonCheckUpd_RunWorkerCompleted);
		}

		private void WorkerForButtonCheckUpd_DoWork(object sender, DoWorkEventArgs e)
		{
			string arg = (string)(e.Result = new Http(S.LINK.CHECK_UPDATE).Get());
			Console.WriteLine("answer {0}", arg);
		}

		private void WorkerForButtonCheckUpd_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			string text = e.Result.ToString();
			string empty = string.Empty;
			string text2 = Assembly.GetExecutingAssembly().GetName().Version.ToString();
			if (!string.IsNullOrEmpty(text) && text.Contains("Latest version:"))
			{
				empty = text.Split(':')[1];
				if (empty != text2)
				{
					main.labelResultUpdate.Text = string.Format("{0}: {1}", S.INFO.NEW_VERSION, empty);
					Process.Start(S.LINK.GOOGLE);
					return;
				}
			}
			main.labelResultUpdate.Text = S.INFO.NO_UPDATES;
		}
	}
}
