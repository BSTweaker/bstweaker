using System;
using System.Diagnostics;
using System.Threading;
using Helpers;
using VirtualMachines;

namespace VmMemu7.Internal
{
	internal class Memu7VMInfoProcess : IAnyVMInfoProcess
	{
		private readonly Memu7VM vm;

		private string lockNameHeadless;

		public Process GetHeadlessProcess => ProcessEx.GetProcessByParam(Memu7VMMainInfoPath.MemuHeadless, "--comment " + vm.Name + " --startvm");

		public Process GetProcess => ProcessEx.GetProcessByParam(Memu7VMMainInfoPath.Memu, " " + vm.Name + "\\s*$");

		public bool IsProcessRunning
		{
			get
			{
				Mutex result;
				bool flag = Mutex.TryOpenExisting(GetClientInstanceLockName(vm.Name), out result);
				result?.Dispose();
				Console.WriteLine(string.Format("{0}. {1}. Lock name: {2}={3}", DateTime.UtcNow.ToLongTimeString(), vm.Name, lockNameHeadless, flag));
				return flag;
			}
		}

		public Memu7VMInfoProcess(Memu7VM vm)
		{
			this.vm = vm;
		}

		private string GetClientInstanceLockName(string vmName)
		{
			if (lockNameHeadless == null)
			{
				lockNameHeadless = "Local\\" + vm.InfoPath.CurrentVmDataDir.Replace("\\", "/") + "/" + vmName + ".memu";
			}
			return lockNameHeadless;
		}
	}
}
