using System;
using System.ComponentModel;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker5
{
	internal class TabHelpers
	{
		private static MainForm main;

		public TabHelpers(MainForm Main)
		{
			main = Main;
			main.tabPageHelpers.Enter += TabPageHelpers_Enter;
		}

		public void TabPageHelpers_Enter(object sender, EventArgs e)
		{
			if (!main.IsBlueStacksRunning)
			{
				Global.pPremiumState = Helpers.GetPremiumState();
				Global.pPromoState = Helpers.GetPromoState();
				Global.pUpdaterState = Helpers.GetUpdaterState();
				Global.pThemeState = Helpers.GetThemeState();
			}
		}

		internal void ButtonShell_Click(object sender, EventArgs e)
		{
			Utils.Shell();
		}

		internal void buttonXposedPatch_Click(object sender, EventArgs e)
		{
			App app = new App
			{
				PackageName = "com.bluestacks.appmart",
				Name = "App"
			};
			App app2 = new App
			{
				PackageName = "com.bluestacks.bstfolder",
				Name = "App"
			};
			Logs.L_4(S.Action.PATCH, app.Hide() & app2.Hide());
		}

		internal void buttonXposedUnPatch_Click(object sender, EventArgs e)
		{
			App app = new App
			{
				PackageName = "com.bluestacks.appmart",
				Name = "App"
			};
			App app2 = new App
			{
				PackageName = "com.bluestacks.bstfolder",
				Name = "App"
			};
			Logs.L_4(S.Action.UNPATCH, app.Unhide() & app2.Unhide());
		}

		internal void ButtonDisablePurchase_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerForButtonDisablePurchase_DoWork, (sender as Button).Tag);
		}

		private void WorkerForButtonDisablePurchase_DoWork(object sender, DoWorkEventArgs e)
		{
			Helpers.DisablePurchase(Convert.ToBoolean(e.Argument));
		}

		internal void ButtonPreinstalledShortcuts_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerButtonPreinstalledShortcuts_DoWork, (sender as Button).Tag);
		}

		private void WorkerButtonPreinstalledShortcuts_DoWork(object sender, DoWorkEventArgs e)
		{
			Helpers.PreinstalledShortcuts(Convert.ToBoolean(e.Argument));
		}

		internal void ButtonGoogleSignin_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerButtonGoogleSignin_DoWork, (sender as Button).Tag);
		}

		private void WorkerButtonGoogleSignin_DoWork(object sender, DoWorkEventArgs e)
		{
			Helpers.GoogleSignin(Convert.ToBoolean(e.Argument));
		}

		internal void ButtonFrontendBanner_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerButtonFrontendBanner_DoWork, (sender as Button).Tag);
		}

		private void WorkerButtonFrontendBanner_DoWork(object sender, DoWorkEventArgs e)
		{
			Helpers.FrontendBanner(Convert.ToBoolean(e.Argument));
		}

		internal void buttonDisableUpdater_Click(bool Patch)
		{
			if (Global.BlueStacks35 | Global.BlueStacks3N)
			{
				Helpers.UpdaterDisable_2(Patch);
				if (Patch)
				{
					Helpers.UpdaterPatchOn();
				}
				else
				{
					Helpers.UpdaterPatchOff();
				}
			}
			else
			{
				Helpers.UpdaterDisable_2(Patch);
			}
		}

		internal void buttonPremiumPatchOn()
		{
			Helpers.PremiumPatchOn();
		}

		internal void buttonPremiumPatchOff()
		{
			Helpers.PremiumPatchOff();
		}

		internal void buttonPromoDisable()
		{
			Helpers.PromoPatchOn();
		}

		internal void buttonPromoEnable()
		{
			Helpers.PromoPatchOff();
		}

		internal void buttonThemePatchOn()
		{
			Helpers.ThemePatchOn();
		}

		internal void buttonThemePatchOff()
		{
			Helpers.ThemePatchOff();
		}
	}
}
