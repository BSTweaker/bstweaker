using System;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker5
{
	internal class TabHelpers
	{
		private static MainForm main;

		private static readonly Lazy<TabHelpers> _lazy = new Lazy<TabHelpers>(() => new TabHelpers());

		public static TabHelpers Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabHelpers()
		{
			main = MainForm.MainFormThis;
		}

		internal async void TabPageHelpers_Enter(object sender, EventArgs e)
		{
			if (!Global.Instance.IsBlueStacksRunning)
			{
				await UniversalMethods.WorkerAsync(() =>
				{
					Global.Instance.PremiumState = Helpers.GetPremiumState();
					Global.Instance.PromoState = Helpers.GetPromoState();
					Global.Instance.UpdaterState = Helpers.GetUpdaterState();
					Global.Instance.ThemeState = Helpers.GetThemeState();
				});
			}
			main.LoadReady(GetType().Name, e);
		}

		internal async void ButtonXposedPatch_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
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
				if (onOff)
				{
					Logs.L_4(S.Action.PATCH, app.Hide() & app2.Hide());
				}
				else
				{
					Logs.L_4(S.Action.UNPATCH, app.Unhide() & app2.Unhide());
				}
			});
		}

		internal async void ButtonGamingEdition_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				Helpers.GamingEdition(onOff);
			});
		}

		internal async void ButtonGoogleSignin_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				Helpers.GoogleSignin(onOff);
			});
		}

		internal async void ButtonPremiumPatch_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				if (onOff)
				{
					Global.Instance.PremiumState = Helpers.PremiumPatchOn();
				}
				else
				{
					Global.Instance.PremiumState = Helpers.PremiumPatchOff();
				}
			});
		}

		internal async void ButtonPromo_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				if (onOff)
				{
					Global.Instance.PromoState = Helpers.PromoPatchOn();
				}
				else
				{
					Global.Instance.PromoState = Helpers.PromoPatchOff();
				}
			});
		}

		internal async void ButtonThemePatch_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				if (onOff)
				{
					Global.Instance.ThemeState = Helpers.ThemePatchOn();
				}
				else
				{
					Global.Instance.ThemeState = Helpers.ThemePatchOff();
				}
			});
		}

		internal async void ButtonDisableUpdater_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				if (Global.BlueStacks35 | Global.BlueStacks3N)
				{
					Helpers.UpdaterDisable_2(onOff);
					if (onOff)
					{
						Global.Instance.UpdaterState = Helpers.UpdaterPatchOn();
					}
					else
					{
						Global.Instance.UpdaterState = Helpers.UpdaterPatchOff();
					}
				}
				else
				{
					Helpers.UpdaterDisable_2(onOff);
				}
			});
		}

		internal async void ButtonDisablePurchase_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				Helpers.DisablePurchase(onOff);
			});
		}

		internal async void ButtonPreinstalledShortcuts_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				Helpers.PreinstalledShortcuts(onOff);
			});
		}

		internal async void ButtonFrontendBanner_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				Helpers.FrontendBanner(onOff);
			});
		}
	}
}
