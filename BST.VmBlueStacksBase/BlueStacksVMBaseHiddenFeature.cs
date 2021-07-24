using NLog;
using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public class BlueStacksVMBaseHiddenFeature
	{
		private readonly string name;

		private readonly IAnyVMAdb vmAdb;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacksVMBaseHiddenFeature(string name, IAnyVMAdb vmAdb)
		{
			this.name = name;
			this.vmAdb = vmAdb;
		}

		public bool IsCustomUIForNCSoftEnable()
		{
			if (new Actions(vmAdb).Hide("com.bluestacks.appmart"))
			{
				return FeatureManager.Instance.SetElementValue("IsCustomUIForNCSoft", "true");
			}
			return false;
		}

		public bool IsCustomUIForNCSoftDisable()
		{
			new Actions(vmAdb).UnHide("com.bluestacks.appmart");
			return FeatureManager.Instance.SetElementValue("IsCustomUIForNCSoft", "false");
		}

		public bool BlueStacksHomeHide()
		{
			return new Actions(vmAdb).Hide("com.bluestacks.launcher");
		}

		public bool BlueStacksHomeUnHide()
		{
			return new Actions(vmAdb).UnHide("com.bluestacks.launcher");
		}
	}
}
