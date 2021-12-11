using System;
using System.IO;
using System.Linq;
using BstkTypeLib;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase.Internal
{
	public class BlueStacks5VMFactoryReset
	{
		private readonly string _name;

		private readonly BlueStacksVMBaseInfoPath _infoPath;

		private Logger _log = LogManager.GetCurrentClassLogger();

		public BlueStacks5VMFactoryReset(string name, IAnyVMInfoPath infoPath)
		{
			_name = name;
			_infoPath = (BlueStacksVMBaseInfoPath)infoPath;
		}

		public bool ReplaceDrive(int size)
		{
			bool result = false;
			BstkVBoxLock bstkVBoxLock = new BstkVBoxLock(_name);
			string text = _infoPath.CurrentVmDataDrive;
			if (string.IsNullOrEmpty(text))
			{
				text = Path.Combine(_infoPath.CurrentVmDataDir, "Data.vhd");
			}
			try
			{
				string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Drives", string.Format("Data_orig_vhd_{0}.zip", size));
				if (!File.Exists(text2))
				{
					throw new Exception("Critical error! File " + text2 + " is not exist");
				}
				_log.Info("Factory Reset.Remove an old drive:{0}", _name);
				IMediumAttachment mediumAttachment = bstkVBoxLock.Machine.GetMediumAttachmentsOfController("SATA").FirstOrDefault((IMediumAttachment m) => m.Port == 1);
				if (mediumAttachment != null)
				{
					bstkVBoxLock.Machine.DetachDevice("SATA", 1, mediumAttachment.Device);
					bstkVBoxLock.Machine.SaveSettings();
					mediumAttachment.Medium.Close();
				}
				FileExW.TryToDelete(text);
				_log.Info("Factory Reset.Please wait.Unziping a new drive:{0}", _name);
				new Zip().Extract(text2, _infoPath.CurrentVmDataDir);
				_log.Info("Factory Reset.Attach a new drive:{0}", _name);
				IMedium p = bstkVBoxLock.VirtualBox.OpenMedium(text, (DeviceType)3, (AccessMode)2, 1);
				bstkVBoxLock.Machine.AttachDevice("SATA", 1, 0, (DeviceType)3, p);
				bstkVBoxLock.Machine.SaveSettings();
				result = true;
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
			return result;
		}
	}
}
