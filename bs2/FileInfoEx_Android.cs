using System.Collections.Generic;
using bs;

namespace bs2
{
	public class FileInfoEx_Android : FileInfoEx, IFileInfoEx, IFileInfoExAndroid
	{
		public override string Name
		{
			get
			{
				int num = base.FullName.LastIndexOf('/') + 1;
				int length = base.FullName.Length - num;
				return base.FullName.Substring(num, length);
			}
		}

		public string Owner { get; private set; }

		public string Group { get; private set; }

		public string Attr { get; private set; }

		public bool IsExist
		{
			get
			{
				return new Adb(string.Format("shell \"/system/xbin/bstk/su 0 stat \\\"{0}\\\" | grep Size \"", base.FullName), Adb.Redirect.RedirectStandardOutput).Run().Contains("Size");
			}
		}

		public bool IsNotExist
		{
			get
			{
				return new Adb(string.Format("shell \"/system/xbin/bstk/su 0 stat \\\"{0}\\\" \"", base.FullName), Adb.Redirect.RedirectStandardOutput).Run().Contains("No such");
			}
		}

		public FileInfoEx_Android(FileInfoEx_FolderFile_Enums type, string fullPath, string owner, string group, string attr)
		{
			base.Type = type;
			base.FullName = fullPath.Trim();
			Owner = owner;
			Group = group;
			Attr = attr;
		}

		public FileInfoEx_Android(FileInfoEx_FolderFile_Enums type, string fullPath, string owner, string group)
			: this(type, fullPath, owner, group, "0755")
		{
		}

		public FileInfoEx_Android(FileInfoEx_FolderFile_Enums type, string fullPath)
			: this(type, fullPath, "0", "0", "0755")
		{
		}

		public void Chown(string owner, string group, bool recursive)
		{
			string text = (recursive ? "-R" : "");
			new Adb(string.Format("shell \"/system/xbin/bstk/su 0 busybox chown {0} {1}.{2} \\\"{3}\\\" \"", text, owner, group, base.FullName), Adb.Redirect.RedirectStandardOutput).Run();
		}

		public void Chown(string owner, string group)
		{
			Chown(owner, group, false);
		}

		public void Chmod(string mode, bool recursive, bool dontSetExecute)
		{
			new Adb(string.Format("shell \"/system/xbin/bstk/su 0 chmod {0} \\\"{1}\\\" \"", mode, base.FullName), Adb.Redirect.RedirectStandardOutput).Run();
			if (dontSetExecute)
			{
				string text = ((mode.Length == 4) ? mode.Substring(0, 1) : "");
				text += mode.Substring(1).Replace("7", "6").Replace("5", "4")
					.Replace("3", "2")
					.Replace("1", "0");
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 find \\\"{0}\\\" -type d -exec chmod {1} ", base.FullName, mode) + "{} \\; \"", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 find \\\"{0}\\\" -type f -exec chmod {1} ", base.FullName, text) + "{} \\; \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			else
			{
				string arg = (recursive ? "-R" : "");
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 busybox chmod {0} {1} \\\"{2}\\\" \"", arg, mode, base.FullName), Adb.Redirect.RedirectStandardOutput).Run();
			}
		}

		public void Chmod(string mode, bool recursive)
		{
			Chmod(mode, recursive, false);
		}

		public void Chmod(string mode)
		{
			Chmod(mode, false);
		}

		public void RenameTo(string newFullName)
		{
			new Adb(string.Format("shell \"/system/xbin/bstk/su 0 mv \\\"{0}\\\" \\\"{1}\\\" \"", base.FullName, newFullName), Adb.Redirect.RedirectStandardOutput).Run();
		}

		public override void Delete()
		{
			if (base.Type == FileInfoEx_FolderFile_Enums.Folder)
			{
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 rm -rf \\\"{0}\\\" \"", base.FullName), Adb.Redirect.RedirectStandardError).Run();
			}
			else
			{
				new Adb(string.Format("shell \"/system/xbin/bstk/su 0 rm -f \\\"{0}\\\" \"", base.FullName), Adb.Redirect.RedirectStandardError).Run();
			}
		}

		public override string GetPathRoot()
		{
			return base.FullName.Substring(0, base.FullName.Length - Name.Length);
		}

		public List<string> GetSubFolders()
		{
			string fullName = base.FullName;
			List<string> list = new List<string> { Name };
			string[] array = new Adb(string.Format("shell \"/system/xbin/bstk/su 0 du \\\"{0}\\\" | awk -F'\t' '{{print $2}}' \"", base.FullName), Adb.Redirect.RedirectStandardOutput).Run().Split('\r', '\n');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && text.Length > base.FullName.Length)
				{
					list.Add(Name + text.Substring(base.FullName.Length));
				}
			}
			return list;
		}
	}
}
