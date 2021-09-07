using System;
using System.IO;
using System.Text.RegularExpressions;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase
{
	public class BlueStacksVMXposed
	{
		private const string BOOT_OAT = "/data/dalvik-cache/x86/system@framework@boot.oat";

		private const string PATTERN_PATCHED = "(69.{6}21.{2}d8.{4})(ff)(3d)";

		private const string PATTERN_NOT_PATCHED = "(69.{6}21.{2}d8.{4})(9c)(3d)";

		private readonly string _name;

		private IAnyVMAdb _vmAdb;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacksVMXposed(string name, IAnyVMAdb vmAdb)
		{
			_name = name;
			_vmAdb = vmAdb;
		}

		public bool Patch()
		{
			bool result = false;
			try
			{
				Actions actions = new Actions(_vmAdb);
				actions.RunAsRoot("xxd -p /data/dalvik-cache/x86/system@framework@boot.oat", out var answer, false);
				answer = Regex.Replace(answer, "\\s", "");
				if (Regex.Match(answer, "(69.{6}21.{2}d8.{4})(9c)(3d)").Success)
				{
					return true;
				}
				if (Regex.Match(answer, "(69.{6}21.{2}d8.{4})(ff)(3d)").Success)
				{
					answer = Regex.Replace(answer, "(69.{6}21.{2}d8.{4})(ff)(3d)", (Match m) => m.Groups[1].Value + "9c" + m.Groups[3].Value);
					result = Apply(actions, answer);
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}

		public bool UnPatch()
		{
			bool result = false;
			try
			{
				Actions actions = new Actions(_vmAdb);
				actions.RunAsRoot("xxd -p /data/dalvik-cache/x86/system@framework@boot.oat", out var answer, false);
				answer = Regex.Replace(answer, "\\s", "");
				if (Regex.Match(answer, "(69.{6}21.{2}d8.{4})(ff)(3d)").Success)
				{
					return true;
				}
				if (Regex.Match(answer, "(69.{6}21.{2}d8.{4})(9c)(3d)").Success)
				{
					answer = Regex.Replace(answer, "(69.{6}21.{2}d8.{4})(9c)(3d)", (Match m) => m.Groups[1].Value + "ff" + m.Groups[3].Value);
					result = Apply(actions, answer);
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}

		private bool Apply(Actions actions, string boot)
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
				actions.RunAsRoot("mv /data/local/tmp/" + text + " /data/dalvik-cache/x86/system@framework@boot.oat", out var answer2, false);
				actions.RunAsRoot("chmod 644 /data/dalvik-cache/x86/system@framework@boot.oat", out var answer3, false);
				actions.RunAsRoot("chown 0.0 /data/dalvik-cache/x86/system@framework@boot.oat", out var answer4, false);
				result = string.IsNullOrEmpty(answer2) && string.IsNullOrEmpty(answer3) && string.IsNullOrEmpty(answer4);
			}
			FileExW.TryToDelete(path);
			return result;
		}
	}
}
