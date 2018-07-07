using System;

namespace bs2
{
	[Serializable]
	public class ExceptionWithCode : Exception
	{
		public ReturnCode ErrorCode { get; }

		public ExceptionWithCode(ReturnCode rc)
		{
			ErrorCode = rc;
		}
	}
}
