using System;
using System.Linq;
using System.Threading;
using BstkTypeLib;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmBlueStacks4.Internal
{
	internal class BlueStacks4VMCompress : IAnyVMCompress
	{
		private string name;

		private BlueStacks4VMInfoPath infoPath;

		private Logger log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsProgress> ProgressChanged;

		private void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public BlueStacks4VMCompress(string name)
		{
			this.name = name;
			infoPath = new BlueStacks4VMInfoPath(name);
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
			log.Info("Merge.Prepare:{0}", name);
			try
			{
				bstkVBoxLock = new BstkVBoxLock(name);
				IMedium medium = bstkVBoxLock.Machine.GetMedium("SATA", 1, 0);
				IMedium parent = medium.Parent;
				log.Debug("Child:{0}", medium.Name);
				log.Debug("Parent:{0}", parent.Name);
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
				bstkVBoxLock = new BstkVBoxLock(name);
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
			BstkVBoxLock bstkVBoxLock = new BstkVBoxLock(name);
			log.Info("Compress.Prepare:{0}", name);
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
			IMedium medium = new BstkVBoxNoLock(name).Machine.GetMedium("SATA", 1, 0);
			long num = 0L;
			while (medium.Parent != null)
			{
				num += medium.Size;
				medium = medium.Parent;
			}
			return num;
		}

		public void GetImage()
		{
			BstkVBoxShared bstkVBoxShared = new BstkVBoxShared(name);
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
			BlueStacks4VMAdb anyVMadb = new BlueStacks4VMAdb(name);
			log.Info("Zerofill.Prepare:{0}", name);
			long totalLength = GetTotalLength();
			Actions actions = new Actions(anyVMadb);
			long usedSpace = new DriveInfoExA("/data", actions).UsedSpace;
			long num = totalLength - usedSpace;
			string text = "/data/.zeroTmp";
			DirectoryExA.CreateDirectory(text, actions);
			int num2 = (int)Math.Floor((decimal)num / 16777216m);
			log.Debug(string.Format("Block count = {0} {1} {2}", usedSpace, totalLength, num2));
			log.Info("Zerofill.Start:{0}", name);
			for (int i = 0; i < num2; i++)
			{
				string arg = ".zeroBlock_" + Utils.RandomHEX(8);
				log.Debug(string.Format("{0}/{1}", i, num2));
				actions.RunAsRoot(string.Format("dd if=dev/zero of=\"{0}/{1}\" count=1 bs={2}", text, arg, 16777216), out var _);
				OnProgressChanged(this, new EventArgsProgress(i * 100 / num2));
			}
			log.Info("Zerofill.End:{0}", name);
			DirectoryExA.Delete(text, actions);
			log.Info("Zerofill.Remove:{0}", name);
		}
	}
}
