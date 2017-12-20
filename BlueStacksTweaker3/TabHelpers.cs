using System;
using System.ComponentModel;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker3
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
			Global.pPremiumState = Helpers.GetPremiumState();
			Global.pPromoState = Helpers.GetPromoState();
		}

		internal void ButtonShell_Click(object sender, EventArgs e)
		{
			Utils.Shell();
		}

		internal void ButtonRoot_Click(object sender, EventArgs e)
		{
			Instance instance = main.comboBoxInstance.SelectedValue as Instance;
			UniversalMethods.WorkerUniversal(WorkerForButtonRoot_DoWork, new object[2]
			{
				(sender as Button).Tag,
				instance
			});
		}

		private void WorkerForButtonRoot_DoWork(object sender, DoWorkEventArgs e)
		{
			object[] array = (object[])e.Argument;
			if (array[0].ToString() == "Unlock")
			{
				Helpers.UnlockRoot((Instance)array[1]);
			}
			else
			{
				Helpers.Root(Convert.ToBoolean(array[0].ToString()));
			}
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
			if (Patch)
			{
				Info.ManifestUrl = string.Empty;
				BsRegistry.Delete(BsRegistry.Forced, false);
				Logs.L_5(S.ACTION.UPDATER, Patch ? S.ACTION.PATCH : S.ACTION.UNPATCH, string.IsNullOrEmpty(Info.ManifestUrl));
			}
			else
			{
				string text = (Info.ManifestUrl = "http://cdn.bluestacks.com/updates/manifest_2.7.320.8504_gamemanager");
				Info.Forced = 0;
				Logs.L_5(S.ACTION.UPDATER, Patch ? S.ACTION.PATCH : S.ACTION.UNPATCH, text.Equals(Info.ManifestUrl) && Info.Forced == 0);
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
	}
}
