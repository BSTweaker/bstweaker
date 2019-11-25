using System;

namespace bs2
{
	public class Owner : IComparable
	{
		private string u0_A;

		public int UID { get; set; }

		public string Name { get; set; }

		public string FullInfo
		{
			get
			{
				return UID.ToString() + " - " + Name;
			}
		}

		public string U0_A
		{
			get
			{
				if (UID <= 10000)
				{
					return Name;
				}
				return "u0_a" + (UID - 10000).ToString();
			}
			set
			{
				u0_A = value;
			}
		}

		public Owner(string U0_A)
		{
			u0_A = U0_A;
		}

		public Owner(int UID, string Name)
		{
			this.UID = UID;
			this.Name = Name;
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

		public bool IndexOf(Owner e)
		{
			return e.U0_A == u0_A;
		}
	}
}
