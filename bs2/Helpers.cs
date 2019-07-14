using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using bs;
using bs2.Properties;

namespace bs2
{
	public class Helpers
	{
		private static int startat = 50000;

		public static bool IsUpdaterDisabled_2
		{
			get
			{
				return Info.ManifestUrl == string.Empty;
			}
		}

		public static bool PreinstalledShortcuts(bool Patch)
		{
			bool flag = false;
			if (Patch)
			{
				AdbTcp.Instance.SendMessage("rm -f /data/data/com.bluestacks.gamepophome/files/APPS.json");
				flag = string.IsNullOrEmpty(AdbTcp.Instance.SendMessage("touch /data/data/" + S.APP.Gamepophome + "/files/APPS.json"));
				flag &= string.IsNullOrEmpty(AdbTcp.Instance.SendMessage("chmod 440 /data/data/" + S.APP.Gamepophome + "/files/APPS.json"));
				flag &= string.IsNullOrEmpty(AdbTcp.Instance.SendMessage("sqlite3 /data/data/com.bluestacks.gamepophome/databases/launcher.db 'DELETE from favorites;'"));
				AdbTcp.Instance.SendMessage("/data/data/" + S.APP.Gamepophome + "/shared_prefs/com.uncube.launcher3.pref.shortcut.xml");
				AdbTcp.Instance.SendMessage("killall -KILL com.bluestacks.gamepophome");
			}
			else
			{
				flag = new App(S.APP.Gamepophome).Clean();
			}
			Logs.L_5(S.Action.PREINSTALLED_SHORTCUTS, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool FrontendBanner(bool Patch)
		{
			bool flag = false;
			if (Patch)
			{
				AdbTcp.Instance.SendMessage("rm -f /data/data/com.bluestacks.home/files/APPS.json");
				flag = string.IsNullOrEmpty(AdbTcp.Instance.SendMessage("touch /data/data/" + S.APP.Home + "/files/APPS.json"));
				flag &= string.IsNullOrEmpty(AdbTcp.Instance.SendMessage("chmod 440 /data/data/" + S.APP.Home + "/files/APPS.json"));
			}
			else
			{
				flag = new App(S.APP.Home).Clean();
			}
			Logs.L_5(S.Action.FRONTEND_BANNER, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool DisablePurchase(bool Patch)
		{
			bool flag = false;
			App app = new App(S.APP.S2P);
			App app2 = new App(S.APP.UncubeAccount);
			app.Stop();
			app2.Stop();
			flag = ((!Patch) ? (app2.Unblock() || app.Unblock()) : (app2.Block() || app.Block()));
			Logs.L_5(S.Action.WINDOW_OF_PURCHASE, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool GamingEdition(bool patch)
		{
			bool flag = false;
			if (patch)
			{
				try
				{
					if (!File.Exists(Path.Combine(RegistryManager.Instance.InstallDir, "app_icon.ico")))
					{
						File.Copy(Path.Combine(RegistryManager.Instance.InstallDir, "BlueStacks.ico"), Path.Combine(RegistryManager.Instance.InstallDir, "app_icon.ico"), true);
					}
					File.WriteAllBytes(Path.Combine(RegistryManager.Instance.ClientInstallDir, P.FILE.XML.Game_config), Resources.game_config);
					RegistryManager.Instance.InstallationType = "GamingEdition";
					flag = true;
				}
				catch (Exception e)
				{
					Logs.E("GameEdition", e);
				}
			}
			else
			{
				RegistryManager.Instance.InstallationType = "FullEdition";
				try
				{
					if (File.Exists(Path.Combine(RegistryManager.Instance.ClientInstallDir, P.FILE.XML.Game_config)))
					{
						File.Delete(Path.Combine(RegistryManager.Instance.ClientInstallDir, P.FILE.XML.Game_config));
					}
				}
				catch (Exception e2)
				{
					Logs.E("GameEdition", e2);
				}
				flag = true;
			}
			Logs.L_5("GameEdition", patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool GoogleSignin(bool Patch)
		{
			App app = new App(S.APP.Setupwizard);
			bool flag = false;
			app.Stop();
			flag = (Patch ? ((!Global.Instance.BlueStacks3N) ? app.Block() : app.Disable()) : ((!Global.Instance.BlueStacks3N) ? app.Unblock() : app.Enable()));
			Logs.L_5(S.Action.GOOGLE_SIGN_IN, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static PatternStateEnum GetPremiumState()
		{
			PatternStateEnum patternStateEnum = PatternStateEnum.Error;
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(Global.Instance.BlueStacks4Pre ? Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common) : RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string text = Utils.ConvertByteToStringByte(ref input);
				patternStateEnum = (new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(17)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(17)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)").Match(text.ToString(), startat).Success ? PatternStateEnum.Patched : ((!new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(16)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(16)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)").Match(text.ToString(), startat).Success) ? PatternStateEnum.PatternNotFound : PatternStateEnum.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, patternStateEnum, patternStateEnum == PatternStateEnum.Patched || patternStateEnum == PatternStateEnum.NotPatched);
			return patternStateEnum;
		}

		public static PatternStateEnum PremiumPatchOn()
		{
			try
			{
				string text = "";
				text = ((!Global.Instance.BlueStacks4Pre) ? RegistryManager.Instance.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] input;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(16)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(16)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)");
				Match match = regex.Match(input2, startat);
				List<Match> list = new List<Match>();
				while (match.Success)
				{
					list.Add(match);
					match = match.NextMatch();
				}
				if (list.Count > 0)
				{
					int index = (Global.Instance.BlueStacks4Pre ? (list.Count - 1) : 0);
					string replacement = list[index].Groups[1].Value + "17" + list[index].Groups[3].Value + "17" + list[index].Groups[5].Value;
					input2 = regex.Replace(input2, replacement, 1, list[index].Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
				Info.IsPremium = 1;
				BstConfig bstConfig = new BstConfig(BstConfigEnum.IsWallpaperChangeAllowed.ToString());
				bstConfig.OnOff = true;
				bstConfig.Save();
			}
			catch
			{
			}
			PatternStateEnum premiumState = GetPremiumState();
			Logs.L_4(S.Action.Premium, S.Action.PATCH, premiumState == PatternStateEnum.Patched);
			return premiumState;
		}

		public static PatternStateEnum PremiumPatchOff()
		{
			try
			{
				string text = "";
				text = ((!Global.Instance.BlueStacks4Pre) ? RegistryManager.Instance.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] input;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(17)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(17)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)");
				Match match = regex.Match(input2, startat);
				if (match.Success)
				{
					string replacement = match.Groups[1].Value + "16" + match.Groups[3].Value + "16" + match.Groups[5].Value;
					input2 = regex.Replace(input2, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
				Info.IsPremium = 0;
				BstConfig bstConfig = new BstConfig(BstConfigEnum.IsWallpaperChangeAllowed.ToString());
				bstConfig.OnOff = false;
				bstConfig.Save();
			}
			catch
			{
			}
			PatternStateEnum premiumState = GetPremiumState();
			Logs.L_4(S.Action.Premium, S.Action.UNPATCH, premiumState == PatternStateEnum.NotPatched);
			return premiumState;
		}

		public static PatternStateEnum PromoPatchOn()
		{
			try
			{
				PromoDisableAccessACL();
				byte[] input;
				using (FileStream fileStream = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string text = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("61007000700073005F0041006E00640072006F00690064002E006A0073006F006E00");
				Match match = regex.Match(text);
				if (match.Success)
				{
					string replacement = "7A007000700073005F0041006E00640072006F00690064002E006A0073006F006E00";
					text = regex.Replace(text, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(text);
					using (FileStream fileStream2 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
				else
				{
					regex = new Regex("6D00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00");
					match = regex.Match(text);
					if (match.Success)
					{
						string replacement2 = "6E00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
						text = regex.Replace(text, replacement2, 1, match.Index);
						byte[] array2 = Utils.StringToByteArray(text);
						using (FileStream fileStream3 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
						{
							fileStream3.Write(array2, 0, array2.Length);
						}
					}
				}
				regex = new Regex("6C00610075006E006300680070006C0061007900");
				match = regex.Match(text);
				if (match.Success)
				{
					string replacement3 = "6D00610075006E006300680070006C0061007900";
					text = regex.Replace(text, replacement3, 1, match.Index);
					byte[] array3 = Utils.StringToByteArray(text);
					using (FileStream fileStream4 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream4.Write(array3, 0, array3.Length);
					}
				}
			}
			catch
			{
			}
			PatternStateEnum promoState = GetPromoState();
			Logs.L_4(S.Action.Promo, S.Action.PATCH, promoState == PatternStateEnum.Patched);
			return promoState;
		}

		public static PatternStateEnum PromoPatchOff()
		{
			try
			{
				PromoEnableAccessACL();
				byte[] input;
				using (FileStream fileStream = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string text = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("7A007000700073005F0041006E00640072006F00690064002E006A0073006F006E00");
				Match match = regex.Match(text);
				if (match.Success)
				{
					string replacement = "61007000700073005F0041006E00640072006F00690064002E006A0073006F006E00";
					text = regex.Replace(text, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(text);
					using (FileStream fileStream2 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
				else
				{
					regex = new Regex("6E00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00");
					match = regex.Match(text);
					if (match.Success)
					{
						string replacement2 = "6D00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00";
						text = regex.Replace(text, replacement2, 1, match.Index);
						byte[] array2 = Utils.StringToByteArray(text);
						using (FileStream fileStream3 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
						{
							fileStream3.Write(array2, 0, array2.Length);
						}
					}
				}
				regex = new Regex("6D00610075006E006300680070006C0061007900");
				match = regex.Match(text);
				if (match.Success)
				{
					string replacement3 = "6C00610075006E006300680070006C0061007900";
					text = regex.Replace(text, replacement3, 1, match.Index);
					byte[] array3 = Utils.StringToByteArray(text);
					using (FileStream fileStream4 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream4.Write(array3, 0, array3.Length);
					}
				}
			}
			catch
			{
			}
			PatternStateEnum promoState = GetPromoState();
			Logs.L_4(S.Action.Promo, S.Action.UNPATCH, promoState == PatternStateEnum.NotPatched);
			return promoState;
		}

		public static PatternStateEnum GetPromoState()
		{
			PatternStateEnum patternStateEnum = PatternStateEnum.Error;
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				new Stopwatch().Start();
				patternStateEnum = (new Regex("7A007000700073005F0041006E00640072006F00690064002E006A0073006F006E00").Match(input2).Success ? PatternStateEnum.Patched : ((!new Regex("61007000700073005F0041006E00640072006F00690064002E006A0073006F006E00").Match(input2).Success) ? PatternStateEnum.PatternNotFound : PatternStateEnum.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, patternStateEnum, patternStateEnum == PatternStateEnum.Patched || patternStateEnum == PatternStateEnum.NotPatched);
			if (patternStateEnum == PatternStateEnum.PatternNotFound)
			{
				patternStateEnum = GetPromoState4();
			}
			return patternStateEnum;
		}

		public static PatternStateEnum GetPromoState4()
		{
			PatternStateEnum patternStateEnum = PatternStateEnum.Error;
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				new Stopwatch().Start();
				patternStateEnum = (new Regex("6E00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00").Match(input2).Success ? PatternStateEnum.Patched : ((!new Regex("6D00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00").Match(input2).Success) ? PatternStateEnum.PatternNotFound : PatternStateEnum.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, patternStateEnum, patternStateEnum == PatternStateEnum.Patched || patternStateEnum == PatternStateEnum.NotPatched);
			return patternStateEnum;
		}

		public static PatternStateEnum UpdaterPatchOn()
		{
			try
			{
				Info.DownloadedUpdateFile = string.Empty;
				byte[] input;
				using (FileStream fileStream = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("63006800650063006B005F007500700067007200610064006500");
				Match match = regex.Match(input2);
				if (match.Success)
				{
					string replacement = "63006800650063006B002D007500700067007200610064006500";
					input2 = regex.Replace(input2, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
			}
			catch
			{
			}
			PatternStateEnum updaterState = GetUpdaterState();
			Logs.L_4(S.Action.Theme, S.Action.PATCH, updaterState == PatternStateEnum.Patched);
			return updaterState;
		}

		public static PatternStateEnum UpdaterPatchOff()
		{
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("63006800650063006B002D007500700067007200610064006500");
				Match match = regex.Match(input2);
				if (match.Success)
				{
					string replacement = "63006800650063006B005F007500700067007200610064006500";
					input2 = regex.Replace(input2, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
			}
			catch
			{
			}
			PatternStateEnum updaterState = GetUpdaterState();
			Logs.L_4(S.Action.Theme, S.Action.UNPATCH, updaterState == PatternStateEnum.NotPatched);
			return updaterState;
		}

		public static PatternStateEnum GetUpdaterState()
		{
			PatternStateEnum patternStateEnum = PatternStateEnum.Error;
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				patternStateEnum = (new Regex("63006800650063006B002D007500700067007200610064006500").Match(input2).Success ? PatternStateEnum.Patched : ((!new Regex("63006800650063006B005F007500700067007200610064006500").Match(input2).Success) ? PatternStateEnum.PatternNotFound : PatternStateEnum.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, patternStateEnum, patternStateEnum == PatternStateEnum.Patched || patternStateEnum == PatternStateEnum.NotPatched);
			return patternStateEnum;
		}

		public static void UpdaterDisable_2(bool Patch)
		{
			if (Patch)
			{
				Info.ManifestUrl = string.Empty;
				BsRegistry.Delete(BsRegistry.Forced, false);
				Logs.L_5(S.Action.UPDATER, Patch ? S.Action.PATCH : S.Action.UNPATCH, IsUpdaterDisabled_2);
			}
			else
			{
				string text = (Info.ManifestUrl = "http://cdn.bluestacks.com/updates/manifest_2.7.320.8504_gamemanager");
				Info.Forced = 0;
				Logs.L_5(S.Action.UPDATER, Patch ? S.Action.PATCH : S.Action.UNPATCH, text.Equals(Info.ManifestUrl) && Info.Forced == 0);
			}
		}

		public static PatternStateEnum ThemePatchOn()
		{
			try
			{
				string text = "";
				text = ((!Global.Instance.BlueStacks4Pre) ? RegistryManager.Instance.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] input;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("(28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}(6F|1928).{8})2C.{2}17");
				Match match = regex.Match(input2);
				if (match.Success)
				{
					string replacement = match.Groups[1].Value + "000017";
					input2 = regex.Replace(input2, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
			}
			catch
			{
			}
			PatternStateEnum themeState = GetThemeState();
			Logs.L_4(S.Action.Theme, S.Action.PATCH, themeState == PatternStateEnum.Patched);
			return themeState;
		}

		public static PatternStateEnum ThemePatchOff()
		{
			try
			{
				string text = "";
				text = ((!Global.Instance.BlueStacks4Pre) ? RegistryManager.Instance.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] input;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex("(28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}(6F|1928).{8})000017");
				Match match = regex.Match(input2);
				if (match.Success)
				{
					string replacement = match.Groups[1].Value + "2C0417";
					input2 = regex.Replace(input2, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
					}
				}
			}
			catch
			{
			}
			PatternStateEnum themeState = GetThemeState();
			Logs.L_4(S.Action.Theme, S.Action.UNPATCH, themeState == PatternStateEnum.NotPatched);
			return themeState;
		}

		public static PatternStateEnum GetThemeState()
		{
			PatternStateEnum patternStateEnum = PatternStateEnum.Error;
			try
			{
				string text = "";
				text = ((!Global.Instance.BlueStacks4Pre) ? RegistryManager.Instance.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] input;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				patternStateEnum = (new Regex("28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}(6F|1928).{8}000017").Match(input2).Success ? PatternStateEnum.Patched : ((!new Regex("28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}(6F|1928).{8}2C.{2}17").Match(input2).Success) ? PatternStateEnum.PatternNotFound : PatternStateEnum.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, patternStateEnum, patternStateEnum == PatternStateEnum.Patched || patternStateEnum == PatternStateEnum.NotPatched);
			return patternStateEnum;
		}

		public static bool PromoEnableAccessACL()
		{
			bool result = false;
			try
			{
				string text = Path.Combine(Info.ClientInstallDir, "Promo");
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				if (Directory.Exists(text))
				{
					string account = string.Format("{0}\\{1}", Environment.UserDomainName, Environment.UserName);
					Acl.RemoveDirectorySecurity(text, account, FileSystemRights.WriteData, AccessControlType.Deny);
				}
				result = true;
			}
			catch (Exception e)
			{
				Logs.E(S.Catch.Access, e);
			}
			return result;
		}

		public static bool PromoDisableAccessACL()
		{
			bool result = false;
			try
			{
				string text = Path.Combine(Info.ClientInstallDir, "Promo");
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				if (Directory.Exists(text))
				{
					FileInfo[] files = new DirectoryInfo(text).GetFiles("*.*", SearchOption.TopDirectoryOnly);
					for (int i = 0; i < files.Length; i++)
					{
						files[i].Delete();
					}
					string account = string.Format("{0}\\{1}", Environment.UserDomainName, Environment.UserName);
					Acl.AddDirectorySecurity(text, account, FileSystemRights.WriteData, AccessControlType.Deny);
					result = true;
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Catch.Access, e);
			}
			return result;
		}
	}
}
