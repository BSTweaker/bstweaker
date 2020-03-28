using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using Engine.Sub;
using NLog;

namespace CustomControls
{
	public partial class AnyVMInfoControl : XtraUserControl
	{
		private AnyVMMainInfo info;

		private AnyVMInfoPath infoPath;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public AnyVMInfoControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		private void OnLoad(object sender, EventArgs e)
		{
			infoPath = MainEngine.Instance.AnyVMInfoPath;
			info = MainEngine.Instance.AnyVMMainInfo;
			if (infoPath != null && info != null)
			{
				infoPath.IsPrimaryChanged += AnyVMCollection_IsPrimaryChanged;
				hyperlcProgramDir.Text = infoPath.ProgramDir;
				hyperlcDataDir.Text = infoPath.UserDataDir;
				lcVersion.Text = info.Version;
				hyperlcProgramDir.HyperlinkClick += OpenFolder_HyperlinkClick;
				hyperlcDataDir.HyperlinkClick += OpenFolder_HyperlinkClick;
				hyperlcSelectedDataDir.HyperlinkClick += OpenFolder_HyperlinkClick;
			}
		}

		private void OpenFolder_HyperlinkClick(object sender, HyperlinkClickEventArgs e)
		{
			Process.Start(e.Text);
		}

		private void UpdateVmInfo()
		{
			hyperlcSelectedDataDir.Text = infoPath.CurrentVmDataDir;
		}

		private void AnyVMCollection_IsPrimaryChanged(object sender, EventArgsBool e)
		{
			UpdateVmInfo();
		}

		private void AnyVMInfoControl_DoubleClick(object sender, EventArgs e)
		{
		}

		private void lcDataDirTitle_Click(object sender, EventArgs e)
		{
		}
	}
}
