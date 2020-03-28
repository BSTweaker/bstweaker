using System;
using VirtualMachines;

namespace FileEx
{
	public static class DirectoryExA
	{
		public static void CreateDirectory(string dirName, Actions actions)
		{
			if (!actions.RunAsRoot("busybox mkdir -m 771 -p \"" + dirName + "\" 2>/dev/null", out var _))
			{
				throw new Exception("Create directory error");
			}
		}

		public static void Delete(string dirName, Actions actions)
		{
			if (!actions.RunAsRoot("rm -rf \"" + dirName + "\" 2>/dev/null", out var _))
			{
				throw new Exception("Delete error");
			}
		}

		public static bool Exists(string path, Actions actions)
		{
			if (actions.RunAsRoot("busybox ls -ld \"" + path + "\"", out var answer))
			{
				return !answer.Contains("No such file or directory");
			}
			return false;
		}

		public static void Move(string sourceDirName, string destDirName, Actions actions)
		{
			if (!actions.RunAsRoot("mv \"" + sourceDirName + "\" \"" + destDirName + "\"", out var _))
			{
				throw new Exception("Move error");
			}
		}

		public static void Chmod(string path, string mode, bool recursively, Actions actions)
		{
			string text = (recursively ? " -R" : "");
			if (!actions.RunAsRoot("busybox chmod" + text + " " + mode + " \"" + path + "\"", out var _))
			{
				throw new Exception("Chmod error");
			}
		}

		public static void Chmod(string path, string modeDir, string modeFile, Actions actions)
		{
			if (!actions.RunAsRoot("find \"" + path + "\" -type d -exec chmod " + modeDir + " {} \\;", out var _) || !actions.RunAsRoot("find \"" + path + "\" -type f -exec chmod " + modeFile + " {} \\;", out var _))
			{
				throw new Exception("Chmod error");
			}
		}

		public static void Chown(string path, string owner, string group, bool recursively, Actions actions)
		{
			string text = (recursively ? " -R" : "");
			if (!actions.RunAsRoot("busybox chown" + text + " " + owner + "." + group + " \"" + path + "\"", out var _))
			{
				throw new Exception("Chown error");
			}
		}
	}
}
