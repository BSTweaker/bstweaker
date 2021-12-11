using System;
using System.Collections.Generic;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks5x64Hyper
{
	internal class BlueStacks5x64HyperVMMainInfoPath : BlueStacksVMBaseMainInfoPath
	{
		protected override Dictionary<SharedFolders, string> GetSharedFolder
		{
			get
			{
				Dictionary<SharedFolders, string> dictionary = new Dictionary<SharedFolders, string>();
				Bstk5HyperV bstk5HyperV = new Bstk5HyperV("Nougat64");
				if (bstk5HyperV.HcsSystem.VirtualMachine != null)
				{
					Share[] shares = bstk5HyperV.HcsSystem.VirtualMachine.Devices.Plan9.Shares;
					foreach (Share share in shares)
					{
						if (Enum.TryParse<SharedFolders>(share.Name, true, out var result))
						{
							dictionary[result] = share.Path;
						}
					}
				}
				return dictionary;
			}
		}
	}
}
