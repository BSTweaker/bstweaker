using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using Helpers;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4VMInfoProcess : IAnyVMInfoProcess
	{
		private readonly BlueStacks4VM vm;

		private string lockName;

		private string lockNameBgp;

		public bool IsProcessRunning
		{
			get
			{
				Mutex result;
				return Mutex.TryOpenExisting(GetClientInstanceLockName(vm.Name), out result);
			}
		}

		public Process GetHeadlessProcess => ProcessEx.GetProcessByParam(BlueStacks4MainInfoPath.HD_Player, vm.Name + " -h");

		public Process GetProcess => ProcessEx.GetProcessByParam(BlueStacks4MainInfoPath.BlueStacks, vm.Name + "$");

		public BlueStacks4VMInfoProcess(BlueStacks4VM vm)
		{
			this.vm = vm;
		}

		private string GetClientInstanceLockName(string vmName)
		{
			if (lockNameBgp == null)
			{
				string arg = ((RegistryManager.Oem == "") ? "bgp" : Regex.Replace(RegistryManager.Oem, "^_", ""));
				lockNameBgp = string.Format("Global\\BlueStacks_Client_Instance_{0}{1}_Lock", vmName, arg);
			}
			return lockNameBgp;
		}
	}
}
