using System.Collections.Generic;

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

		public bool IsExist()
		{
			return AdbTcp.Instance.SendMessage("stat \"" + base.FullName + "\" | grep Size", false).Contains("Size");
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
			AdbTcp.Instance.SendMessage("busybox chown " + text + " " + owner + "." + group + " \"" + base.FullName + "\"", false);
		}

		public void Chown(string owner, string group)
		{
			Chown(owner, group, false);
		}

		public void Chmod(string mode, bool recursive, bool dontSetExecute)
		{
			AdbTcp.Instance.SendMessage("chmod " + mode + " \"" + base.FullName + "\"", false);
			if (dontSetExecute)
			{
				string text = ((mode.Length == 4) ? mode.Substring(0, 1) : "");
				text += mode.Substring(1).Replace("7", "6").Replace("5", "4")
					.Replace("3", "2")
					.Replace("1", "0");
				AdbTcp.Instance.SendMessage("find \"" + base.FullName + "\" -type d -exec chmod " + mode + " {} \\;");
				AdbTcp.Instance.SendMessage("find \"" + base.FullName + "\" -type f -exec chmod " + text + " {} \\;");
			}
			else
			{
				string text2 = (recursive ? "-R" : "");
				AdbTcp.Instance.SendMessage("busybox chmod " + text2 + " " + mode + " \"" + base.FullName + "\"");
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
			AdbTcp.Instance.SendMessage("mv \"" + base.FullName + "\" \"" + newFullName + "\"", false);
		}

		public override void Delete()
		{
			if (base.Type == FileInfoEx_FolderFile_Enums.Folder)
			{
				AdbTcp.Instance.SendMessage("rm -rf \"" + base.FullName + "\"", false);
			}
			else
			{
				AdbTcp.Instance.SendMessage("rm -f \"" + base.FullName + "\"", false);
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
			string[] array = AdbTcp.Instance.SendMessage("du \"" + base.FullName + "\" | awk -F'\t' '{print $2}'").Split('\r', '\n');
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
