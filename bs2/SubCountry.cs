namespace bs2
{
	public class SubCountry
	{
		public string CountryCode { get; private set; }

		public string CountryName { get; private set; }

		public SubCountry(object countryCode, object countryName)
		{
			CountryCode = (string)countryCode;
			CountryName = (string)countryName;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj is SubCountry)
			{
				return CountryCode == ((SubCountry)obj).CountryCode;
			}
			if (obj is string)
			{
				return CountryCode == (string)obj;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return CountryCode.GetHashCode();
		}
	}
}
