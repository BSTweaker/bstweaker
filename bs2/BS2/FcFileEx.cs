using System.IO;
using bs;

namespace BS2
{
	public class FcFileEx
	{
		private FileCommander _main;

		private FileInfoExtend _fileInfo;

		public FcFileEx(FileInfoExtend fileInfo)
		{
			_main = new FileCommander();
			_fileInfo = fileInfo;
		}

		public void RenameTo(string newFullName)
		{
			new Adb(string.Format("shell \"/system/xbin/bstk/su 0 mv \\\"{0}\\\" \\\"{1}\\\" \"", _fileInfo.FullName, newFullName), Adb.Redirect.RedirectStandardOutput).Run();
		}

		public void Delete()
		{
			if (_fileInfo.LeftRigth == FileInfoExtend.LeftRightEnums.Android)
			{
				if (_fileInfo.Type == FileInfoExtend.TypeEnums.Folder)
				{
					new Adb(string.Format("shell \"/system/xbin/bstk/su 0 rm -rf \\\"{0}\\\" \"", _fileInfo.FullName), Adb.Redirect.RedirectStandardError).Run();
				}
				else
				{
					new Adb(string.Format("shell \"/system/xbin/bstk/su 0 rm -f \\\"{0}\\\" \"", _fileInfo.FullName), Adb.Redirect.RedirectStandardError).Run();
				}
			}
			if (_fileInfo.LeftRigth != FileInfoExtend.LeftRightEnums.Windows)
			{
				return;
			}
			if (_fileInfo.Type == FileInfoExtend.TypeEnums.Folder)
			{
				try
				{
					if (Directory.Exists(_fileInfo.FullName))
					{
						Directory.Delete(_fileInfo.FullName, true);
					}
					return;
				}
				catch
				{
					return;
				}
			}
			try
			{
				if (File.Exists(_fileInfo.FullName))
				{
					File.Delete(_fileInfo.FullName);
				}
			}
			catch
			{
			}
		}

		public void Chmod(string mode, bool recursive = true, bool dontSetExecute = false)
		{
			new Adb(string.Format("shell \"/system/xbin/bstk/su 0 chmod {0} \\\"{1}\\\" \"", mode, _fileInfo.FullName), Adb.Redirect.RedirectStandardOutput).Run();
			if (dontSetExecute)
			{
				string text = ((mode.Length == 4) ? mode.Substring(0, 1) : "");
				text += mode.Substring(1).Replace("7", "6").Replace("5", "4")
					.Replace("3", "2")
					.Replace("1", "0");
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 find \\\"{0}\\\" -type d -exec chmod {1} ", _fileInfo.FullName, mode) + "{} \\; \"", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 find \\\"{0}\\\" -type f -exec chmod {1} ", _fileInfo.FullName, text) + "{} \\; \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			else
			{
				string arg = (recursive ? "-R" : "");
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 busybox chmod {0} {1} \\\"{2}\\\" \"", arg, mode, _fileInfo.FullName), Adb.Redirect.RedirectStandardOutput).Run();
			}
		}

		public void Chown(string owner = null, string group = null, bool recursive = false)
		{
			if (owner == null)
			{
				owner = _fileInfo.Owner;
			}
			if (group == null)
			{
				group = _fileInfo.Group;
			}
			string text = (recursive ? "-R" : "");
			new Adb(string.Format("shell \"/system/xbin/bstk/su 0 busybox chown {0} {1}.{2} \\\"{3}\\\" \"", text, owner, group, _fileInfo.FullName), Adb.Redirect.RedirectStandardOutput).Run();
		}

		public new string ToString()
		{
			return _fileInfo.FullName;
		}
	}
}
