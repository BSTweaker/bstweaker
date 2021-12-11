using System;
using System.IO;
using System.Linq;
using NLog;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace Engine.Sub
{
	public class SpecificVMBSHelper
	{
		private AnyVMCollection anyVMCollection;

		private Logger log = LogManager.GetCurrentClassLogger();

		public SpecificVMBSHelper(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
		}

		public bool PromoEnable()
		{
			if (anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsBusy || vmds.IsRunning))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(true);
			bool flag = new BlueStacksVMBaseMainHelpersPromo().Patch();
			log.Info("Promo.Patch:{0}", flag);
			anyVMCollection.SetIsBusy(false);
			return flag;
		}

		public bool PromoDisable()
		{
			if (anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsBusy || vmds.IsRunning))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(true);
			bool flag = new BlueStacksVMBaseMainHelpersPromo().UnPatch();
			log.Info("Promo.UnPatch:{0}", flag);
			anyVMCollection.SetIsBusy(false);
			return flag;
		}

		public bool PremiumEnable()
		{
			if (anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsBusy || vmds.IsRunning))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(true);
			anyVMCollection.GetMainDevice().ForceKill();
			bool flag = new BlueStacksVMBaseMainHelpersPremium().Patch();
			log.Info("Premium.Patch:{0}", flag);
			anyVMCollection.SetIsBusy(false);
			return flag;
		}

		public bool PremiumDisable()
		{
			if (anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.IsBusy || vmds.IsRunning))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(true);
			anyVMCollection.GetMainDevice().ForceKill();
			bool flag = new BlueStacksVMBaseMainHelpersPremium().UnPatch();
			log.Info("Premium.UnPatch:{0}", flag);
			anyVMCollection.SetIsBusy(false);
			return flag;
		}

		public bool XposedPatch(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlockXposed(name))
			{
				flag = new BlueStacksVMXposed(name, anyVMCollection.GetAdb(name)).Patch((anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo).Bitness);
			}
			log.Info("Xposed.Patch:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool XposedUnPatch(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlockXposed(name))
			{
				flag = new BlueStacksVMXposed(name, anyVMCollection.GetAdb(name)).UnPatch((anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo).Bitness);
			}
			log.Info("Xposed.UnPatch:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool XposedFlash(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlockXposed(name))
			{
				BlueStacksVMXposed blueStacksVMXposed = new BlueStacksVMXposed(name, anyVMCollection.GetAdb(name));
				flag = (((anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo).Bitness != 64) ? blueStacksVMXposed.FlashXposed(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils\\xposed-v89-sdk25-x86.zip")) : blueStacksVMXposed.FlashXposed(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils\\xposed-v89-sdk25-x86_64.zip")));
			}
			log.Info("Xposed.Flash:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool XposedInstallXposed(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name) && CheckUnlockXposed(name))
			{
				flag = new BlueStacksVMXposed(name, anyVMCollection.GetAdb(name)).InstallXposed(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils\\XposedInstaller_3.1.5.apk"));
			}
			log.Info("Xposed.Install:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		private bool CheckUnlockXposed(string name)
		{
			if (name.StartsWith("Pie"))
			{
				log.Fatal("Critical error! Pie is not supported!");
				return false;
			}
			if (name.StartsWith("Pie"))
			{
				log.Fatal("Critical error! Pie is not supported!");
				return false;
			}
			bool num = BlueStacksVMRootDrive.GetRootDrive(name, anyVMCollection.GetInfoPath(name), anyVMCollection.GetInfo(name) as BlueStacksVMBaseInfo).CheckUnlock();
			if (!num)
			{
				log.Fatal("Critical error! Unlock!");
			}
			return num;
		}

		public bool FactoryReset(string name, int size)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = new BlueStacks5VMFactoryReset(name, anyVMCollection.GetInfoPath(name)).ReplaceDrive(size);
			log.Info("Factory Reset:{0}", flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}
	}
}
