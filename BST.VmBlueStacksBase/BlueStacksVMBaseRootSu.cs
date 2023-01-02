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
	public class BlueStacksVMBaseRootSu
	{
		private readonly string name;

		private IAnyVMAdb vmAdb;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacksVMBaseRootSu(string name, IAnyVMAdb vmAdb)
		{
			this.name = name;
			this.vmAdb = vmAdb;
		}

		public bool PatchPie()
		{
			bool flag = false;
			Actions actions = new Actions(vmAdb);
			try
			{
				actions.RunAsNoRoot("setprop bst.config.bindmount 1", out var _, false);
				for (int i = 0; i < 10; i++)
				{
					actions.RunAsNoRoot("/system/xbin/su -c 'ls -l /system/xbin/su'", out var answer2);
					flag = answer2.Contains("root");
					if (!flag)
					{
						Thread.Sleep(100);
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			return flag;
		}

		public bool UnPatchPie()
		{
			bool flag = false;
			string fileName = "/system/xbin/su";
			Actions actions = new Actions(vmAdb);
			try
			{
				actions.RunAsNoRoot("setprop bst.config.bindmount 0", out var _, false);
				log.Info("Unpatch. Please wait...");
				for (int i = 0; i < 10; i++)
				{
					actions.RunAsNoRoot("ls -la /system/xbin/su", out var answer2);
					new FileInfoExA(fileName, actions);
					flag = answer2.Contains("No such file");
					if (!flag)
					{
						Thread.Sleep(1000);
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			return flag;
		}

		public bool Patch(dynamic suX86Source)
		{
			if (name.StartsWith("Pie") || name.StartsWith("Rvc"))
			{
				return PatchPie();
			}
			bool result = false;
			string text = ".tmp.bst." + Utils.RandomHEX(6);
			string text2 = Path.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderWindows(SharedFolders.BstSharedFolder), text);
			string fileName = PathExA.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderAndroid(SharedFolders.BstSharedFolder), text);
			string fileName2 = "/system/xbin/su";
			Actions actions = new Actions(vmAdb);
			try
			{
				PrepareSuX86(suX86Source, text2);
				FileInfoExA fileInfoExA = new FileInfoExA(fileName, actions);
				FileInfoExA fileInfoExA2 = new FileInfoExA(fileName2, actions);
				FileExA.Remount(actions);
				fileInfoExA.CopyTo(fileInfoExA2.FullName);
				fileInfoExA2.Chown(0, 0);
				fileInfoExA2.Chmod("6755");
				actions.RunAsNoRoot("/system/xbin/su -c 'ls -l /system/xbin/su'", out var answer);
				result = answer.Contains("root");
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			finally
			{
				FileExW.TryToDelete(text2);
			}
			return result;
		}

		public bool UnPatch()
		{
			if (name.StartsWith("Pie") || name.StartsWith("Rvc"))
			{
				return UnPatchPie();
			}
			bool result = false;
			string fileName = "/system/xbin/su";
			Actions actions = new Actions(vmAdb);
			try
			{
				FileInfoExA fileInfoExA = new FileInfoExA(fileName, actions);
				FileExA.Remount(actions);
				fileInfoExA.Delete();
				result = !fileInfoExA.Exists;
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			return result;
		}

		private void PrepareSuX86(string suX86Source, string pathWindowsTo)
		{
			FileExW.Copy(suX86Source, pathWindowsTo);
		}

		private void PrepareSuX86(byte[] suX86Source, string pathWindowsTo)
		{
			using (FileStream fileStream = new FileStream(pathWindowsTo, FileMode.Create, FileAccess.Write))
			{
				fileStream.Write(suX86Source, 0, suX86Source.Length);
			}
		}

		public bool InstallSuperSu(string pathToSuperSuApk)
		{
			bool result = false;
			string text = ".tmp.bst." + Utils.RandomHEX(6);
			string text2 = Path.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderWindows(SharedFolders.BstSharedFolder), text);
			string sourceFileName = PathExA.Combine(AnyVMMain.Instance.InfoPath.GetSharedFolderAndroid(SharedFolders.BstSharedFolder), text);
			string text3 = PathExA.Combine("/data/local/tmp", text);
			Actions actions = new Actions(vmAdb);
			try
			{
				FileExW.Copy(pathToSuperSuApk, text2);
				DirectoryExA.CreateDirectory("/data/local/tmp", actions);
				FileExA.Move(sourceFileName, text3, actions);
				actions.Uninstall("eu.chainfire.supersu");
				if (name.StartsWith("Pie") || name.StartsWith("Rvc"))
				{
					int size = (int)new FileInfoExA(text3, actions).Length;
					result = actions.InstallS(text3, size);
				}
				else
				{
					result = actions.Install(text3);
				}
			}
			catch (Exception ex)
			{
				log.Error(ex);
				log.Fatal(ex.Message);
			}
			finally
			{
				FileExW.TryToDelete(text2);
				FileExA.Delete(text3, actions);
			}
			return result;
		}

		public bool UpdateSuperSu(string pathToSuperSuApk)
		{
			return new SuperSu(name, new Actions(vmAdb)).SuperSuUpdateBinary(pathToSuperSuApk);
		}
	}
}
