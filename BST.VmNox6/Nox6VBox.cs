using System;
using System.Collections.Generic;
using System.Linq;
using VirtualBox;

namespace VmNox6
{
	public class Nox6VBox : Nox6VBoxBase
	{
		public List<string> GetMachines()
		{
			new List<string>();
			IMachine machine = (base.VirtualBox.Machines as IMachine[]).FirstOrDefault();
			_ = machine.Id;
			_ = machine.Name;
			return (base.VirtualBox.Machines as IMachine[])?.Where((IMachine m) => m.Accessible == 1 && m.Name.StartsWith("Nox", StringComparison.OrdinalIgnoreCase)).Select((IMachine m) => m.Name).ToList();
		}
	}
}
