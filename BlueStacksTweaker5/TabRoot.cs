using System;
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

		private static readonly Lazy<TabRoot> _lazy = new Lazy<TabRoot>(() => new TabRoot());

		public static TabRoot Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabRoot()
		{
			main = MainForm.MainFormThis;
		}

		public void TabPageRoot_Enter(object sender, EventArgs e)
		{
			Global.Instance.UpdateEventDataStatus(sender);
			main.LoadReady(GetType().Name, e);
		}

		internal async void ButtonRoot_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				SuperSu superSu = new SuperSu();
				if (onOff)
				{
					superSu.RootOn();
				}
				else
				{
					superSu.RootOff();
				}
			});
		}

		internal async void ButtonRootLock_Click(object sender, EventArgs e)
		{
			Global.Instance.WorkerBusy = true;
			Instance instance = main.comboBoxInstance.SelectedValue as Instance;
			string act = (sender as Button).Tag.ToString();
			await Task.Factory.StartNew(() =>
			{
				if (act == "Unlock")
				{
					UnlockRoot(instance);
				}
				else if (act == "Lock")
				{
					LockRoot(instance);
				}
			}).ContinueWith(c =>
			{
				Global.Instance.WorkerBusy = false;
			});
		}

		internal async void buttonInstallSuperSu_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				Glob.Instance.AppSuperSu.Install();
			});
		}

		internal void buttonOpenSuperSu_Click(object sender, EventArgs e)
		{
			Glob.Instance.AppSuperSu.Open();
		}

		internal async void ButtonSuperSuUpdateBinary_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				new SuperSu().SuperSuUpdateBinary();
			});
		}

		public void UnlockRoot(Instance instance)
		{
			bool flag = false;
			Global.Instance.TokenSource = new CancellationTokenSource();
			CancellationToken token = Global.Instance.TokenSource.Token;
			string args;
			VBox vbox;
			ReturnCode returnCode;
			try
			{
				args = "storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --medium none";
				string num = (string.IsNullOrEmpty(BSTweakerReg.BlueStacksAndroidNum) ? "_0" : BSTweakerReg.BlueStacksAndroidNum);
				vbox = new VBox(args, Redirect.RedirectStandardError, token);
				returnCode = vbox.RunWithReturnCode();
				args = " closemedium disk \"" + Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi") + "\"";
				vbox = new VBox(args, Redirect.RedirectStandardError, token);
				vbox.RunWithReturnCode();
				int bufSize = 4096;
				byte[] buffer = new byte[bufSize];
				Task task = new Task(() =>
				{
					using (FileStream fileStream = new FileStream(Path.Combine(RegistryManager.Instance.DataDir, "Android", "Root.vdi"), FileMode.Open, FileAccess.Read))
					{
						using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi"), FileMode.Create, FileAccess.Write))
						{
							while (fileStream.Read(buffer, 0, bufSize) > 0)
							{
								fileStream2.Write(buffer, 0, bufSize);
							}
						}
					}
				});
				task.Start();
				long totalSizeCopy = 0L;
				long totalSizeOriginal = new FileInfo(Path.Combine(RegistryManager.Instance.DataDir, "Android", "Root.vdi")).Length;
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
				Logs.L_4(S.Action.Copy, "Second stage. Please wait", true);
				task = new Task(() =>
				{
					args = " internalcommands sethduuid \"" + Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi") + "\"";
					vbox = new VBox(args, Redirect.RedirectStandardError, token);
					returnCode = vbox.RunWithReturnCode();
				});
				task.Start();
				Task.Factory.StartNew(() =>
				{
					while (!task.IsCompleted)
					{
						Logs.L_4(S.Action.Copy, "Second stage. Please wait " + new string('.', new Random().Next(1, 5)), true);
						Thread.Sleep(500);
					}
				});
				task.Wait();
				Logs.L_4(S.Action.Copy, "Third stage. Please wait", true);
				args = "storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --mtype normal --medium  \"" + Path.Combine(P.DIR.BS.Android, "Root" + num + ".vdi") + "\"";
				vbox = new VBox(args, Redirect.RedirectStandardError, token);
				returnCode = vbox.RunWithReturnCode();
				flag = true;
			}
			catch (Exception e)
			{
				Logs.E("Unlock", e);
			}
			Logs.L_4("Unlock", flag);
		}

		public void LockRoot(Instance instance)
		{
			bool flag = false;
			Global.Instance.TokenSource = new CancellationTokenSource();
			CancellationToken token = Global.Instance.TokenSource.Token;
			try
			{
				new VBox("storageattach " + instance.Name + " --storagectl SATA --port 0 --device 0  --type hdd --medium " + Path.Combine(RegistryManager.Instance.DataDir, "Android", "Root.vdi"), Redirect.RedirectStandardError, token).RunWithReturnCode();
				string text = (string.IsNullOrEmpty(BSTweakerReg.BlueStacksAndroidNum) ? "_0" : BSTweakerReg.BlueStacksAndroidNum);
				Thread.Sleep(100);
				new VBox(" closemedium disk \"" + Path.Combine(P.DIR.BS.Android, "Root" + text + ".vdi") + "\" --delete", Redirect.RedirectStandardError, token).RunWithReturnCode("100%");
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

		public void RootRconnect(Instance instance)
		{
			bool flag = false;
			Bs.ForceKillAll();
			Global.Instance.TokenSource = new CancellationTokenSource();
			CancellationToken token = Global.Instance.TokenSource.Token;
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
