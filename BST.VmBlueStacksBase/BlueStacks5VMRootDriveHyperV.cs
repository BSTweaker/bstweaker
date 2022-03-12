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
	public class BlueStacks5VMRootDriveHyperV : IBlueStacksVMRootDrive
	{
		protected readonly string name;

		protected readonly BlueStacksVMBaseInfoPath infoPath;

		private const string UUID_ROOT_VDI = "fca296ce-8268-4ed7-a57f-d32ec11ab304";

		private readonly string unlockedRootVdiName;

		private readonly string pathToUnlockedRoot;

		private readonly string pathToOriginalRoot;

		private readonly string pathToOriginalRootBak;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsProgress> ProgressChanged;

		protected void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public BlueStacks5VMRootDriveHyperV(string name, IAnyVMInfoPath infoPath)
		{
			this.name = name;
			this.infoPath = (BlueStacksVMBaseInfoPath)infoPath;
			string text = ".vhd";
			pathToOriginalRoot = Path.Combine(RegistryManager.Instance.DataDir, BlueStacksVMBaseMain.DefaultName, "Root" + text);
			pathToOriginalRootBak = Path.Combine(RegistryManager.Instance.DataDir, BlueStacksVMBaseMain.DefaultName, "Root" + text + ".bak");
			pathToUnlockedRoot = Path.Combine(RegistryManager.Instance.DataDir, name, "Root" + text);
		}

		public bool Unlock()
		{
			bool flag = false;
			try
			{
				Bstk5HyperV bstk5HyperV = new Bstk5HyperV(name);
				HcsSystem hcsSystem = bstk5HyperV.HcsSystem;
				log.Info("Root.Unlock.Start:{0}", name);
				bool flag2 = false;
				if (!File.Exists(pathToOriginalRootBak))
				{
					FileMonitor fileMonitor = new FileMonitor();
					fileMonitor.ProgressChanged += (object o, EventArgsProgress e) =>
					{
						OnProgressChanged(this, e);
					};
					fileMonitor.Copy(new FileInfoExW(pathToOriginalRoot), new FileInfoExW(pathToOriginalRootBak), CancellationToken.None);
					if (!File.Exists(pathToOriginalRootBak))
					{
						throw new Exception("Copy file to bak. Something wrong");
					}
					flag2 = true;
				}
				if (pathToOriginalRoot != pathToUnlockedRoot || !flag2)
				{
					log.Info("Root.Unlock.Clear old:{0}", name);
					FileExW.TryToDelete(pathToUnlockedRoot);
					log.Info("Root.Unlock.Copy file:{0}", name);
					FileMonitor fileMonitor2 = new FileMonitor();
					fileMonitor2.ProgressChanged += (object o, EventArgsProgress e) =>
					{
						OnProgressChanged(this, e);
					};
					fileMonitor2.Copy(new FileInfoExW(pathToOriginalRootBak), new FileInfoExW(pathToUnlockedRoot), CancellationToken.None);
					if (!File.Exists(pathToUnlockedRoot))
					{
						throw new Exception("Copy file. Something wrong");
					}
				}
				log.Info("Root.Unlock.Attach:{0}", name);
				hcsSystem.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly = false;
				hcsSystem.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.Path = pathToUnlockedRoot;
				bstk5HyperV.Save();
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
				Bstk5HyperV bstk5HyperV = new Bstk5HyperV(name);
				HcsSystem hcsSystem = bstk5HyperV.HcsSystem;
				log.Info("Root.Lock.Start:{0}", name);
				if (pathToOriginalRoot == pathToUnlockedRoot)
				{
					if (!File.Exists(pathToOriginalRootBak))
					{
						throw new Exception("Root.bak is not exist");
					}
					FileMonitor fileMonitor = new FileMonitor();
					fileMonitor.ProgressChanged += (object o, EventArgsProgress e) =>
					{
						OnProgressChanged(this, e);
					};
					fileMonitor.Copy(new FileInfoExW(pathToOriginalRootBak), new FileInfoExW(pathToOriginalRoot), CancellationToken.None);
					if (!File.Exists(pathToOriginalRoot))
					{
						throw new Exception("Copy file to bak. Something wrong");
					}
				}
				else
				{
					log.Info("Root.Lock.Remove old:{0}", name);
					FileExW.TryToDelete(pathToUnlockedRoot);
				}
				log.Info("Root.Lock.Mount original:{0}", name);
				hcsSystem.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly = true;
				hcsSystem.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.Path = pathToOriginalRoot;
				log.Info("Root.Lock.Check:{0}", name);
				bstk5HyperV.Save();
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
				HcsSystem hcsSystem = new Bstk5HyperV(name).HcsSystem;
				flag = Path.GetFullPath(hcsSystem.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.Path) == Path.GetFullPath(pathToUnlockedRoot) && !hcsSystem.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly;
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
