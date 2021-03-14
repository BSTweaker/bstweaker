using System;
using System.IO;
using System.Threading;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public class BlueStacksVMBaseRootDriveHyperV : IBlueStacksVMRootDrive
	{
		protected readonly string name;

		protected readonly BlueStacksVMBaseInfoPath infoPath;

		private const string UUID_ROOT_VDI = "fca296ce-8268-4ed7-a57f-d32ec11ab304";

		private readonly string unlockedRootVdiName;

		private readonly string pathToUnlockedRoot;

		private readonly string pathToOriginalRoot;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsProgress> ProgressChanged;

		protected void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public BlueStacksVMBaseRootDriveHyperV(string name, IAnyVMInfoPath infoPath)
		{
			this.name = name;
			this.infoPath = (BlueStacksVMBaseInfoPath)infoPath;
			pathToOriginalRoot = Path.Combine(RegistryManager.Instance.DataDir, BlueStacksVMBaseMain.DefaultName, "Root.vhdx");
			unlockedRootVdiName = "Root_" + this.infoPath.Index.ToString() + ".vhdx";
			pathToUnlockedRoot = Path.Combine(RegistryManager.Instance.DataDir, name, unlockedRootVdiName);
		}

		public bool Unlock()
		{
			bool flag = false;
			try
			{
				BstkHyperV bstkHyperV = new BstkHyperV(name);
				log.Info("Root.Unlock.Start:{0}", name);
				log.Info("Root.Unlock.Clear old:{0}", name);
				FileExW.TryToDelete(pathToUnlockedRoot);
				log.Info("Root.Unlock.Copy file:{0}", name);
				FileMonitor fileMonitor = new FileMonitor();
				fileMonitor.ProgressChanged += (object o, EventArgsProgress e) =>
				{
					OnProgressChanged(this, e);
				};
				fileMonitor.Copy(new FileInfoExW(pathToOriginalRoot), new FileInfoExW(pathToUnlockedRoot), CancellationToken.None);
				if (!File.Exists(pathToUnlockedRoot))
				{
					throw new Exception("Copy file. Something wrong");
				}
				log.Info("Root.Unlock.Attach:{0}", name);
				bstkHyperV.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly = false;
				bstkHyperV.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.Path = pathToUnlockedRoot;
				bstkHyperV.Save();
				log.Info("Root.Unlock.Check:{0}", name);
				flag = CheckUnlock();
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			log.Debug("Root.Unlock:{0}", flag);
			return flag;
		}

		public bool Lock()
		{
			bool flag = false;
			try
			{
				BstkHyperV bstkHyperV = new BstkHyperV(name);
				log.Info("Root.Lock.Start:{0}", name);
				log.Info("Root.Lock.Mount original:{0}", name);
				bstkHyperV.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly = true;
				bstkHyperV.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.Path = pathToOriginalRoot;
				log.Info("Root.Lock.Remove old:{0}", name);
				FileExW.TryToDelete(pathToUnlockedRoot);
				log.Info("Root.Lock.Check:{0}", name);
				bstkHyperV.Save();
				flag = !CheckUnlock();
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			log.Debug("Root.Lock:{0}", flag);
			return flag;
		}

		public bool CheckUnlock()
		{
			bool flag = false;
			try
			{
				BstkHyperV bstkHyperV = new BstkHyperV(name);
				flag = File.Exists(pathToUnlockedRoot) && !bstkHyperV.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly;
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			log.Debug("Root.IsUnlocked:{0}", flag);
			return flag;
		}
	}
}
