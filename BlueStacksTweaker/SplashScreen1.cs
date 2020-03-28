using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;

namespace BlueStacksTweaker
{
	public partial class SplashScreen1 : SplashScreen
	{
		public enum SplashScreenCommand
		{

		}

		public SplashScreen1()
		{
			InitializeComponent();
		}

		public override void ProcessCommand(Enum cmd, object arg)
		{
			base.ProcessCommand(cmd, arg);
		}
	}
}
