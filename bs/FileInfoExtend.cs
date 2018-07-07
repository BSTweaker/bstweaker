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

		private string name = "";

		private string fullName = "";

		private FileInfoExtend parent;

		private long length;

		private string sLength;

		private string attr;

		private string owner;

		private string group;

		private LeftRightEnums leftRigth;

		private TypeEnums type;

		public string Name
		{
			get
			{
				return name.Trim();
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

		public string FullName
		{
			get
			{
				return fullName.Trim();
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

		public object Clone()
		{
			return MemberwiseClone();
		}
	}
}
