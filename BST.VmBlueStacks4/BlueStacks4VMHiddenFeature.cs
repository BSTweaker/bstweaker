using NLog;
using VirtualMachines;
using VmBlueStacks4.Internal;

namespace VmBlueStacks4
{
	public class BlueStacks4VMHiddenFeature
	{
		private readonly string name;

		private readonly IAnyVMAdb vmAdb;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacks4VMHiddenFeature(string name, IAnyVMAdb vmAdb)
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
			return new Actions(vmAdb).Hide("com.bluestacks.home");
		}

		public bool BlueStacksHomeUnHide()
		{
			return new Actions(vmAdb).UnHide("com.bluestacks.home");
		}
	}
}
