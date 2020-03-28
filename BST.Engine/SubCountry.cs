namespace Engine
{
	public class SubCountry
	{
		public string CountryCode { get; private set; }

		public string CountryCodeISO { get; private set; }

		public string CountryName { get; private set; }

		public string PhoneCode { get; private set; }

		public SubCountry(object countryCode, object countryCodeISO, object countryName, object phoneCode)
		{
			CountryCode = (string)countryCode;
			CountryCodeISO = (string)countryCodeISO;
			CountryName = (string)countryName;
			PhoneCode = phoneCode?.ToString();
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
