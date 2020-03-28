using System;
using System.Diagnostics;
using System.Linq;
using NLog;
using VirtualBox;

namespace VmNox6
{
	public class Nox6VBoxBase
	{
		private Logger log = LogManager.GetCurrentClassLogger();

		private static object _syncLock = new object();

		private static IVirtualBoxClient VirtualBoxClient { get; set; }

		public IConsole Console { get; private set; }

		public IMachine Machine { get; private set; }

		public Session Session { get; private set; }

		public IVirtualBox VirtualBox { get; private set; }

		public int VmId { get; private set; }

		public uint GetSessionPid
		{
			get
			{
				if (Machine != null)
				{
					return Machine.SessionPID;
				}
				return 0u;
			}
		}

		protected Nox6VBoxBase()
		{
			lock (_syncLock)
			{
				try
				{
					if (VirtualBoxClient == null)
					{
						VirtualBoxClient = new VirtualBoxClientClass();
					}
					VirtualBox = VirtualBoxClient.VirtualBox;
				}
				catch (Exception value)
				{
					log.Error(value);
				}
			}
		}

		public void InternalCloseMachine()
		{
			if (Session != null && Session.State != SessionState.SessionState_Unlocked)
			{
				try
				{
					Session.UnlockMachine();
				}
				catch (Exception value)
				{
					log.Error(value);
				}
			}
		}

		protected void InternalOpenMachine(string vmName, LockType lockType)
		{
			Session = VirtualBoxClient.Session;
			IMachine machine = VirtualBox.FindMachine(vmName);
			if (lockType == LockType.LockType_VM && machine.SessionPID != 0 && machine.SessionPID != uint.MaxValue)
			{
				Process process = Process.GetProcesses().Where((Process p) => p.Id == machine.SessionPID).FirstOrDefault();
				log.Debug("Session is locked:{0}", process.ProcessName);
			}
			machine.LockMachine(Session, lockType);
			Console = Session.Console;
			Machine = Console.Machine;
		}

		protected void SetMachine(string vmName)
		{
			Machine = (VirtualBox.Machines as IMachine[])?.FirstOrDefault((IMachine vm) => vm.Accessible == 1 && vm.Name.Equals(vmName, StringComparison.OrdinalIgnoreCase));
		}
	}
}
