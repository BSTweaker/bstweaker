using System.IO;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public class BlueStacksVMBaseMainHelpersPremium : BlueStacksVMBaseMainHelpersBase
	{
		public BlueStacksVMBaseMainHelpersPremium()
			: base(Path.Combine(Path.GetDirectoryName(RegistryManager.Instance.PartnerExePath), "HD-Common.dll"))
		{
		}

		public override bool Patch()
		{
			if (GetState() == PatternStateEnum.Patched)
			{
				return true;
			}
			bool argument = new CILPatcher().PremiumPatch(fileName);
			log.Debug("Premium.CIL.Patch:{0}", argument);
			RegistryManager.Instance.IsPremium = 1;
			return GetState() == PatternStateEnum.Patched;
		}

		public override bool UnPatch()
		{
			if (GetState() == PatternStateEnum.NotPatched)
			{
				return true;
			}
			bool argument = new CILPatcher().PremiumUnPatch(fileName);
			log.Debug("Premium.CIL.UnPatch:{0}", argument);
			RegistryManager.Instance.IsPremium = 0;
			return GetState() == PatternStateEnum.NotPatched;
		}

		public override PatternStateEnum GetState()
		{
			return new CILPatcher().PremiumGetState(fileName);
		}
	}
}
