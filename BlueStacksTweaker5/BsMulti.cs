using System.Collections.Generic;

namespace BlueStacksTweaker5
{
	internal class BsMulti
	{
		public string Name { get; set; }

		public string Oem { get; set; }

		public BsMulti(string name, string oem)
		{
			Name = name;
			Oem = oem;
		}

		public override bool Equals(object obj)
		{
			BsMulti bsMulti = obj as BsMulti;
			if (bsMulti != null)
			{
				return Oem == bsMulti.Oem;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return 1796821220 + EqualityComparer<string>.Default.GetHashCode(Oem);
		}
	}
}
