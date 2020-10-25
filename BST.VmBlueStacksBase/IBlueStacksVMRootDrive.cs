using System;
using Helpers;

namespace VmBlueStacksBase
{
	public interface IBlueStacksVMRootDrive
	{
		event EventHandler<EventArgsProgress> ProgressChanged;

		bool Unlock();

		bool Lock();

		bool CheckUnlock();
	}
}
