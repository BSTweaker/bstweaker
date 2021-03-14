using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using Helpers;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseInfoProcess : IAnyVMInfoProcess
	{
		protected readonly BlueStacksVMBase vm;

		private string lockName;

		protected string lockNameHeadless;

		public bool IsProcessRunning
		{
			get
			{
				Mutex result;
				return Mutex.TryOpenExisting(GetClientInstanceLockName(vm.Name), out result);
			}
		}

		public Process GetHeadlessProcess => ProcessEx.GetProcessByParam(BlueStacksVMBaseMainInfoPath.HD_Player, vm.Name + " -h");

		public Process GetProcess => ProcessEx.GetProcessByParam(BlueStacksVMBaseMainInfoPath.BlueStacks, vm.Name + "$");

		public BlueStacksVMBaseInfoProcess(BlueStacksVMBase vm)
		{
			this.vm = vm;
		}

		protected virtual string GetClientInstanceLockName(string vmName)
		{
			if (lockNameHeadless == null)
			{
				string arg = ((RegistryManager.Oem == "") ? "bgp" : Regex.Replace(RegistryManager.Oem, "^_", ""));
				lockNameHeadless = string.Format("Global\\BlueStacks_Client_Instance_{0}{1}_Lock", vmName, arg);
			}
			return lockNameHeadless;
		}
	}
}
