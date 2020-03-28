namespace Engine
{
	public class SubOperator
	{
		public string OperatorCode { get; private set; }

		public string OperatorName { get; private set; }

		public string CountryCode { get; private set; }

		public string BstSerial { get; set; }

		public SubOperator(object operatorCode, object operatorName, object countryCode)
		{
			OperatorCode = (string)operatorCode;
			OperatorName = (string)operatorName;
			CountryCode = (string)countryCode;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj is SubOperator)
			{
				return OperatorCode == ((SubOperator)obj).OperatorCode;
			}
			if (obj is string)
			{
				return OperatorCode == (string)obj;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return OperatorCode.GetHashCode();
		}
	}
}
