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
	internal class TabRoot
	{
		private static MainForm main;

		public TabRoot(MainForm Main)
		{
			main = Main;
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
				UnlockRoot((Instance)array[1]);
			}
			else if (array[0].ToString() == "Lock")
			{
				LockRoot((Instance)array[1]);
			}
			else
			{
				Helpers.Root(Convert.ToBoolean(array[0].ToString()));
			}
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

		public static void LockRoot(Instance instance)
		{
			bool flag = false;
			Bs.ForceKillAll();
			Global.tokenSource = new CancellationTokenSource();
			CancellationToken token = Global.tokenSource.Token;
			try
			{
				new VBox("storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --medium " + Path.Combine(Info.DataDir, "Android", "Root.vdi"), Redirect.RedirectStandardError, token).RunWithReturnCode();
				string text = (string.IsNullOrEmpty(BSTweakerReg.BlueStacksAndroidNum) ? "_0" : BSTweakerReg.BlueStacksAndroidNum);
				Thread.Sleep(100);
				new VBox(" closemedium \"" + Path.Combine(P.DIR.BS.Android, "Root" + text + ".vdi") + "\" --delete", Redirect.RedirectStandardError, token).RunWithReturnCode("100%");
				flag = !File.Exists(Path.Combine(P.DIR.BS.Android, "Root" + text + ".vdi"));
			}
			catch (Exception e)
			{
				Logs.E("Lock", e);
			}
			Logs.L_4("Lock", flag);
		}

		internal async void buttonRootReconnect_Click(object sender, EventArgs e)
		{
			Global.Instance.WorkerBusy = true;
			Instance instance = main.comboBoxInstance.SelectedValue as Instance;
			Task task = new Task(() =>
			{
				RootRconnect(instance);
			});
			task.Start();
			await task.ContinueWith(c =>
			{
				Global.Instance.WorkerBusy = false;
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
