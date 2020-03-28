using System;
using NLog;
using VirtualMachines;

namespace FileEx
{
	public static class FileExA
	{
		public const int BLOCK_SIZE_DEFAULT = 16777216;

		private static Logger log = LogManager.GetCurrentClassLogger();

		public static void Remount(Actions actions)
		{
			if (!actions.RunAsRoot("mount -o remount,rw /system", out var answer))
			{
				throw new Exception("Remount error");
			}
			if (answer.Contains("read-only"))
			{
				throw new Exception("read-only");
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

		public static void Delete(string path, Actions actions)
		{
			if (!actions.RunAsRoot("rm -f \"" + path + "\" 2>/dev/null", out var _))
			{
				throw new Exception("Delete error");
			}
		}

		public static void Create(string path, Actions actions)
		{
			if (!actions.RunAsRoot("touch \"" + path + "\"", out var _))
			{
				throw new Exception("Create error");
			}
		}

		public static void Copy(string sourceFileName, string destFileName, Actions actions)
		{
			Copy(sourceFileName, destFileName, actions, out var _);
		}

		internal static void Open(string fileName, Actions actions)
		{
			bool flag = false;
			if (fileName.EndsWith(".apk"))
			{
				flag = actions.RunAsRoot("pm install -r \"" + fileName + "\"", out var _);
			}
			else
			{
				string text = "text/*";
				if (fileName.EndsWith(".png") || fileName.EndsWith(".jpg"))
				{
					text = "image/*";
				}
				flag = actions.RunAsRoot("am start -a android.intent.action.VIEW -d \"file://" + fileName + "\" -t " + text, out var _);
			}
			if (!flag)
			{
				throw new Exception("Open error");
			}
		}

		public static void Copy(string sourceFileName, string destFileName, Actions actions, out string answer)
		{
			if (!actions.RunAsRoot(string.Format("dd if=\"{0}\" of=\"{1}\" bs={2}", sourceFileName, destFileName, 16777216), out answer))
			{
				throw new Exception("Copy error");
			}
			if (!answer.Contains("bytes transferred") && !answer.Contains("copied"))
			{
				if (answer.Contains("No such file"))
				{
					if (answer.Contains("BstSharedFolder"))
					{
						log.Fatal("You have a critical problem with BlueStacks shared folders!!!");
					}
					throw new Exception(answer);
				}
				if (answer.Contains("Read-only"))
				{
					throw new Exception("Read-only");
				}
				if (answer.Contains("Killed"))
				{
					throw new Exception("Cancel");
				}
				throw new Exception("unknown error");
			}
			log.Debug("Copy " + destFileName + " success");
		}

		public static void Move(string sourceFileName, string destFileName, Actions actions)
		{
			if (!actions.RunAsRoot("mv \"" + sourceFileName + "\" \"" + destFileName + "\"", out var _))
			{
				throw new Exception("Move error");
			}
		}

		public static bool CreateHardLink(string sourceFileName, string destFileName, Actions actions)
		{
			if (actions.RunAsRoot("ln -f \"" + sourceFileName + "\" \"" + destFileName + "\"", out var answer))
			{
				return !answer.Contains("cannot create hard link");
			}
			return false;
		}

		public static bool CreateSymbolicLink(string sourceFileName, string destFileName, Actions actions)
		{
			if (actions.RunAsRoot("ln -s \"" + sourceFileName + "\" \"" + destFileName + "\"", out var answer))
			{
				return !answer.Contains("cannot create symbolic link");
			}
			return false;
		}

		public static void Chmod(string path, string mode, Actions actions)
		{
			if (!actions.RunAsRoot("chmod " + mode + " \"" + path + "\"", out var _))
			{
				throw new Exception("Chmod error");
			}
		}

		public static void Chown(string path, string owner, string group, Actions actions)
		{
			if (!actions.RunAsRoot("chown " + owner + "." + group + " \"" + path + "\"", out var _))
			{
				throw new Exception("Chown error");
			}
		}

		public static void Chown(string path, int uid, int guid, Actions actions)
		{
			Chown(path, uid.ToString(), guid.ToString(), actions);
		}

		public static void Chcon(string path, string context, Actions actions)
		{
			if (!actions.RunAsRoot("chcon " + context + " \"" + path + "\"", out var _))
			{
				throw new Exception("Chcon error");
			}
		}

		public static void Chattr(string path, string attr, Actions actions)
		{
			if (!actions.RunAsRoot("/cache/recovery/chattr " + attr + " \"" + path + "\" 2>/dev/null", out var _))
			{
				throw new Exception("Chattr error");
			}
		}
	}
}
