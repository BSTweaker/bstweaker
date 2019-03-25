namespace bs2
{
	public class SubPhone
	{
		public string PhoneName { get; private set; }

		public string BuildId { get; private set; }

		public string SDK { get; private set; }

		public object BuildDisplayId { get; set; }

		public object BuildVersionIncremental { get; set; }

		public object BuildVersionRelease { get; set; }

		public object BuildVersionSecurity_patch { get; set; }

		public object BuildFlavor { get; set; }

		public object BuildProduct { get; set; }

		public object ProductModel { get; set; }

		public object ProductBrand { get; set; }

		public object ProductName { get; set; }

		public object ProductDevice { get; set; }

		public object ProductBoard { get; set; }

		public object ProductManufacturer { get; set; }

		public object BoardPlatform { get; set; }

		public object BuildDescription { get; set; }

		public object BuildFingerprint { get; set; }

		public object ComGoogleClientidbase { get; set; }

		public object Hardware { get; set; }

		public object BuildDate { get; set; }

		public object BuildDateUtc { get; set; }

		public object BuildUser { get; set; }

		public object BuildHost { get; set; }

		public object GsmVersionRilImpl { get; set; }

		public object SpecificProperties { get; set; }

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
