using System;

namespace bs
{
	public class FileInfoExtend : ICloneable
	{
		public enum LeftRightEnums
		{
			Windows,
			Android
		}

		public enum TypeEnums
		{
			Folder,
			File
		}

		private string name;

		private string fullName;

		private FileInfoExtend parent;

		private long length;

		private string sLength;

		private string attr;

		private string owner;

		private string group;

		private FileInfoExtend summaryInfo;

		private LeftRightEnums leftRigth;

		private TypeEnums type;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public long Length
		{
			get
			{
				return length;
			}
			set
			{
				length = value;
			}
		}

		public string SLength
		{
			get
			{
				return sLength;
			}
			set
			{
				sLength = value;
			}
		}

		public string Attr
		{
			get
			{
				return attr;
			}
			set
			{
				attr = value;
			}
		}

		public string Owner
		{
			get
			{
				return owner;
			}
			set
			{
				owner = value;
			}
		}

		public string Group
		{
			get
			{
				return group;
			}
			set
			{
				group = value;
			}
		}

		public FileInfoExtend SummaryInfo
		{
			get
			{
				return summaryInfo;
			}
			set
			{
				summaryInfo = value;
			}
		}

		public string FullName
		{
			get
			{
				return fullName;
			}
			set
			{
				fullName = value;
			}
		}

		public FileInfoExtend Parent
		{
			get
			{
				return parent;
			}
			set
			{
				parent = value;
			}
		}

		public LeftRightEnums LeftRigth
		{
			get
			{
				return leftRigth;
			}
			set
			{
				leftRigth = value;
			}
		}

		public TypeEnums Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
			}
		}

		public void Chown(string Owner = null, string Group = null)
		{
			if (Owner == null)
			{
				Owner = this.Owner;
			}
			if (Group == null)
			{
				Group = this.Group;
			}
			new Adb("shell \"/system/xbin/bstk/su 0 chown " + Owner + "." + Group + " " + FullName + " \"", Adb.Redirect.RedirectStandardOutput).Run();
		}

		public void Chmod(string Mode)
		{
			new Adb("shell \"/system/xbin/bstk/su 0 chmod " + Mode + " " + FullName + " \"", Adb.Redirect.RedirectStandardOutput).Run();
		}

		public object Clone()
		{
			return MemberwiseClone();
		}
	}
}
