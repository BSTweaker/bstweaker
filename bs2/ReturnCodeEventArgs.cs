using System;

namespace bs2
{
	public class ReturnCodeEventArgs : EventArgs
	{
		public ReturnCode Code { get; private set; }

		public ReturnCodeEventArgs(ReturnCode code)
		{
			Code = code;
		}
	}
}
