using NLog;
using VmBlueStacksBase;

namespace Engine.Sub
{
	public class SpecificVMBSHiddenFeature
	{
		private AnyVMCollection anyVMCollection;

		private Logger log = LogManager.GetCurrentClassLogger();

		public SpecificVMBSHiddenFeature(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
		}

		public bool CustomUIForNCSoftEnable(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name))
			{
				flag = new BlueStacksVMBaseHiddenFeature(name, anyVMCollection.GetAdb(name)).IsCustomUIForNCSoftEnable();
			}
			log.Info("CustomUI.Patch:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool IsCustomUIForNCSoftDisable(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name))
			{
				flag = new BlueStacksVMBaseHiddenFeature(name, anyVMCollection.GetAdb(name)).IsCustomUIForNCSoftDisable();
			}
			log.Info("CustomUI.UnPatch:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool BlueStacksHomeHide(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name))
			{
				flag = new BlueStacksVMBaseHiddenFeature(name, anyVMCollection.GetAdb(name)).BlueStacksHomeHide();
			}
			log.Info("Launcher.Freeze:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}

		public bool BlueStacksHomeUnHide(string name)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool flag = false;
			if (anyVMCollection.GetIsConnected(name))
			{
				flag = new BlueStacksVMBaseHiddenFeature(name, anyVMCollection.GetAdb(name)).BlueStacksHomeUnHide();
			}
			log.Info("Launcher.UnFreeze:{0}:{1}", name, flag);
			anyVMCollection.SetIsBusy(name, false);
			return flag;
		}
	}
}
