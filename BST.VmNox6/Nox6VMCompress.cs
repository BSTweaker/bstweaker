using System;
using Helpers;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMCompress : IAnyVMCompress
	{
		private string name;

		public event EventHandler<EventArgsProgress> ProgressChanged;

		public Nox6VMCompress(string name)
		{
			this.name = name;
		}

		public void Compress()
		{
			throw new NotImplementedException();
		}

		public void ZeroAdd()
		{
			throw new NotImplementedException();
		}
	}
}
