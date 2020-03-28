using System;
using System.Diagnostics;
using System.Threading;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseInfoProcess : IAnyVMInfoProcess
	{
		protected string name;

		private string lockNameHeadless;

		protected abstract IAnyVMInfoPath InfoPath { get; }

		public Process GetProcess
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Process GetHeadlessProcess
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool IsProcessRunning => ((Predicate<string>)((string lockName) =>
		{
			bool createdNew;
			using (new Mutex(true, lockName, out createdNew))
			{
				return !createdNew;
			}
		}))(GetClientInstanceLockName(name));

		public LDPlayerVMBaseInfoProcess(string name)
		{
			this.name = name;
		}

		private string GetClientInstanceLockName(string vmName)
		{
			if (lockNameHeadless == null)
			{
				lockNameHeadless = "Local\\" + InfoPath.CurrentVmDataDir.Replace("\\", "/") + "/leidian.vbox";
			}
			return lockNameHeadless;
		}
	}
}
