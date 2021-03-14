using System;
using System.IO;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseCompress : IAnyVMCompress
	{
		protected LDPlayerVMBase vm;

		private Logger log = LogManager.GetCurrentClassLogger();

		protected abstract IAnyVMInfoPath InfoPath { get; }

		protected abstract IAnyVMAdb Adb { get; }

		public event EventHandler<EventArgsProgress> ProgressChanged;

		private void OnProgressChanged(object sender, EventArgsProgress e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public LDPlayerVMBaseCompress(LDPlayerVMBase vm)
		{
			this.vm = vm;
		}

		public void Compress()
		{
			log.Info("Compress.Prepare:{0}", vm.Name);
			VMWare vMWare = new VMWare(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vmdiskmanager.exe"));
			vMWare.PercentChanged += (object o, EventArgsProgress e) =>
			{
				OnProgressChanged(this, new EventArgsProgress(e.Percent));
			};
			log.Info("Compress.Collect info:{0}", vm.Name);
			string currentVmDataDrive = InfoPath.CurrentVmDataDrive;
			log.Info("Compress.Start:{0}", vm.Name);
			string command = "-k \"" + currentVmDataDrive + "\"";
			if (!vMWare.SendCommand(command, out var output) || output.ToUpper().Contains("ERROR"))
			{
				throw new Exception(output);
			}
		}

		public void ZeroAdd()
		{
			log.Info("Zerofill.Prepare:{0}", vm.Name);
			long length = new FileInfoExW(InfoPath.CurrentVmDataDrive).Length;
			Actions actions = new Actions(Adb);
			long usedSpace = new DriveInfoExA("/data", actions).UsedSpace;
			long num = length - usedSpace;
			string text = "/data/.zeroTmp";
			DirectoryExA.CreateDirectory(text, actions);
			int num2 = (int)Math.Floor((decimal)num / 16777216m);
			log.Debug(string.Format("Block count = {0} {1} {2}", usedSpace, length, num2));
			log.Info("Zerofill.Start:{0}", vm.Name);
			for (int i = 0; i < num2; i++)
			{
				string arg = ".zeroBlock_" + Utils.RandomHEX(8);
				log.Debug(string.Format("{0}/{1}", i, num2));
				actions.RunAsRoot(string.Format("dd if=dev/zero of=\"{0}/{1}\" count=1 bs={2}", text, arg, 16777216), out var _);
				OnProgressChanged(this, new EventArgsProgress(i * 100 / num2));
			}
			log.Info("Zerofill.End:{0}", vm.Name);
			DirectoryExA.Delete(text, actions);
			log.Info("Zerofill.Remove:{0}", vm.Name);
		}
	}
}
