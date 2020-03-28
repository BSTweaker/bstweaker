using System;
using System.Diagnostics;
using System.Threading;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMInfoProcess : IAnyVMInfoProcess
	{
		private string name;

		private IAnyVMInfoPath path;

		private string lockNameHeadless;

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

		public Nox6VMInfoProcess(string name)
		{
			this.name = name;
			path = new Nox6VMInfoPath(name);
		}

		private string GetClientInstanceLockName(string vmName)
		{
			if (lockNameHeadless == null)
			{
				lockNameHeadless = "Local\\" + path.CurrentVmDataDir.Replace("\\", "/") + "/" + vmName + ".vbox";
			}
			return lockNameHeadless;
		}
	}
}
