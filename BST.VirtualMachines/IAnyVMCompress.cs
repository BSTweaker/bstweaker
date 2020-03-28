using System;
using Helpers;

namespace VirtualMachines
{
	public interface IAnyVMCompress
	{
		event EventHandler<EventArgsProgress> ProgressChanged;

		void ZeroAdd();

		void Compress();
	}
}
