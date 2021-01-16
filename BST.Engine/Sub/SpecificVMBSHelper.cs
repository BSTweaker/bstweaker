using System.Linq;
using NLog;
using VmBlueStacksBase;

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
	}
}
