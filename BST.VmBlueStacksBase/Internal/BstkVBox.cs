using System.Collections.Generic;
using System.Linq;
using BstkTypeLib;

namespace VmBlueStacksBase.Internal
{
	public class BstkVBox : BstkVBoxBase
	{
		public List<string> GetMachines()
		{
			return base.VirtualBox.Machines?.Where((IMachine m) => m.Accessible == 1).Select((IMachine m) => m.Name).ToList();
		}
	}
}
