using System;
using System.Collections.Generic;
using VirtualMachines;
using VmBlueStacksBase;
using VmBlueStacksBase.Internal;

namespace VmBlueStacks4x64Hyper
{
	internal class BlueStacks4x64HyperVMMainInfoPath : BlueStacksVMBaseMainInfoPath
	{
		protected override Dictionary<SharedFolders, string> GetSharedFolder
		{
			get
			{
				Dictionary<SharedFolders, string> dictionary = new Dictionary<SharedFolders, string>();
				BstkHyperV bstkHyperV = new BstkHyperV(BlueStacksVMBaseMain.DefaultName);
				if (bstkHyperV.VirtualMachine != null)
				{
					Share[] shares = bstkHyperV.VirtualMachine.Devices.Plan9.Shares;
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
