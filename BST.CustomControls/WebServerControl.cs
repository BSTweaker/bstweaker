using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;

namespace CustomControls
{
	public partial class WebServerControl : XtraUserControl, INotifyPropertyChanged
	{
		private string linkTitle;

		private bool linkEnabled;

		private WebServer anyVMWebServer;

		public string LinkTitle
		{
			get
			{
				return linkTitle;
			}
			private set
			{
				linkTitle = value;
				OnPropertyChanged("LinkTitle");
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

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPropertyChanged([CallerMemberName] string name = null)
		{
			this.InvokeEx(() =>
			{
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
			});
		}

		public WebServerControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		private void OnLoad(object sender, EventArgs e)
		{
			anyVMWebServer = MainEngine.Instance.AnyVMWebServer;
			if (anyVMWebServer != null)
			{
				hyperlcWebServer.DataBindings.Add("Text", this, "LinkTitle", false, DataSourceUpdateMode.OnPropertyChanged);
				hyperlcWebServer.DataBindings.Add("Enabled", this, "LinkEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				hyperlcWebServer.HyperlinkClick += HyperlcWebServer_HyperlinkClick;
			}
		}

		private void HyperlcWebServer_HyperlinkClick(object sender, HyperlinkClickEventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				Process.Start(LinkTitle + "?apiKey=" + Settings.Instance.ApiKey + "&command=&param1=&param2=");
			});
		}

		private async void sbStartWebServer(object sender, EventArgs e)
		{
			sbWebServerStart.Enabled = false;
			await Task.Factory.StartNew(() =>
			{
				anyVMWebServer.RunAll(Settings.Instance.ApiKey, Settings.Instance.ApiAddress, Settings.Instance.ApiPort);
				LinkTitle = anyVMWebServer.LinkTitle;
				LinkEnabled = anyVMWebServer.IsRunning;
				LinkEnabled = true;
			});
			sbWebServerStart.Enabled = true;
		}

		private void hyperlcWebServer_HyperlinkClick_1(object sender, HyperlinkClickEventArgs e)
		{
		}
	}
}
