using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using Helpers;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4VMInfoProcess : IAnyVMInfoProcess
	{
		private readonly string name;

		private string lockName;

		private string lockNameBgp;

		public bool IsProcessRunning
		{
			get
			{
				Predicate<string> predicate = (string lockName) =>
				{
					bool createdNew;
					using (new Mutex(true, lockName, out createdNew))
					{
						return !createdNew;
					}
				};
				if (!predicate(GetClientInstanceLockNameBgp(name)))
				{
					return predicate(GetClientInstanceLockName(name));
				}
				return true;
			}
		}

		public Process GetHeadlessProcess => ProcessEx.GetProcessByParam(BlueStacks4MainInfoPath.HD_Player, name + " -h");

		public Process GetProcess => ProcessEx.GetProcessByParam(BlueStacks4MainInfoPath.BlueStacks, name + "$");

		public BlueStacks4VMInfoProcess(string name)
		{
			this.name = name;
		}

		private string GetClientInstanceLockName(string vmName)
		{
			if (lockName == null)
			{
				lockName = string.Format("Global\\BlueStacks_Client_Instance_{0}_Lock", vmName);
			}
			return lockName;
		}

		private string GetClientInstanceLockNameBgp(string vmName)
		{
			if (lockNameBgp == null)
			{
				string text = Regex.Replace(RegistryManager.Oem, "_bgp", "");
				lockNameBgp = string.Format("Global\\BlueStacks_Client_Instance_{0}{1}_Lock", vmName, "bgp" + text);
			}
			return lockNameBgp;
		}
	}
}
