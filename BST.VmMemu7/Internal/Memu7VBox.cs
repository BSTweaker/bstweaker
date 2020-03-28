using System.Collections.Generic;
using System.Linq;
using MemuHyperv;

namespace VmMemu7.Internal
{
	public class Memu7VBox : Memu7VBoxBase
	{
		public List<string> GetMachines()
		{
			return (base.VirtualBox.Machines as IMachine[])?.Where((IMachine m) => m.Accessible == 1).Select((IMachine m) => m.Name).ToList();
		}
	}
}
