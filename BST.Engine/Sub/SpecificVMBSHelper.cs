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
			if (anyVMCollection.GetIsConnected(name))
			{
				flag = new BlueStacksVMXposed(name, anyVMCollection.GetAdb(name)).Patch();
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
			if (anyVMCollection.GetIsConnected(name))
			{
				flag = new BlueStacksVMXposed(name, anyVMCollection.GetAdb(name)).UnPatch();
			}
			log.Info("Xposed.UnPatch:{0}:{1}", name, flag);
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
