using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using bs;
using bs2;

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

		internal void ButtonRoot_Click(object sender, EventArgs e)
		{
			Instance instance = main.comboBoxInstance.SelectedValue as Instance;
			UniversalMethods.WorkerUniversal(WorkerForButtonRoot_DoWork, new object[2]
			{
				(sender as Button).Tag,
				instance
			});
		}

		internal void buttonInstallSuperSu_Click(object sender, EventArgs e)
		{
			Global.appSuperSu.Install();
		}

		internal void buttonOpenSuperSu_Click(object sender, EventArgs e)
		{
			Global.appSuperSu.Open();
		}

		internal void buttonRepairSuperSu_Click(object sender, EventArgs e)
		{
			Helpers.RootRepair();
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

		private void WorkerForButtonRoot_DoWork(object sender, DoWorkEventArgs e)
		{
			object[] array = (object[])e.Argument;
			if (array[0].ToString() == "Unlock")
			{
				UnlockRoot((Instance)array[1]);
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

		public static void UnlockRoot(Instance instance)
		{
			bool flag = false;
			Bs.ForceKillAll();
			Global.tokenSource = new CancellationTokenSource();
			CancellationToken token = Global.tokenSource.Token;
			try
			{
				string arguments = "storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --medium none";
				string num = (string.IsNullOrEmpty(BSTweakerReg.BlueStacksAndroidNum) ? "_0" : BSTweakerReg.BlueStacksAndroidNum);
				new VBox(arguments, Redirect.RedirectStandardError, token).RunWithReturnCode();
				byte[] buffer = new byte[4096];
				Task task = new Task(() =>
				{
					using (FileStream fileStream = new FileStream(Path.Combine(Info.DataDir, "Android", "Root.vdi"), FileMode.Open, FileAccess.Read))
					{
						using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi"), FileMode.Create, FileAccess.Write))
						{
							while (fileStream.Read(buffer, 0, 4096) > 0)
							{
								fileStream2.Write(buffer, 0, 4096);
							}
						}
					}
				});
				task.Start();
				long totalSizeCopy = 0L;
				long totalSizeOriginal = new FileInfo(Path.Combine(Info.DataDir, "Android", "Root.vdi")).Length;
				Task.Factory.StartNew(() =>
				{
					while (!task.IsCompleted)
					{
						if (File.Exists(Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi")))
						{
							totalSizeCopy = new FileInfo(Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi")).Length;
						}
						int num2 = (int)(totalSizeCopy * 100 / ((totalSizeOriginal != 0L) ? totalSizeOriginal : 1));
						Logs.L_4(S.Action.Copy, string.Format("Please wait. Ready:{0}%", num2), true);
						Thread.Sleep(50);
					}
				});
				task.Wait();
				if (File.Exists(Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi")))
				{
					totalSizeCopy = new FileInfo(Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi")).Length;
				}
				Logs.L_4(S.Action.Copy, "First stage is ready. Result", totalSizeCopy == totalSizeOriginal);
				Thread.Sleep(1000);
				Logs.L_4(S.Action.Copy, "Second stage. Please wait", true);
				new VBox(" internalcommands sethduuid \"" + Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi") + "\"", Redirect.RedirectStandardError, token).RunWithReturnCode();
				new VBox("storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --mtype normal --medium  \"" + Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi") + "\"", Redirect.RedirectStandardError, token).RunWithReturnCode();
				flag = true;
			}
			catch (Exception e)
			{
				Logs.E("Unlock", e);
			}
			Logs.L_4("Unlock", flag);
		}

		internal async void buttonRootReconnect_Click(object sender, EventArgs e)
		{
			Global.WorkerBusy = true;
			Instance instance = main.comboBoxInstance.SelectedValue as Instance;
			Task task = new Task(() =>
			{
				RootRconnect(instance);
			});
			task.Start();
			await task.ContinueWith(c =>
			{
				Global.WorkerBusy = false;
			});
		}

		public static void RootRconnect(Instance instance)
		{
			bool flag = false;
			Bs.ForceKillAll();
			Global.tokenSource = new CancellationTokenSource();
			CancellationToken token = Global.tokenSource.Token;
			try
			{
				string text = (string.IsNullOrEmpty(BSTweakerReg.BlueStacksAndroidNum) ? "_0" : BSTweakerReg.BlueStacksAndroidNum);
				if (File.Exists(Path.Combine(P.DIR.BS.Android, "Root" + text + ".vdi")))
				{
					Logs.L_4(S.Action.RootRepair, "First stage. Please wait", true);
					new VBox("storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --medium none", Redirect.RedirectStandardError, token).RunWithReturnCode();
					Thread.Sleep(1000);
					Logs.L_4(S.Action.RootRepair, "Second stage. Please wait", true);
					new VBox("storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --mtype normal --medium  \"" + Path.Combine(P.DIR.BS.Android, "Root" + text + ".vdi") + "\"", Redirect.RedirectStandardError, token).RunWithReturnCode();
					flag = true;
				}
				else
				{
					string text2 = "File " + Path.Combine(P.DIR.BS.Android, "Root" + text + ".vdi") + "does not exist";
				}
			}
			catch (Exception e)
			{
				Logs.E("Reconnect", e);
			}
			Logs.L_4(S.Action.RootRepair, flag);
		}
	}
}
