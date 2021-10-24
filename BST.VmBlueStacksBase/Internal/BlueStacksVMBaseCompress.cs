using System;
using System.Linq;
using System.Threading;
using BstkTypeLib;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public abstract class BlueStacksVMBaseCompress : IAnyVMCompress
	{
		private readonly BlueStacksVMBase vm;

		private readonly string _name;

		private Logger _log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsProgress> ProgressChanged;

		private void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public BlueStacksVMBaseCompress(BlueStacksVMBase vm)
		{
			this.vm = vm;
			_name = vm.Name;
		}

		private IMedium GetTargetMedium(IMedium medium)
		{
			IMedium parent = medium.Parent;
			if (parent.Children.Count() > 1 || (parent.Children.Count() == 1 && parent.Name == "Data.vdi"))
			{
				return medium;
			}
			return GetTargetMedium(parent);
		}

		public void Merging()
		{
			BstkVBoxLock bstkVBoxLock = null;
			_log.Info("Merge.Prepare:{0}", vm.Name);
			try
			{
				bstkVBoxLock = new BstkVBoxLock(vm.Name);
				IMedium medium = bstkVBoxLock.Machine.GetMedium("SATA", 1, 0);
				IMedium parent = medium.Parent;
				_log.Debug("Child:{0}", medium.Name);
				_log.Debug("Parent:{0}", parent.Name);
				if (!(parent.Name != "Data.vdi"))
				{
					return;
				}
				bstkVBoxLock.Machine.DetachDevice("SATA", 1, 0);
				bstkVBoxLock.Machine.SaveSettings();
				bstkVBoxLock.InternalCloseMachine();
				IProgress progress = medium.MergeTo(parent);
				int num = -1;
				while (progress.Completed == 0)
				{
					if (progress.Percent != num)
					{
						num = (int)progress.Percent;
						OnProgressChanged(this, new EventArgsProgress(num));
					}
					Thread.Sleep(100);
				}
				bstkVBoxLock = new BstkVBoxLock(vm.Name);
				bstkVBoxLock.Machine.AttachDevice("SATA", 1, 0, (DeviceType)3, parent);
				bstkVBoxLock.Machine.SaveSettings();
			}
			catch
			{
				throw;
			}
			finally
			{
				bstkVBoxLock?.InternalCloseMachine();
			}
		}

		public void Compress()
		{
			if (vm.InfoPath.CurrentVmDataDrive.EndsWith("vhd", StringComparison.OrdinalIgnoreCase))
			{
				Clone();
				return;
			}
			BstkVBoxLock bstkVBoxLock = new BstkVBoxLock(vm.Name);
			_log.Info("Compress.Prepare:{0}", vm.Name);
			try
			{
				IProgress progress = bstkVBoxLock.Machine.GetMedium("SATA", 1, 0).Compact();
				int num = -1;
				while (progress.Completed == 0)
				{
					if (progress.Percent != num)
					{
						num = (int)progress.Percent;
						OnProgressChanged(this, new EventArgsProgress(num));
					}
					Thread.Sleep(100);
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				bstkVBoxLock?.InternalCloseMachine();
			}
		}

		private long GetTotalLength()
		{
			IMedium medium = new BstkVBoxNoLock(vm.Name).Machine.GetMedium("SATA", 1, 0);
			long num = medium.Size;
			while (medium.Parent != null)
			{
				medium = medium.Parent;
				num += medium.Size;
			}
			return num;
		}

		public void GetImage()
		{
			BstkVBoxShared bstkVBoxShared = new BstkVBoxShared(vm.Name);
			try
			{
			}
			finally
			{
				bstkVBoxShared?.InternalCloseMachine();
			}
		}

		public void ZeroAdd()
		{
			_log.Info("Zerofill.Prepare:{0}", vm.Name);
			long totalLength = GetTotalLength();
			Actions actions = new Actions(vm.Adb);
			long usedSpace = new DriveInfoExA("/data", actions).UsedSpace;
			long length = new FileInfoExW(vm.InfoPath.CurrentVmDataDrive).Length;
			long num = Math.Max(totalLength, length);
			string text = "/data/.zeroTmp";
			DirectoryExA.CreateDirectory(text, actions);
			int num2 = (int)Math.Floor((decimal)num / 67108864m);
			_log.Debug(string.Format("Block count = {0} {1} {2}", usedSpace, totalLength, num2));
			_log.Info("Zerofill.Start:{0}", vm.Name);
			for (int i = 0; i < num2; i++)
			{
				string arg = ".zeroBlock_" + Utils.RandomHEX(8);
				actions.RunAsRoot(string.Format("dd if=dev/zero of=\"{0}/{1}\" count=1 bs={2}", text, arg, 67108864), out var _);
				OnProgressChanged(this, new EventArgsProgress(i * 100 / num2));
			}
			_log.Info("Zerofill.End:{0}", vm.Name);
			DirectoryExA.Delete(text, actions);
			_log.Info("Zerofill.Remove:{0}", vm.Name);
		}

		public bool Clone()
		{
			bool result = false;
			BstkVBoxLock bstkVBoxLock = new BstkVBoxLock(_name);
			string currentVmDataDrive = vm.InfoPath.CurrentVmDataDrive;
			string p = currentVmDataDrive.Replace(".vhd", ".") + Utils.RandomHEX(6) + ".compressed.vhd";
			string text = currentVmDataDrive.Replace(".vhd", ".") + Utils.RandomHEX(6) + ".bak.vhd";
			try
			{
				IMedium medium = bstkVBoxLock.VirtualBox.OpenMedium(currentVmDataDrive, (DeviceType)3, (AccessMode)2, 0);
				IMedium medium2 = bstkVBoxLock.VirtualBox.CreateMedium("VHD", p, (AccessMode)2, (DeviceType)3);
				_log.Info("Compress. Create compressed file:{0}", _name);
				IProgress progress = medium.CloneToBase(medium2, new MediumVariant[1]);
				WaitProgress(progress);
				IMediumAttachment mediumAttachment = bstkVBoxLock.Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 1);
				if (mediumAttachment != null)
				{
					_log.Info("Compress. Detach original file:{0}", _name);
					bstkVBoxLock.Machine.DetachDevice("SATA", 1, mediumAttachment.Device);
					bstkVBoxLock.Machine.SaveSettings();
				}
				_log.Info("Compress. Rename original file:{0}", _name);
				IProgress progress2 = medium.SetLocation(text);
				WaitProgress(progress2);
				_log.Info("Compress. Rename compressed file:{0}", _name);
				IProgress progress3 = medium2.SetLocation(currentVmDataDrive);
				WaitProgress(progress3);
				_log.Info("Compress. Attach compressed file:{0}", _name);
				bstkVBoxLock.Machine.AttachDevice("SATA", 1, 0, (DeviceType)3, medium2);
				bstkVBoxLock.Machine.SaveSettings();
				_log.Info("Compress. Check:{0}", _name);
				result = medium2.Id == bstkVBoxLock.Machine.GetMedium("SATA", 1, 0).Id;
				medium.Close();
				bstkVBoxLock.Machine.SaveSettings();
				FileExW.TryToDelete(text);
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
			_log.Info("Compress. Last Check:{0}", _name);
			return result;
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
	}
}
