using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase
{
	public class BlueStacksVMXposed
	{
		private const string BOOT_OAT_x86 = "/data/dalvik-cache/x86/system@framework@boot.oat";

		private const string BOOT_OAT_x64 = "/data/dalvik-cache/x86_64/system@framework@boot.oat";

		private const string PATTERN_PATCHED = "(69.{6}21.{2}d8.{4})(ff)(3d)";

		private const string PATTERN_NOT_PATCHED = "(69.{6}21.{2}d8.{4})(9c)(3d)";

		private readonly string _name;

		private readonly IAnyVMAdb _vmAdb;

		private readonly Logger _log = LogManager.GetCurrentClassLogger();

		public BlueStacksVMXposed(string name, IAnyVMAdb vmAdb)
		{
			_name = name;
			_vmAdb = vmAdb;
		}

		public bool Patch(int bitness)
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			FakeProgress(cancellationTokenSource.Token);
			bool flag = Patch("/data/dalvik-cache/x86/system@framework@boot.oat");
			if (bitness == 64)
			{
				flag &= Patch("/data/dalvik-cache/x86_64/system@framework@boot.oat");
			}
			cancellationTokenSource.Cancel();
			return flag;
		}

		private Task FakeProgress(CancellationToken token)
		{
			return Task.Run(() =>
			{
				int num = 0;
				while (!token.IsCancellationRequested)
				{
					_log.Info("Xposed.Please wait {0}", new string('.', ++num));
					if (num > 5)
					{
						num = 0;
					}
					Thread.Sleep(1000);
				}
			}, token);
		}

		private bool Patch(string bootOat)
		{
			bool result = false;
			try
			{
				Actions actions = new Actions(_vmAdb);
				actions.RunAsRoot("pm hide com.bluestacks.appmart", out var _, false);
				actions.RunAsRoot("xxd -p " + bootOat, out var answer2, false);
				answer2 = Regex.Replace(answer2, "\\s", "");
				if (Regex.Match(answer2, "(69.{6}21.{2}d8.{4})(9c)(3d)").Success)
				{
					return true;
				}
				if (Regex.Match(answer2, "(69.{6}21.{2}d8.{4})(ff)(3d)").Success)
				{
					answer2 = Regex.Replace(answer2, "(69.{6}21.{2}d8.{4})(ff)(3d)", (Match m) => m.Groups[1].Value + "9c" + m.Groups[3].Value);
					result = Apply(actions, bootOat, answer2);
				}
			}
			catch (Exception value)
			{
				_log.Error(value);
			}
			return result;
		}

		public bool UnPatch(int bitness)
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			FakeProgress(cancellationTokenSource.Token);
			bool flag = UnPatch("/data/dalvik-cache/x86/system@framework@boot.oat");
			if (bitness == 64)
			{
				flag &= UnPatch("/data/dalvik-cache/x86_64/system@framework@boot.oat");
			}
			cancellationTokenSource.Cancel();
			return flag;
		}

		private bool UnPatch(string bootOat)
		{
			bool result = false;
			try
			{
				Actions actions = new Actions(_vmAdb);
				actions.RunAsRoot("pm unhide com.bluestacks.appmart", out var _, false);
				actions.RunAsRoot("xxd -p " + bootOat, out var answer2, false);
				answer2 = Regex.Replace(answer2, "\\s", "");
				if (Regex.Match(answer2, "(69.{6}21.{2}d8.{4})(ff)(3d)").Success)
				{
					return true;
				}
				if (Regex.Match(answer2, "(69.{6}21.{2}d8.{4})(9c)(3d)").Success)
				{
					answer2 = Regex.Replace(answer2, "(69.{6}21.{2}d8.{4})(9c)(3d)", (Match m) => m.Groups[1].Value + "ff" + m.Groups[3].Value);
					result = Apply(actions, bootOat, answer2);
				}
			}
			catch (Exception value)
			{
				_log.Error(value);
			}
			return result;
		}

		private bool Apply(Actions actions, string bootOat, string boot)
		{
			bool result = false;
			string text = ".tmp.bst." + Utils.RandomHEX(6);
			string path = Path.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderWindows(SharedFolders.BstSharedFolder), text);
			string text2 = PathExA.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderAndroid(SharedFolders.BstSharedFolder), text);
			File.WriteAllText(path, boot);
			DirectoryExA.CreateDirectory("/data/local/tmp", actions);
			actions.RunAsRoot("cat " + text2 + " | xxd -p -r > /data/local/tmp/" + text, out var answer, false);
			if (string.IsNullOrEmpty(answer))
			{
				actions.RunAsRoot("mv /data/local/tmp/" + text + " " + bootOat, out var answer2, false);
				actions.RunAsRoot("chmod 644 " + bootOat, out var answer3, false);
				actions.RunAsRoot("chown 0.0 " + bootOat, out var answer4, false);
				result = string.IsNullOrEmpty(answer2) && string.IsNullOrEmpty(answer3) && string.IsNullOrEmpty(answer4);
			}
			FileExW.TryToDelete(path);
			return result;
		}

		public bool InstallXposed(string pathToSuperSuApk)
		{
			bool result = false;
			string text = ".tmp.bst." + Utils.RandomHEX(6);
			string text2 = Path.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderWindows(SharedFolders.BstSharedFolder), text);
			string sourceFileName = PathExA.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderAndroid(SharedFolders.BstSharedFolder), text);
			string text3 = PathExA.Combine("/data/local/tmp", text);
			Actions actions = new Actions(_vmAdb);
			try
			{
				FileExW.Copy(pathToSuperSuApk, text2);
				DirectoryExA.CreateDirectory("/data/local/tmp", actions);
				FileExA.Move(sourceFileName, text3, actions);
				actions.Uninstall("de.robv.android.xposed.installer");
				result = actions.Install(text3);
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				_log.Fatal(ex.Message);
			}
			finally
			{
				FileExW.TryToDelete(text2);
				FileExA.Delete(text3, actions);
			}
			return result;
		}

		public bool FlashXposed(string pathToZip)
		{
			bool result = false;
			string text = Utils.RandomHEX(6);
			string text2 = Path.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderWindows(SharedFolders.BstSharedFolder), ".tmp.bst." + text);
			string text3 = PathExA.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderAndroid(SharedFolders.BstSharedFolder), ".tmp.bst." + text);
			try
			{
				Actions actions = new Actions(_vmAdb);
				_log.Info("Xposed.Extract files:{0}", _name);
				new Zip().Extract(pathToZip, text2);
				_log.Info("Xposed.Flash:{0}", _name);
				actions.RunAsNoRoot("cd " + text3 + ";pwd;/system/xbin/bstk/su 0 sh flash-script.sh", out var answer, false);
				result = answer.EndsWith("Done");
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				_log.Fatal(ex.Message);
			}
			finally
			{
				DirectoryExW.TryToDelete(text2, true);
			}
			return result;
		}
	}
}
