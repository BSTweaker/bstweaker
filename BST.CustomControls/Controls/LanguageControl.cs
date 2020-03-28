using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CustomControls.Controls
{
	public partial class LanguageControl : XtraUserControl
	{
		public LanguageControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				LanguageHelper.Init(lueLanguage, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lng"));
			}
		}
	}
}
