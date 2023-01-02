using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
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
		private const string UUID_ROOT_VDI_NOUGAT_32 = "fca296ce-8268-4ed7-a57f-d32ec11ab304";

		private const string UUID_ROOT_VDI_NOUGAT_64 = "8b1f5139-76fc-483d-9b6a-41afed45d21f";

		private const string UUID_ROOT_VDI_PIE = "8e0166f0-8566-4448-a32b-b7142ff58539";

		private const string UUID_ROOT_VDI_RVC = "85c80f25-92fb-4c74-9a21-d7527e3eedcf";

		private const string RU_HELP = "https://4pda.to/forum/index.php?s=&showtopic=273806&view=findpost&p=105227909";

		private const string EN_HELP = "https://forum.xda-developers.com/t/bluestacks-tweaker-6-tool-for-modifing-bluestacks-2-3-3n-4-4-64-bit.3622681/post-84533469";

		protected readonly string _name;

		protected readonly BlueStacksVMBaseInfoPath _infoPath;

		protected readonly BlueStacksVMBaseInfo _info;

		private readonly string _uuidRootVdi;

		private readonly string _unlockedRootVdiName;

		private readonly string _pathToUnlockedRoot;

		private readonly string _pathToOriginalRoot;

		private readonly string pathToVbox;

		private readonly Logger _log = LogManager.GetCurrentClassLogger();

		private readonly string _rootExtension;

		public event EventHandler<EventArgsProgress> ProgressChanged;

		protected void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public BlueStacksVMBaseRootDriveVBox(string name, IAnyVMInfoPath infoPath, BlueStacksVMBaseInfo info)
		{
			_name = name;
			_infoPath = (BlueStacksVMBaseInfoPath)infoPath;
			_info = info;
			pathToVbox = AnyVMMain.Instance.InfoPath.VboxMgrExe;
			string path = "Android";
			if (name.StartsWith("Nougat"))
			{
				path = "Nougat" + info.Bitness.ToString();
				_uuidRootVdi = ((info.Bitness == 32) ? "fca296ce-8268-4ed7-a57f-d32ec11ab304" : "8b1f5139-76fc-483d-9b6a-41afed45d21f");
			}
			else if (name.StartsWith("Pie"))
			{
				path = "Pie64";
				_uuidRootVdi = "8e0166f0-8566-4448-a32b-b7142ff58539";
			}
			else if (name.StartsWith("Rvc"))
			{
				path = "Rvc64";
				_uuidRootVdi = "85c80f25-92fb-4c74-9a21-d7527e3eedcf";
			}
			else
			{
				_uuidRootVdi = "fca296ce-8268-4ed7-a57f-d32ec11ab304";
			}
			string path2 = Directory.GetFiles(Path.Combine(RegistryManager.Instance.DataDir, path), "Root.*", SearchOption.TopDirectoryOnly).FirstOrDefault();
			_rootExtension = Path.GetExtension(path2).Replace(".", "");
			_pathToOriginalRoot = Path.Combine(RegistryManager.Instance.DataDir, path, "Root." + _rootExtension);
			_unlockedRootVdiName = string.Format("Root_{0}.{1}", _infoPath.Index, _rootExtension);
			_pathToUnlockedRoot = Path.Combine(RegistryManager.Instance.DataDir, name, _unlockedRootVdiName);
		}

		public bool CheckStopped(out uint pid)
		{
			BstkVBoxNoLock bstkVBoxNoLock = new BstkVBoxNoLock(_name);
			pid = bstkVBoxNoLock.GetSessionPid;
			if (pid != 0)
			{
				return pid == uint.MaxValue;
			}
			return true;
		}

		private bool ShowCriticalMessage(string message)
		{
			return MessageBox.Show(message, "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button2) == DialogResult.OK;
		}

		public bool Unlock()
		{
			if (_name == "Nougat32" || _name == "Nougat64" || _name == "Pie64" || _name == "Rvc64")
			{
				string message = "Unlocking the Master instance at your own risk!";
				_log.Fatal(message);
				if (!ShowCriticalMessage(message))
				{
					return false;
				}
			}
			bool flag = false;
			BstkVBoxLock bstkVBoxLock = new BstkVBoxLock(_name);
			try
			{
				_log.Info("Root.Unlock.Start:{0}", _name);
				_log.Info("Root.Unlock.Unmount old:{0}", _name);
				IMediumAttachment mediumAttachment = bstkVBoxLock.Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 0);
				if (mediumAttachment != null)
				{
					bstkVBoxLock.Machine.DetachDevice("SATA", 0, mediumAttachment.Device);
					bstkVBoxLock.Machine.SaveSettings();
				}
				_log.Info("Root.Unlock.Clear old:{0}", _name);
				bstkVBoxLock.VirtualBox.HardDisks.FirstOrDefault((IMedium m) => m.Name == _unlockedRootVdiName)?.Close();
				FileExW.TryToDelete(_pathToUnlockedRoot);
				IMedium medium = bstkVBoxLock.VirtualBox.OpenMedium(_pathToOriginalRoot, (DeviceType)3, (AccessMode)1, 0);
				_log.Info("Root.Unlock.Create new:{0}", _name);
				IMedium medium2 = bstkVBoxLock.VirtualBox.CreateMedium(_rootExtension, _pathToUnlockedRoot, (AccessMode)2, (DeviceType)3);
				_log.Info("Root.Unlock.Copy file:{0}", _name);
				IProgress progress = medium.CloneToBase(medium2, new MediumVariant[1]);
				WaitProgress(progress);
				_log.Info("Root.Unlock.Attach:{0}", _name);
				bstkVBoxLock.Machine.AttachDevice("SATA", 0, 0, (DeviceType)3, medium2);
				bstkVBoxLock.Machine.SaveSettings();
				_log.Info("Root.Unlock.Check:{0}", _name);
				flag = medium2.Id == bstkVBoxLock.Machine.GetMedium("SATA", 0, 0).Id;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				_log.Fatal(ex.Message);
			}
			finally
			{
				bstkVBoxLock?.InternalCloseMachine();
			}
			_log.Debug("Root.Unlock:{0}", flag);
			return flag;
		}

		private void WaitProgress(IProgress progress)
		{
			int num = -1;
			while (progress.Completed == 0)
			{
				if (progress.Percent != num)
				{
					_log.Debug("Percent:{0}", progress.Percent);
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
				bstkVBoxLock = new BstkVBoxLock(_name);
				_log.Info("Root.Lock.Start:{0}", _name);
				_log.Info("Root.Lock.Unmount old:{0}", _name);
				IMediumAttachment mediumAttachment = bstkVBoxLock.Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 0);
				if (mediumAttachment != null)
				{
					bstkVBoxLock.Machine.DetachDevice("SATA", 0, mediumAttachment.Device);
					bstkVBoxLock.Machine.SaveSettings();
				}
				_log.Info("Root.Lock.Mount original:{0}", _name);
				IMedium medium = bstkVBoxLock.VirtualBox.OpenMedium(_pathToOriginalRoot, (DeviceType)3, (AccessMode)1, 0);
				medium.Type = (MediumType)4;
				bstkVBoxLock.Machine.AttachDevice("SATA", 0, 0, (DeviceType)3, medium);
				bstkVBoxLock.Machine.SaveSettings();
				_log.Info("Root.Lock.Remove old:{0}", _name);
				bstkVBoxLock.VirtualBox.HardDisks.FirstOrDefault((IMedium m) => m.Name == _unlockedRootVdiName)?.Close();
				FileExW.TryToDelete(_pathToUnlockedRoot);
				_log.Info("Root.Lock.Check:{0}", _name);
				flag = _uuidRootVdi == bstkVBoxLock.Machine.GetMedium("SATA", 0, 0).Id;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				_log.Fatal(ex.Message);
			}
			finally
			{
				bstkVBoxLock?.InternalCloseMachine();
			}
			_log.Debug("Root.Lock:{0}", flag);
			return flag;
		}

		public bool CheckUnlock()
		{
			bool flag = false;
			try
			{
				string id = new BstkVBoxNoLock(_name).Machine.GetMedium("SATA", 0, 0).Id;
				flag = _uuidRootVdi != id;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
				_log.Fatal(ex.Message);
			}
			_log.Debug("Root.IsUnlocked:{0}", flag);
			return flag;
		}
	}
}
