using System;
using System.IO;
using System.Security.AccessControl;
using Helpers;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public class BlueStacksVMBaseMainHelpersPromo : BlueStacksVMBaseMainHelpersBase
	{
		public BlueStacksVMBaseMainHelpersPromo()
			: base(RegistryManager.Instance.PartnerExePath)
		{
		}

		public override bool Patch()
		{
			bool argument = new CILPatcher().PromoPatch(fileName);
			log.Debug("Promo.CIL.Patch:{0}", argument);
			DisableAccessACL();
			string pattern = "6D00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
			string replacement = "6E00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
			ApplyPattern(fileName, pattern, replacement);
			return GetState() == PatternStateEnum.Patched;
		}

		public override bool UnPatch()
		{
			bool argument = new CILPatcher().PromoUnPatch(fileName);
			log.Debug("Promo.CIL.UnPatch:{0}", argument);
			EnableAccessACL();
			string pattern = "6E00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
			string replacement = "6D00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
			ApplyPattern(fileName, pattern, replacement);
			return GetState() == PatternStateEnum.NotPatched;
		}

		public override PatternStateEnum GetState()
		{
			string patternPatched = "6E00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
			string patternNotPatched = "6D00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
			return GetPatternState(fileName, patternPatched, patternNotPatched);
		}

		private bool EnableAccessACL()
		{
			bool result = false;
			try
			{
				string path = Path.Combine(RegistryManager.Instance.ClientInstallDir, "Promo");
				if (Directory.Exists(path))
				{
					string account = string.Format("{0}\\{1}", Environment.UserDomainName, Environment.UserName);
					Acl.RemoveDirectorySecurity(path, account, FileSystemRights.WriteData, AccessControlType.Deny);
				}
				result = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}

		private bool DisableAccessACL()
		{
			bool result = false;
			try
			{
				string path = Path.Combine(RegistryManager.Instance.ClientInstallDir, "Promo");
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				if (Directory.Exists(path))
				{
					FileInfo[] files = new DirectoryInfo(path).GetFiles("*.*", SearchOption.TopDirectoryOnly);
					for (int i = 0; i < files.Length; i++)
					{
						files[i].Delete();
					}
					string account = string.Format("{0}\\{1}", Environment.UserDomainName, Environment.UserName);
					Acl.AddDirectorySecurity(path, account, FileSystemRights.WriteData, AccessControlType.Deny);
					result = true;
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}
	}
}
