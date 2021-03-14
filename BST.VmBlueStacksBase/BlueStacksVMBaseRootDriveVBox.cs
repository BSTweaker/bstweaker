using System;
using System.IO;
using System.Linq;
using System.Threading;
using BstkTypeLib;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public class BlueStacksVMBaseRootDriveVBox : IBlueStacksVMRootDrive
	{
		protected readonly string name;

		protected readonly BlueStacksVMBaseInfoPath infoPath;

		private const string UUID_ROOT_VDI = "fca296ce-8268-4ed7-a57f-d32ec11ab304";

		private readonly string unlockedRootVdiName;

		private readonly string pathToUnlockedRoot;

		private readonly string pathToOriginalRoot;

		private readonly string pathToVbox;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsProgress> ProgressChanged;

		protected void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public BlueStacksVMBaseRootDriveVBox(string name, IAnyVMInfoPath infoPath)
		{
			this.name = name;
			this.infoPath = (BlueStacksVMBaseInfoPath)infoPath;
			pathToVbox = AnyVMMain.Instance.InfoPath.VboxMgrExe;
			pathToOriginalRoot = Path.Combine(RegistryManager.Instance.DataDir, BlueStacksVMBaseMain.DefaultName, "Root.vdi");
			unlockedRootVdiName = "Root_" + this.infoPath.Index.ToString() + ".vdi";
			pathToUnlockedRoot = Path.Combine(RegistryManager.Instance.DataDir, name, unlockedRootVdiName);
		}

		public bool CheckStopped(out uint pid)
		{
			BstkVBoxNoLock bstkVBoxNoLock = new BstkVBoxNoLock(name);
			pid = bstkVBoxNoLock.GetSessionPid;
			if (pid != 0)
			{
				return pid == uint.MaxValue;
			}
			return true;
		}

		public bool Unlock()
		{
			if (name == "Nougat32")
			{
				log.Fatal("Critical error. Master instance can't be unlocked");
				return false;
			}
			bool flag = false;
			BstkVBoxLock bstkVBoxLock = new BstkVBoxLock(name);
			try
			{
				log.Info("Root.Unlock.Start:{0}", name);
				log.Info("Root.Unlock.Unmount old:{0}", name);
				IMediumAttachment mediumAttachment = bstkVBoxLock.Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 0);
				if (mediumAttachment != null)
				{
					bstkVBoxLock.Machine.DetachDevice("SATA", 0, mediumAttachment.Device);
					bstkVBoxLock.Machine.SaveSettings();
				}
				log.Info("Root.Unlock.Clear old:{0}", name);
				bstkVBoxLock.VirtualBox.HardDisks.FirstOrDefault((IMedium m) => m.Name == unlockedRootVdiName)?.Close();
				FileExW.TryToDelete(pathToUnlockedRoot);
				IMedium medium = bstkVBoxLock.VirtualBox.OpenMedium(pathToOriginalRoot, (DeviceType)3, (AccessMode)1, 0);
				log.Info("Root.Unlock.Create new:{0}", name);
				IMedium medium2 = bstkVBoxLock.VirtualBox.CreateMedium("vdi", pathToUnlockedRoot, (AccessMode)2, (DeviceType)3);
				log.Info("Root.Unlock.Copy file:{0}", name);
				IProgress progress = medium.CloneToBase(medium2, new MediumVariant[1]);
				WaitProgress(progress);
				log.Info("Root.Unlock.Attach:{0}", name);
				bstkVBoxLock.Machine.AttachDevice("SATA", 0, 0, (DeviceType)3, medium2);
				bstkVBoxLock.Machine.SaveSettings();
				log.Info("Root.Unlock.Check:{0}", name);
				flag = medium2.Id == bstkVBoxLock.Machine.GetMedium("SATA", 0, 0).Id;
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			finally
			{
				bstkVBoxLock?.InternalCloseMachine();
			}
			log.Debug("Root.Unlock:{0}", flag);
			return flag;
		}

		private void WaitProgress(IProgress progress)
		{
			int num = -1;
			while (progress.Completed == 0)
			{
				if (progress.Percent != num)
				{
					log.Debug("Percent:{0}", progress.Percent);
					num = (int)progress.Percent;
					OnProgressChanged(this, new EventArgsProgress(num));
				}
				Thread.Sleep(100);
			}
		}

		public bool Lock()
		{
			bool flag = false;
			BstkVBoxLock bstkVBoxLock = null;
			try
			{
				bstkVBoxLock = new BstkVBoxLock(name);
				log.Info("Root.Lock.Start:{0}", name);
				log.Info("Root.Lock.Unmount old:{0}", name);
				IMediumAttachment mediumAttachment = bstkVBoxLock.Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 0);
				if (mediumAttachment != null)
				{
					bstkVBoxLock.Machine.DetachDevice("SATA", 0, mediumAttachment.Device);
					bstkVBoxLock.Machine.SaveSettings();
				}
				log.Info("Root.Lock.Mount original:{0}", name);
				IMedium medium = bstkVBoxLock.VirtualBox.OpenMedium(pathToOriginalRoot, (DeviceType)3, (AccessMode)1, 0);
				medium.Type = (MediumType)4;
				bstkVBoxLock.Machine.AttachDevice("SATA", 0, 0, (DeviceType)3, medium);
				bstkVBoxLock.Machine.SaveSettings();
				log.Info("Root.Lock.Remove old:{0}", name);
				bstkVBoxLock.VirtualBox.HardDisks.FirstOrDefault((IMedium m) => m.Name == unlockedRootVdiName)?.Close();
				FileExW.TryToDelete(pathToUnlockedRoot);
				log.Info("Root.Lock.Check:{0}", name);
				flag = "fca296ce-8268-4ed7-a57f-d32ec11ab304" == bstkVBoxLock.Machine.GetMedium("SATA", 0, 0).Id;
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			finally
			{
				bstkVBoxLock?.InternalCloseMachine();
			}
			log.Debug("Root.Lock:{0}", flag);
			return flag;
		}

		public bool CheckUnlock()
		{
			bool flag = false;
			try
			{
				string id = new BstkVBoxNoLock(name).Machine.GetMedium("SATA", 0, 0).Id;
				flag = "fca296ce-8268-4ed7-a57f-d32ec11ab304" != id;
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
