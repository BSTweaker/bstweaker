using System;

namespace bs
{
	public class Owner : IComparable
	{
		private int uID;

		private string name;

		private string u0_A;

		public string FullInfo
		{
			get
			{
				return UID + " - " + Name;
			}
		}

		public int UID
		{
			get
			{
				return uID;
			}
			set
			{
				uID = value;
			}
		}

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

		public string U0_A
		{
			get
			{
				if (UID > 10000)
				{
					return "u0_a" + (UID - 10000);
				}
				return Name;
			}
			set
			{
				u0_A = value;
			}
		}

		public Owner()
		{
		}

		public Owner(int UID, string Name)
		{
			uID = UID;
			name = Name;
		}

		public int CompareTo(object o)
		{
			Owner owner = o as Owner;
			if (owner == null)
			{
				return 0;
			}
			return UID.CompareTo(owner.UID);
		}

		public Owner(string U0_A)
		{
			u0_A = U0_A;
		}

		public bool IndexOf(Owner e)
		{
			return e.U0_A == u0_A;
		}
	}
}
