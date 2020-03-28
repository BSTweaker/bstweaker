using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	public partial class LogExendControl : AnyVMBaseControl
	{
		private LogReader reader;

		private string localSettingsFolder;

		private AnyVMActions anyVMActions;

		public LogExendControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			localSettingsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BSTweaker");
			anyVMActions = MainEngine.Instance.AnyVMActions;
			if (anyVMCollection != null && anyVMActions != null)
			{
				reader = new LogReader(1000);
				lbLog.SelectionMode = SelectionMode.MultiExtended;
				lbLog.DataSource = reader.FilteredMessages;
				LogBase.Instance.MessageReceived += Log_MessageReceived;
				sbOpenTerminal.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				teFilter.TextChanged += TeFilter_TextChanged;
				lbLog.DrawItem += LbLog_DrawItem;
				lbLog.KeyDown += LbLog_KeyDown;
			}
		}

		private void LbLog_DrawItem(object sender, ListBoxDrawItemEventArgs e)
		{
			if (e.Item.ToString().ToUpper().Contains("CRITICAL"))
			{
				e.Appearance.ForeColor = Color.Red;
			}
		}

		private void LbLog_KeyDown(object sender, KeyEventArgs e)
		{
			if (!e.Control || e.KeyCode != Keys.C)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object item in (IEnumerable<object>)lbLog.SelectedItems)
			{
				stringBuilder.AppendLine(item.ToString());
			}
			if (stringBuilder.Length > 0)
			{
				Clipboard.SetText(stringBuilder.ToString());
			}
		}

		private void TeFilter_TextChanged(object sender, EventArgs e)
		{
			reader.SetFilter((sender as TextEdit).Text);
			lbLog.DataSource = reader.FilteredMessages;
		}

		private void Log_MessageReceived(object sender, EventArgsLogs e)
		{
			if (!(e.Level != "Info") || !(e.Level != "Warn") || !(e.Level != "Fatal"))
			{
				this.InvokeEx(() =>
				{
					reader.InsertMessage(e.Date.ToString() + ":" + e.Level + ":" + e.Message);
				});
			}
		}

		private void sbOpenShell_Click(object sender, EventArgs e)
		{
			anyVMActions.OpenShell(anyVMCollection.GetPrimaryVmName);
		}

		private void sbOpenLogFile_Click(object sender, EventArgs e)
		{
			string text = Path.Combine(localSettingsFolder, "Logs", DateTime.Today.ToString("yyyy-MM-dd") + ".txt");
			if (File.Exists(text))
			{
				Process.Start(text);
			}
			else
			{
				LogManager.GetCurrentClassLogger().Info("File not found");
			}
		}

		private void sbOpenLogFolder_Click(object sender, EventArgs e)
		{
			if (Directory.Exists(localSettingsFolder))
			{
				Process.Start(localSettingsFolder);
			}
		}

		private void sbSendRequest_Click(object sender, EventArgs e)
		{
			if (teHttpRequest.Text == "test")
			{
				MainEngine.Instance.BSTest.Test();
			}
			else
			{
				anyVMActions.SendRequest(anyVMCollection.GetPrimaryVmName, teHttpRequest.Text);
			}
		}
	}
}
