using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace bs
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

		private static bool MakeRootNormal()
		{
			bool result = false;
			string path = Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk_orig);
			string empty = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					empty = File.ReadAllText(path);
					empty = empty.Replace("location=\"Root.vdi\" format=\"VDI\" type=\"Readonly\"", "location=\"Root.vdi\" format=\"VDI\" type=\"Normal\"");
					File.WriteAllText(Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk_prev), empty);
					File.WriteAllText(Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk), empty);
					result = true;
				}
				catch (Exception e)
				{
					Logs.E(S.Action.CREATE_ANDROID_BSTK, e);
				}
			}
			return result;
		}

		public static bool PreinstalledShortcuts(bool Patch)
		{
			bool flag = Adb.AdbConnected();
			if (Patch)
			{
				new Adb("shell \"" + Global.su0 + " rm -f /data/data/com.bluestacks.gamepophome/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run();
				flag &= string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " touch /data/data/com.bluestacks.gamepophome/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
				flag &= string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " chmod 440 /data/data/com.bluestacks.gamepophome/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
				flag &= string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " sqlite3 /data/data/com.bluestacks.gamepophome/databases/launcher.db 'DELETE from favorites;'\"", Adb.Redirect.RedirectStandardOutput).Run());
				new Adb("shell \"" + Global.su0 + " rm -rf /data/data/com.bluestacks.gamepophome/shared_prefs/com.uncube.launcher3.pref.shortcut.xml \"", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell \"" + Global.su0 + " killall -KILL com.bluestacks.gamepophome \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			else
			{
				new Adb("shell \"" + Global.su0 + " pm clear com.bluestacks.gamepophome \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			Logs.L_5(S.Action.PREINSTALLED_SHORTCUTS, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool FrontendBanner(bool Patch)
		{
			bool flag = Adb.AdbConnected();
			if (Patch)
			{
				new Adb("shell \"" + Global.su0 + " rm -f /data/data/com.bluestacks.home/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run();
				flag &= string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " touch /data/data/com.bluestacks.home/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
				flag &= string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " chmod 440 /data/data/com.bluestacks.home/files/APPS.json \"", Adb.Redirect.RedirectStandardOutput).Run());
			}
			else
			{
				new Adb("shell \"" + Global.su0 + " pm clear com.bluestacks.home \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			Logs.L_5(S.Action.FRONTEND_BANNER, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool DisablePurchase(bool Patch)
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " am force-stop " + S.APP.S2P, Adb.Redirect.RedirectStandardOutput).Run());
			new Adb("shell " + Global.su0 + " am force-stop " + S.APP.UncubeAccount, Adb.Redirect.RedirectStandardOutput).Run();
			if (Patch)
			{
				bool num = new Adb("shell " + Global.su0 + " pm block " + S.APP.UncubeAccount, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: true");
				bool flag2 = new Adb("shell " + Global.su0 + " pm block " + S.APP.S2P, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: true");
				flag = num || flag2;
			}
			else
			{
				bool num2 = new Adb("shell " + Global.su0 + " pm unblock " + S.APP.UncubeAccount, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: false");
				bool flag3 = new Adb("shell " + Global.su0 + " pm unblock " + S.APP.S2P, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: false");
				flag = num2 || flag3;
			}
			Logs.L_5(S.Action.WINDOW_OF_PURCHASE, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool GoogleSignin(bool Patch)
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " am force-stop " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run());
			flag = (Patch ? ((!Global.BlueStacks3N) ? (flag & new Adb("shell " + Global.su0 + " pm block " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: true")) : (flag & new Adb("shell " + Global.su0 + " pm disable " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run().Contains("new state: disabled"))) : ((!Global.BlueStacks3N) ? (flag & new Adb("shell " + Global.su0 + " pm unblock " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run().Contains("new blocked state: false")) : (flag & new Adb("shell " + Global.su0 + " pm enable " + S.APP.SETUPWIZARD, Adb.Redirect.RedirectStandardOutput).Run().Contains("new state: enabled"))));
			Logs.L_5(S.Action.GOOGLE_SIGN_IN, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool Root(bool Patch)
		{
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				if (Patch)
				{
					if (Global.BlueStacksAdb35Locked)
					{
						new Adb("shell \"wget; " + Global.su0 + " sed -i 's/wget,sync/wget,shell/' /data/downloads/.adbcmd\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
					}
					if (!File.Exists(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86)))
					{
						flag = false;
						MessageBox.Show(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86) + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
					}
					else
					{
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " mount -o remount,rw /", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " mount -o remount,rw /system", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " touch /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chown 2000.2000 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							string text = new Adb("push \"" + Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86) + "\" " + Global.anr + "/system/xbin/su", Adb.Redirect.RedirectStandardError).Run();
							if (text.Contains("No such file or directory") | text.Contains("Operation not permitted"))
							{
								try
								{
									File.Copy(Path.Combine(P.DIR.Tweaker.Utils, P.FILE.SU_X86), Path.Combine(P.DIR.BS.SharedFolder, P.FILE.SU_X86), true);
									string arg = string.Format("{0}/{1}", P.DIR.ANDROID_DIR.BstSharedFolder, P.FILE.SU_X86);
									text = new Adb(string.Format("shell \"{0} dd bs={1} if={2} of=/system/xbin/su\"", Global.su0, Global.DDBlockSize, arg), Adb.Redirect.RedirectStandardOutput).Run();
									if (File.Exists(Path.Combine(P.DIR.BS.SharedFolder, P.FILE.SU_X86)))
									{
										File.Delete(Path.Combine(P.DIR.BS.SharedFolder, P.FILE.SU_X86));
									}
								}
								catch
								{
								}
							}
							if (text.Contains("bytes"))
							{
								flag = true;
							}
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chown 0.0 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " chmod 06755 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
						}
						if (flag)
						{
							flag = new Adb("shell " + Global.su0 + " ls -l /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run().Contains("root");
						}
					}
				}
				else
				{
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " mount -o remount,rw /", Adb.Redirect.RedirectStandardOutput).Run());
					}
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " mount -o remount,rw /system", Adb.Redirect.RedirectStandardOutput).Run());
					}
					new Adb("shell \"" + Global.su0 + " rm -f /system/Check'\"", Adb.Redirect.RedirectStandardOutput).Run();
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " rm -f /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run());
					}
					if (flag)
					{
						flag = string.IsNullOrEmpty(new Adb("shell " + Global.su0 + " rm -f /system/bin/su", Adb.Redirect.RedirectStandardOutput).Run());
					}
					if (flag)
					{
						flag = new Adb("shell " + Global.su0 + " ls -l /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run().Contains("such file");
					}
				}
			}
			Logs.L_5(S.Action.ROOT, Patch ? S.Action.PATCH : S.Action.UNPATCH, flag);
			return flag;
		}

		public static bool RootRepair()
		{
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				new Adb("shell " + Global.su0 + " mount -o remount,rw /", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " mount -o remount,rw /system", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " dd if=/data/data/eu.chainfire.supersu/files/supersu.x86.pie.png of=/system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " dd if=/data/data/eu.chainfire.supersu/files/supersu.x86.pie.png of=/system/xbin/daemonsu", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " mkdir /system/bin/.ext", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " dd if=/data/data/eu.chainfire.supersu/files/supersu.x86.pie.png of=/system/bin/.ext/.su", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " chown 0.0 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " chmod 06755 /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " chown 0.0 /system/xbin/daemonsu", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " chmod 06755 /system/xbin/daemonsu", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " chown 0.0 /system/bin/.ext/.su", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " chmod 06755 /system/bin/.ext/.su", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " su --install", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " su --daemon&", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell " + Global.su0 + " setenforce 0", Adb.Redirect.RedirectStandardOutput).Run();
				flag = new Adb("shell " + Global.su0 + " ls -l /system/xbin/su", Adb.Redirect.RedirectStandardOutput).Run().Contains("root");
			}
			Logs.L_5(S.Action.RootRepair, flag);
			return flag;
		}

		public static PremiumState GetPremiumState()
		{
			PremiumState premiumState = PremiumState.Error;
			try
			{
				string text = "";
				text = ((!Global.BlueStacks4Pre) ? Info.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] array;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				premiumState = (new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(17)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(17)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)").Match(input, startat).Success ? PremiumState.Patched : ((!new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(16)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(16)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)").Match(input, startat).Success) ? PremiumState.PatternNotFound : PremiumState.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, premiumState, premiumState == PremiumState.Patched || premiumState == PremiumState.NotPatched);
			return premiumState;
		}

		public static void PremiumPatchOn()
		{
			bool flag = false;
			try
			{
				string text = "";
				text = ((!Global.BlueStacks4Pre) ? Info.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] array;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(16)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(16)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)");
				Match match = regex.Match(input, startat);
				List<Match> list = new List<Match>();
				while (match.Success)
				{
					Logs.L_4("000", match.Groups[1].Value + "16" + match.Groups[3].Value + "16" + match.Groups[5].Value);
					list.Add(match);
					match = match.NextMatch();
				}
				if (list.Count > 0)
				{
					int index = (Global.BlueStacks4Pre ? (list.Count - 1) : 0);
					string replacement = list[index].Groups[1].Value + "17" + list[index].Groups[3].Value + "17" + list[index].Groups[5].Value;
					input = regex.Replace(input, replacement, 1, list[index].Index);
					byte[] array2 = Utils.StringToByteArray(input);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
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
			flag = GetPremiumState() == PremiumState.Patched;
			Logs.L_4(S.Action.Premium, S.Action.PATCH, flag);
		}

		public static void PremiumPatchOff()
		{
			bool flag = false;
			try
			{
				string text = "";
				text = ((!Global.BlueStacks4Pre) ? Info.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] array;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("(027B.{8}72.{0,10}168C.{0,10}6F.{0,10}A5.{0,8}172E.{2})(17)(2A172A" + ".{0,10}027B.{8}72.{8}032D.{2})(17)(2B.{2}178C.{8}6F.{8}027B.{8}6F.{8}2A)");
				Match match = regex.Match(input, startat);
				if (match.Success)
				{
					string replacement = match.Groups[1].Value + "16" + match.Groups[3].Value + "16" + match.Groups[5].Value;
					input = regex.Replace(input, replacement, 1, match.Index);
					byte[] array2 = Utils.StringToByteArray(input);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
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
			flag = GetPremiumState() == PremiumState.NotPatched;
			Logs.L_4(S.Action.Premium, S.Action.UNPATCH, flag);
		}

		public static void PromoPatchOn()
		{
			bool flag = false;
			try
			{
				PromoDisableAccessACL();
				byte[] array;
				using (FileStream fileStream = new FileStream(Info.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string text = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("61007000700073005F0041006E00640072006F00690064002E006A0073006F006E00");
				Match match = regex.Match(text);
				if (match.Success)
				{
					string replacement = "7A007000700073005F0041006E00640072006F00690064002E006A0073006F006E00";
					text = regex.Replace(text, replacement, 1, match.Index);
					byte[] array2 = Utils.StringToByteArray(text);
					using (FileStream fileStream2 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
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
						byte[] array3 = Utils.StringToByteArray(text);
						using (FileStream fileStream3 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
						{
							fileStream3.Write(array3, 0, array3.Length);
						}
					}
				}
				regex = new Regex("6C00610075006E006300680070006C0061007900");
				match = regex.Match(text);
				if (match.Success)
				{
					string replacement3 = "6D00610075006E006300680070006C0061007900";
					text = regex.Replace(text, replacement3, 1, match.Index);
					byte[] array4 = Utils.StringToByteArray(text);
					using (FileStream fileStream4 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream4.Write(array4, 0, array4.Length);
					}
				}
			}
			catch
			{
			}
			flag = GetPromoState() == PromoState.Patched;
			Logs.L_4(S.Action.Promo, S.Action.PATCH, flag);
		}

		public static void PromoPatchOff()
		{
			bool flag = false;
			try
			{
				PromoEnableAccessACL();
				byte[] array;
				using (FileStream fileStream = new FileStream(Info.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string text = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("7A007000700073005F0041006E00640072006F00690064002E006A0073006F006E00");
				Match match = regex.Match(text);
				if (match.Success)
				{
					string replacement = "61007000700073005F0041006E00640072006F00690064002E006A0073006F006E00";
					text = regex.Replace(text, replacement, 1, match.Index);
					byte[] array2 = Utils.StringToByteArray(text);
					using (FileStream fileStream2 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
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
						byte[] array3 = Utils.StringToByteArray(text);
						using (FileStream fileStream3 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
						{
							fileStream3.Write(array3, 0, array3.Length);
						}
					}
				}
				regex = new Regex("6D00610075006E006300680070006C0061007900");
				match = regex.Match(text);
				if (match.Success)
				{
					string replacement3 = "6C00610075006E006300680070006C0061007900";
					text = regex.Replace(text, replacement3, 1, match.Index);
					byte[] array4 = Utils.StringToByteArray(text);
					using (FileStream fileStream4 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream4.Write(array4, 0, array4.Length);
					}
				}
			}
			catch
			{
			}
			flag = GetPromoState() == PromoState.NotPatched;
			Logs.L_4(S.Action.Promo, S.Action.UNPATCH, flag);
		}

		public static PromoState GetPromoState()
		{
			PromoState promoState = PromoState.Error;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Info.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				new Stopwatch().Start();
				promoState = (new Regex("7A007000700073005F0041006E00640072006F00690064002E006A0073006F006E00").Match(input).Success ? PromoState.Patched : ((!new Regex("61007000700073005F0041006E00640072006F00690064002E006A0073006F006E00").Match(input).Success) ? PromoState.PatternNotFound : PromoState.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, promoState, promoState == PromoState.Patched || promoState == PromoState.NotPatched);
			if (promoState == PromoState.PatternNotFound)
			{
				promoState = GetPromoState4();
			}
			return promoState;
		}

		public static PromoState GetPromoState4()
		{
			PromoState promoState = PromoState.Error;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Info.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				new Stopwatch().Start();
				promoState = (new Regex("6E00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00").Match(input).Success ? PromoState.Patched : ((!new Regex("6D00790061007000700073005F00630072006F00730073005F00700072006F006D006F00740069006F006E00").Match(input).Success) ? PromoState.PatternNotFound : PromoState.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, promoState, promoState == PromoState.Patched || promoState == PromoState.NotPatched);
			return promoState;
		}

		public static void UpdaterPatchOn()
		{
			bool flag = false;
			try
			{
				Info.DownloadedUpdateFile = string.Empty;
				byte[] array;
				using (FileStream fileStream = new FileStream(Info.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("63006800650063006B005F007500700067007200610064006500");
				Match match = regex.Match(input);
				if (match.Success)
				{
					string replacement = "63006800650063006B002D007500700067007200610064006500";
					input = regex.Replace(input, replacement, 1, match.Index);
					byte[] array2 = Utils.StringToByteArray(input);
					using (FileStream fileStream2 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
				}
			}
			catch
			{
			}
			flag = GetUpdaterState() == UpdaterState.Patched;
			Logs.L_4(S.Action.Theme, S.Action.PATCH, flag);
		}

		public static void UpdaterPatchOff()
		{
			bool flag = false;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Info.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("63006800650063006B002D007500700067007200610064006500");
				Match match = regex.Match(input);
				if (match.Success)
				{
					string replacement = "63006800650063006B005F007500700067007200610064006500";
					input = regex.Replace(input, replacement, 1, match.Index);
					byte[] array2 = Utils.StringToByteArray(input);
					using (FileStream fileStream2 = new FileStream(Info.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
				}
			}
			catch
			{
			}
			flag = GetUpdaterState() == UpdaterState.NotPatched;
			Logs.L_4(S.Action.Theme, S.Action.UNPATCH, flag);
		}

		public static UpdaterState GetUpdaterState()
		{
			UpdaterState updaterState = UpdaterState.Error;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Info.PartnerExePath, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				new Stopwatch().Start();
				updaterState = (new Regex("63006800650063006B002D007500700067007200610064006500").Match(input).Success ? UpdaterState.Patched : ((!new Regex("63006800650063006B005F007500700067007200610064006500").Match(input).Success) ? UpdaterState.PatternNotFound : UpdaterState.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, updaterState, updaterState == UpdaterState.Patched || updaterState == UpdaterState.NotPatched);
			return updaterState;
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

		public static void ThemePatchOn()
		{
			bool flag = false;
			try
			{
				string text = "";
				text = ((!Global.BlueStacks4Pre) ? Info.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] array;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("(28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}6F.{8})2C.{2}17");
				Match match = regex.Match(input);
				if (match.Success)
				{
					string replacement = match.Groups[1].Value + "000017";
					input = regex.Replace(input, replacement, 1, match.Index);
					byte[] array2 = Utils.StringToByteArray(input);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
				}
			}
			catch
			{
			}
			flag = GetThemeState() == ThemeState.Patched;
			Logs.L_4(S.Action.Theme, S.Action.PATCH, flag);
		}

		public static void ThemePatchOff()
		{
			bool flag = false;
			try
			{
				string text = "";
				text = ((!Global.BlueStacks4Pre) ? Info.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] array;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("(28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}6F.{8})000017");
				Match match = regex.Match(input);
				if (match.Success)
				{
					string replacement = match.Groups[1].Value + "2C0417";
					input = regex.Replace(input, replacement, 1, match.Index);
					byte[] array2 = Utils.StringToByteArray(input);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
				}
			}
			catch
			{
			}
			flag = GetThemeState() == ThemeState.NotPatched;
			Logs.L_4(S.Action.Theme, S.Action.UNPATCH, flag);
		}

		public static ThemeState GetThemeState()
		{
			ThemeState themeState = ThemeState.Error;
			try
			{
				string text = "";
				text = ((!Global.BlueStacks4Pre) ? Info.PartnerExePath : Path.Combine(Info.ClientInstallDir, P.FILE.DLL.Hd_Common));
				byte[] array;
				using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				themeState = (new Regex("28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}6F.{8}000017").Match(input).Success ? ThemeState.Patched : ((!new Regex("28.{8}51066F.{8}72.{8}6F.{8}2C.{2}066F.{8}72.{8}6F.{8}72.{8}6F.{8}2C.{2}17").Match(input).Success) ? ThemeState.PatternNotFound : ThemeState.NotPatched));
			}
			catch (Exception e)
			{
				Logs.E(S.Action.FIND_PATTERN, e);
			}
			Logs.L_00(S.Action.FIND_PATTERN, themeState, themeState == ThemeState.Patched || themeState == ThemeState.NotPatched);
			return themeState;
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
