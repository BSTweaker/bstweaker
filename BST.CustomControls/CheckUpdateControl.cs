using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;

namespace CustomControls
{
	public partial class CheckUpdateControl : XtraUserControl, INotifyPropertyChanged
	{
		private string actualVersion;

		private string currentVersion;

		private bool linkEnabled;

		public string CurrentVersion
		{
			private get
			{
				return currentVersion;
			}
			set
			{
				currentVersion = value;
				CheckTime(null, null);
			}
		}

		public string ActualVersion
		{
			get
			{
				return actualVersion;
			}
			private set
			{
				actualVersion = value;
				OnPropertyChanged("ActualVersion");
			}
		}

		public bool LinkEnabled
		{
			get
			{
				return linkEnabled;
			}
			private set
			{
				linkEnabled = value;
				OnPropertyChanged("LinkEnabled");
			}
		}

		public event EventHandler VersionChecker;

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnVersionChecker()
		{
			this.VersionChecker?.Invoke(this, EventArgs.Empty);
		}

		private void OnPropertyChanged([CallerMemberName] string name = null)
		{
			this.InvokeEx(() =>
			{
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
			});
		}

		public CheckUpdateControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		private void OnLoad(object sender, EventArgs e)
		{
			hyperlcCheckUpdate.DataBindings.Add("Text", this, "ActualVersion", false, DataSourceUpdateMode.OnPropertyChanged);
			hyperlcCheckUpdate.DataBindings.Add("Enabled", this, "LinkEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
			hyperlcCheckUpdate.HyperlinkClick += HyperlcCheckUpdate_HyperlinkClick;
			rGroupUpdate.SelectedIndexChanged += RGroupUpdate_SelectedIndexChanged;
		}

		private void RGroupUpdate_SelectedIndexChanged(object sender, EventArgs e)
		{
			Settings.Instance.CheckUpdateIndex = (sender as RadioGroup).SelectedIndex;
		}

		private void CheckTime(object sender, EventArgs e)
		{
			if (Settings.Instance.CheckUpdateIndex == 3)
			{
				return;
			}
			TimeSpan timeSpan = DateTime.Now - Settings.Instance.LastCheckUpdate;
			switch (Settings.Instance.CheckUpdateIndex)
			{
			case 0:
				if (timeSpan.TotalDays >= 1.0)
				{
					sbCheckUpdate_Click(sender, e);
				}
				break;
			default:
				if (timeSpan.TotalDays >= 7.0)
				{
					sbCheckUpdate_Click(sender, e);
				}
				break;
			case 2:
				if (timeSpan.TotalDays >= 30.0)
				{
					sbCheckUpdate_Click(sender, e);
				}
				break;
			}
		}

		private void HyperlcCheckUpdate_HyperlinkClick(object sender, HyperlinkClickEventArgs e)
		{
			new CheckUpdate().OpenSite();
		}

		private async void sbCheckUpdate_Click(object sender, EventArgs e)
		{
			sbCheckUpdate.Enabled = false;
			await Task.Factory.StartNew(() =>
			{
				if (new CheckUpdate().GetVersion(out var version))
				{
					string text = version.Substring(0, version.LastIndexOf('.'));
					ActualVersion = LanguageHelper.GetStaticText("Static.ActualVersion") + ": " + text;
					LinkEnabled = text != CurrentVersion;
				}
				else
				{
					ActualVersion = LanguageHelper.GetStaticText("Static.ThereIsNoUpdate");
					LinkEnabled = false;
				}
			});
			Settings.Instance.LastCheckUpdate = DateTime.Now;
			Settings.Instance.Save();
			sbCheckUpdate.Enabled = true;
			if (LinkEnabled)
			{
				OnVersionChecker();
			}
		}
	}
}
