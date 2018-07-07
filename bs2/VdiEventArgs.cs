using System;

namespace bs2
{
	public class VdiEventArgs : EventArgs
	{
		public bool Result { get; private set; }

		public VdiEnum vdiEnum { get; private set; }

		public VdiEventArgs(bool result, VdiEnum vdiEnum)
		{
			Result = result;
			this.vdiEnum = vdiEnum;
		}
	}
}
