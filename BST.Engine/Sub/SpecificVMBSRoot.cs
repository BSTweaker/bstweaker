using System;
using System.IO;
using Engine.Properties;
using Helpers;
using NLog;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace Engine.Sub
{
	public class SpecificVMBSRoot
	{
		private AnyVMCollection anyVMCollection;

		private Logger log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsVmProgress> ProgressChanged;

		private void OnProgressChanged(object sender, EventArgsVmProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public SpecificVMBSRoot(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
		}

		public bool RootUnlock(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (!anyVMCollection.GetInfoProcess(name).IsProcessRunning)
			{
				IBlueStacksVMRootDrive rootDrive = BlueStacksVMRootDrive.GetRootDrive(name, anyVMCollection.GetInfoPath(name), anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo);
				rootDrive.ProgressChanged += (object o, Helpers.EventArgsProgress e) =>
				{
					OnProgressChanged(o, new EventArgsVmProgress(name, e.Percent));
					if (e.Percent < 5 || e.Percent > 95)
					{
						log.Debug("Root.Unlock.Copy file:{0}%", e.Percent);
					}
				};
				flag = rootDrive.Unlock();
			}
			log.Info("Root.Unlock:{0}:{1}", name, flag);
			OnProgressChanged(this, new EventArgsVmProgress(name, 100));
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool RootLock(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (!anyVMCollection.GetInfoProcess(name).IsProcessRunning)
			{
				IBlueStacksVMRootDrive rootDrive = BlueStacksVMRootDrive.GetRootDrive(name, anyVMCollection.GetInfoPath(name), anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo);
				rootDrive.ProgressChanged += (object o, Helpers.EventArgsProgress e) =>
				{
					OnProgressChanged(o, new EventArgsVmProgress(name, e.Percent));
				};
				flag = rootDrive.Lock();
			}
			log.Info("Root.Lock:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool RootPatch(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlock(name))
			{
				flag = new BlueStacksVMBaseRootSu(name, anyVMCollection.GetAdb(name)).Patch(Resources.suX86);
			}
			log.Info("Root.Patch:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool RootUnPatch(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlock(name))
			{
				flag = new BlueStacksVMBaseRootSu(name, anyVMCollection.GetAdb(name)).UnPatch();
			}
			log.Info("Root.UnPatch:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool RootInstallSuperSu(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlock(name))
			{
				flag = new BlueStacksVMBaseRootSu(name, anyVMCollection.GetAdb(name)).InstallSuperSu(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils\\SuperSU_v2.79.apk"));
			}
			log.Info("Root.Install SuperSu:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool RootUpdateSuperSu(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlock(name))
			{
				flag = new BlueStacksVMBaseRootSu(name, anyVMCollection.GetAdb(name)).UpdateSuperSu(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils\\SuperSU_v2.79.apk"));
				if (flag)
				{
					anyVMCollection.GetRun(name)?.StopVM();
				}
			}
			log.Info("Root.Update SuperSu:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		private bool CheckUnlock(string name)
		{
			bool num = BlueStacksVMRootDrive.GetRootDrive(name, anyVMCollection.GetInfoPath(name), anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo).CheckUnlock();
			if (!num)
			{
				log.Fatal("Critical error! Unlock!");
			}
			return num;
		}
	}
}
