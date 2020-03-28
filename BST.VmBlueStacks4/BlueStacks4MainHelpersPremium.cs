using System.IO;
using VmBlueStacks4.Internal;

namespace VmBlueStacks4
{
	public class BlueStacks4MainHelpersPremium : BlueStacks4MainHelpersBase
	{
		public BlueStacks4MainHelpersPremium()
			: base(Path.Combine(RegistryManager.Instance.ClientInstallDir, "HD-Common.dll"))
		{
		}

		public override bool Patch()
		{
			string text = "(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(16)(2A172A";
			text += ".{0,10}027B.{8}72.{8}032D.{2})(16)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)";
			RegistryManager.Instance.IsPremium = 1;
			if (GetState() == PatternStateEnum.Patched)
			{
				return true;
			}
			ApplyGetSetPattern(fileName, text, "17", 50000);
			return GetState() == PatternStateEnum.Patched;
		}

		public override bool UnPatch()
		{
			if (GetState() == PatternStateEnum.NotPatched)
			{
				return true;
			}
			string text = "(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(17)(2A172A";
			text += ".{0,10}027B.{8}72.{8}032D.{2})(17)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)";
			ApplyGetSetPattern(fileName, text, "16", 50000);
			return GetState() == PatternStateEnum.NotPatched;
		}

		public override PatternStateEnum GetState()
		{
			string text = "(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(17)(2A172A";
			text += ".{0,10}027B.{8}72.{8}032D.{2})(17)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)";
			string text2 = "(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(16)(2A172A";
			text2 += ".{0,10}027B.{8}72.{8}032D.{2})(16)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)";
			return GetPatternState(fileName, text, text2, 50000);
		}
	}
}
