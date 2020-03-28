using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CustomControls.Controls
{
	public partial class EmulatorSelectorControl : XtraUserControl
	{
		public EmulatorSelectorControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		private void OnLoad(object sender, EventArgs e)
		{
			new EmulatorSelectorHelper(lueEmulatorSelector);
		}
	}
}
