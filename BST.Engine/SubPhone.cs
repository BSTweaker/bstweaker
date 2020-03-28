namespace Engine
{
	public class SubPhone
	{
		public string PhoneName { get; private set; }

		public string BuildId { get; private set; }

		public string SDK { get; private set; }

		public string BuildDisplayId { get; set; }

		public string BuildVersionIncremental { get; set; }

		public string BuildVersionRelease { get; set; }

		public string BuildVersionSecurity_patch { get; set; }

		public string BuildFlavor { get; set; }

		public string BuildProduct { get; set; }

		public string ProductModel { get; set; }

		public string ProductBrand { get; set; }

		public string ProductName { get; set; }

		public string ProductDevice { get; set; }

		public string ProductBoard { get; set; }

		public string ProductManufacturer { get; set; }

		public string BoardPlatform { get; set; }

		public string BuildDescription { get; set; }

		public string BuildFingerprint { get; set; }

		public string ComGoogleClientidbase { get; set; }

		public string Hardware { get; set; }

		public string BuildDate { get; set; }

		public string BuildDateUtc { get; set; }

		public string BuildUser { get; set; }

		public string BuildHost { get; set; }

		public string GsmVersionRilImpl { get; set; }

		public string SpecificProperties { get; set; }

		public SubPhone(object phoneName, object buildId, object sdk)
		{
			PhoneName = (string)phoneName;
			BuildId = (string)buildId;
			SDK = (string)sdk;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj is SubPhone)
			{
				return PhoneName == ((SubPhone)obj).PhoneName;
			}
			if (obj is string)
			{
				return PhoneName == (string)obj;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return PhoneName.GetHashCode();
		}
	}
}
