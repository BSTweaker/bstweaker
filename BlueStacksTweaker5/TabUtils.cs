using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using bs;
using bs2;
using BS2;

namespace BlueStacksTweaker5
{
	public class TabUtils
	{
		private class Vdi
		{
			public string FileName { get; set; }

			public string Size { get; set; }
		}

		private class CopyArg
		{
			public string Name;

			public string Partition;
		}

		private static MainForm main;

		public TabUtils(MainForm Main)
		{
			main = Main;
			for (int i = 0; i < main.checkedListBoxCompress.Items.Count; i++)
			{
				main.checkedListBoxCompress.SetItemChecked(i, true);
			}
			main.tabPageUtils.Enter += TabPageUtils_Enter;
			main.comboBoxSDCardSizes.DataSource = GetVdi(VdiEnum.SDCard);
			main.comboBoxSDCardSizes.ValueMember = "FileName";
			main.comboBoxSDCardSizes.DisplayMember = "Size";
			main.comboBoxSDCardSizes.SelectedValue = "SDCard016.vdi.gz";
			main.comboBoxDataSizes.DataSource = GetVdi(VdiEnum.Data);
			main.comboBoxDataSizes.ValueMember = "FileName";
			main.comboBoxDataSizes.DisplayMember = "Size";
			main.comboBoxDataSizes.SelectedValue = "Data032.vdi.gz";
		}

		internal void TabPageUtils_Enter(object sender, EventArgs e)
		{
			main.listBoxCompressInfo.Items.Clear();
			main.listBoxCompressInfo.Visible = true;
			main.listBoxCompressInfo.Items.Add(Lng.BEFORE);
			foreach (Info.BsDiskInfo bsDiskInfo in Info.GetBsDiskInfoList())
			{
				main.listBoxCompressInfo.Items.Add(bsDiskInfo.DiskName + ":  " + bsDiskInfo.DiskSize);
			}
			object selectedValue = main.comboBoxSDCardSizes.SelectedValue;
			main.comboBoxSDCardSizes.DataSource = GetVdi(VdiEnum.SDCard);
			if (selectedValue != null)
			{
				main.comboBoxSDCardSizes.SelectedValue = selectedValue;
			}
			object selectedValue2 = main.comboBoxDataSizes.SelectedValue;
			main.comboBoxDataSizes.DataSource = GetVdi(VdiEnum.Data);
			if (selectedValue2 != null)
			{
				main.comboBoxDataSizes.SelectedValue = selectedValue2;
			}
			SetStateLogLotator();
		}

		private List<Vdi> GetVdi(VdiEnum vdiEnum)
		{
			List<Vdi> list = new List<Vdi>();
			foreach (string file in Utils.GetFiles(P.DIR.Tweaker.Vdi, vdiEnum.ToString() + "*.vdi.gz"))
			{
				list.Add(new Vdi
				{
					FileName = file,
					Size = file.Replace(vdiEnum.ToString() + "00", "").Replace(vdiEnum.ToString() + "0", "").Replace(vdiEnum.ToString(), "")
						.Replace(".vdi.gz", "") + "Gb"
				});
			}
			return list;
		}

		private CopyArg GetCopyArgsForPartition(int index)
		{
			CopyArg copyArg = new CopyArg
			{
				Name = "System",
				Partition = "/system"
			};
			if (index == 1)
			{
				copyArg.Name = "Data";
				copyArg.Partition = "/data";
			}
			if (index == 2)
			{
				copyArg.Name = "SDCard";
				copyArg.Partition = "/storage/sdcard";
			}
			return copyArg;
		}

		internal void buttonUtilsCompressFull(object sender, EventArgs e)
		{
			main.gFormProgress = new FormProgress();
			if (!File.Exists(Path.Combine(P.DIR.BS.InstallDir, P.FILE.EXE.BstkVMMgr)))
			{
				MessageBox.Show(Path.Combine(P.DIR.BS.InstallDir, P.FILE.EXE.BstkVMMgr) + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				return;
			}
			if (Global.BlueStacks3 && !main.checkBoxWithChild.Checked)
			{
				main.checkBoxWithChild.Checked = true;
				main.gFormProgress.ShowDialog();
			}
			main.listBoxCompressInfo.Items.Clear();
			main.listBoxCompressInfo.Items.Add(Lng.BEFORE);
			List<Info.BsDiskInfo> bsDiskInfoList = Info.GetBsDiskInfoList();
			foreach (Info.BsDiskInfo item in bsDiskInfoList)
			{
				Logs.L_1("Disk size before compression", item.DiskName + ":  " + item.DiskSize);
				main.listBoxCompressInfo.Items.Add(item.DiskName + ":  " + item.DiskSize);
			}
			foreach (int checkedIndex in main.checkedListBoxCompress.CheckedIndices)
			{
				CopyArg copyArgsForPartition = GetCopyArgsForPartition(checkedIndex);
				if (!Global.BlueStacks35 || Info.IsRootUnlocked == RootState.Unlocked || !(copyArgsForPartition.Name == "System"))
				{
					UniversalMethods.WorkerUniversal(WorkerForButtonUtilsStage1_DoWork, WorkerForButtonUtilsStageBoth_ProgressChanged, WorkerForButtonUtilsStageBoth_RunWorkerCompleted, copyArgsForPartition);
					main.gFormProgress.ShowDialog();
					if (!Global.IsCompressionStageOK)
					{
						break;
					}
				}
			}
			Global.IsCompressionStageOK = true;
			if (Global.IsCompressionStageOK)
			{
				for (int i = 0; i < 5; i++)
				{
					bool num = Bs.ForceKillAll();
					Logs.L_1(S.Action.STOP, string.Format("Try to stop BS. Bs is stopped: {0}", !Global.IsBlueStacksRunning));
					if (num)
					{
						break;
					}
					Thread.Sleep(5000);
				}
				Logs.L_1(S.Action.STOP, string.Format("Bs is stopped: {0}", !Global.IsBlueStacksRunning));
				Global.QueueLog.Clear();
				foreach (Info.BsDiskInfo item2 in bsDiskInfoList)
				{
					UniversalMethods.WorkerUniversal(WorkerForButtonUtilsStage2_DoWork, WorkerForButtonUtilsStageBoth_ProgressChanged, WorkerForButtonUtilsStageBoth_RunWorkerCompleted, item2);
					main.gFormProgress.ShowDialog();
				}
				Global.QueueLog.Clear();
			}
			Logs.L_5(S.Action.COMPRESS, Global.IsCompressionStageOK);
			main.listBoxCompressInfo.Items.Add(new string('-', 10));
			main.listBoxCompressInfo.Items.Add(Lng.AFTER);
			foreach (Info.BsDiskInfo bsDiskInfo in Info.GetBsDiskInfoList())
			{
				Logs.L_1("Compress result", bsDiskInfo.DiskName + ":  " + bsDiskInfo.DiskSize, true);
				main.listBoxCompressInfo.Items.Add(bsDiskInfo.DiskName + ":  " + bsDiskInfo.DiskSize);
			}
		}

		private void WorkerForButtonUtilsStage1_DoWork(object sender, DoWorkEventArgs e)
		{
			_subWorkerForButtonUtilsAddZero_DoWork(sender, e);
		}

		private void WorkerForButtonUtilsStage2_DoWork(object sender, DoWorkEventArgs e)
		{
			_subWorkerForButtonUtilsCompress_DoWork(sender, e);
		}

		private void _subWorkerForButtonUtilsAddZero_DoWork(object sender, DoWorkEventArgs e)
		{
			string partition = (e.Argument as CopyArg).Partition;
			string name = (e.Argument as CopyArg).Name;
			FileCommander fileCommander = new FileCommander();
			e.Result = false;
			if (name == "System" && !Global.IsRWMount)
			{
				Global.IsRWMount = string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 mount -o remount,rw / & /system/xbin/bstk/su 0 mount -o remount,rw /system \"", Adb.Redirect.RedirectStandardOutput).Run());
				Logs.L_3(S.Action.REMOUNT, Global.IsRWMount);
			}
			long freeSpace = fileCommander.GetFreeSpace(false, partition);
			UniversalMethods.WorkerFC(WorkerFCForButtonUtilsAddZero_DoWork, e.Argument);
			while (Global.WorkerFC.IsBusy)
			{
				long freeSpace2 = fileCommander.GetFreeSpace(false, partition);
				Global.Worker.ReportProgress((int)((freeSpace > 0) ? ((freeSpace - freeSpace2) * 100 / freeSpace) : 0), new string[2]
				{
					name,
					Lng.PREPARE
				});
				if (freeSpace2 <= Global.DDBlockSize * 20)
				{
					Global.WorkerFC.CancelAsync();
					e.Result = true;
				}
				if (Global.WorkerFC.CancellationPending)
				{
					new Adb("shell \" system/xbin/bstk/su 0 kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
					new Adb("shell \" system/xbin/bstk/su 0 kill -KILL $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
					break;
				}
				Thread.Sleep(100);
			}
			e.Result = fileCommander.GetFreeSpace(false, partition) <= Global.DDBlockSize * 20;
			new Adb("shell \"/system/xbin/bstk/su 0 rm -rf " + partition + "/LOST.DIR", Adb.Redirect.RedirectStandardOutput).Run();
			new Adb("shell \"/system/xbin/bstk/su 0 rm -rf " + partition + "/Tmp/*", Adb.Redirect.RedirectStandardOutput).Run();
			new Adb("shell \"/system/xbin/bstk/su 0 rm -rf " + partition + "/Tmp", Adb.Redirect.RedirectStandardOutput).Run();
			Thread.Sleep(5000);
		}

		private void _subWorkerForButtonUtilsCompress_DoWork(object sender, DoWorkEventArgs e)
		{
			string fullPath = (e.Argument as Info.BsDiskInfo).FullPath;
			string diskName = (e.Argument as Info.BsDiskInfo).DiskName;
			e.Result = false;
			string fileName = Path.Combine(P.DIR.BS.InstallDir, P.FILE.EXE.BstkVMMgr);
			string arguments = "modifyhd \"" + fullPath + "\" --compact";
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				using (Process process = new Process())
				{
					process.StartInfo.FileName = fileName;
					process.StartInfo.Arguments = arguments;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.RedirectStandardError = true;
					process.StartInfo.UseShellExecute = false;
					process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
					process.Start();
					string empty = string.Empty;
					int num = 0;
					while (!Global.Worker.CancellationPending && !process.StandardError.EndOfStream)
					{
						empty = ((char)process.StandardError.Read()).ToString();
						stringBuilder.Append(empty);
						int percentFromStringVB = GetPercentFromStringVB(stringBuilder.ToString());
						if (percentFromStringVB != num)
						{
							Global.Worker.ReportProgress(percentFromStringVB, new string[2]
							{
								diskName,
								Lng.COMPLETIONS
							});
							num = percentFromStringVB;
							Thread.Sleep(100);
						}
						e.Result = percentFromStringVB == 100;
					}
				}
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.START, e2);
			}
			Logs.L_1("Compression", fullPath, (bool)e.Result);
			Global.QueueLog.Clear();
		}

		private int GetPercentFromStringVB(string input)
		{
			int result = -1;
			int num = input.LastIndexOf("%");
			if (num != -1 && num != 1)
			{
				int.TryParse(input.Substring(num - 2, 2), out result);
			}
			switch (result)
			{
			default:
				return result;
			case 0:
				return 100;
			case -1:
				return 0;
			}
		}

		private void WorkerFCForButtonUtilsAddZero_DoWork(object sender, DoWorkEventArgs e)
		{
			string partition = (e.Argument as CopyArg).Partition;
			FileCommander fileCommander = new FileCommander();
			if ((e.Argument as CopyArg).Name == "System")
			{
				new Adb("shell \"/system/xbin/bstk/su 0 mount -o remount,rw / \"", Adb.Redirect.RedirectStandardOutput).Run();
				new Adb("shell \"/system/xbin/bstk/su 0 mount -o remount,rw /system \"", Adb.Redirect.RedirectStandardOutput).Run();
			}
			new Adb("shell \"/system/xbin/bstk/su 0 mkdir " + partition + "/Tmp", Adb.Redirect.RedirectStandardOutput).Run();
			int num = (int)(fileCommander.GetTotalSpace(false, partition) / (20 * Global.DDBlockSize));
			Logs.L_3(S.Action.COMPRESS, string.Format("Iteration count for {0}", partition), num);
			for (int i = 0; i <= num; i++)
			{
				if (Global.WorkerFC.CancellationPending)
				{
					break;
				}
				e.Result = new Adb("shell \"/system/xbin/bstk/su 0 dd bs=" + Global.DDBlockSize + " count=20 if=/dev/zero of=" + partition + "/Tmp/zero" + i + "_" + Utils.RandomHEX(4) + "\"", Adb.Redirect.RedirectStandardOutput).RunWOLog();
			}
			long freeSpace = fileCommander.GetFreeSpace(false, partition);
			e.Result = freeSpace <= Global.DDBlockSize * 20;
		}

		private void WorkerForButtonUtilsStageBoth_ProgressChanged(object sender, ProgressChangedEventArgs e)
		{
			main.gFormProgress.customProgressBarTransfer.Value = ((e.ProgressPercentage > 100) ? 100 : e.ProgressPercentage);
			if (e.UserState != null)
			{
				main.gFormProgress.labelTranferFile.Text = (e.UserState as string[])[1] + ":" + (e.UserState as string[])[0];
			}
		}

		private void WorkerForButtonUtilsStageBoth_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			main.gFormProgress.customProgressBarTransfer.Value = 0;
			main.gFormProgress.Close();
			Logs.L_5(S.Action.COMPRESS, (bool)e.Result);
			Global.IsCompressionStageOK = (bool)e.Result;
		}

		internal void buttonOpenFolderBS(object sender, EventArgs e)
		{
			string dataDir = Info.DataDir;
			if (Directory.Exists(dataDir))
			{
				Process.Start(dataDir);
			}
			else
			{
				MessageBox.Show(dataDir + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
			}
		}

		internal void ButtonDisableLogRotator(bool Patch)
		{
			bool flag = false;
			string pattern = "6100750074006F00";
			string replacement = "6F0066006F006600";
			if (!Patch)
			{
				pattern = "6F0066006F006600";
				replacement = "6100750074006F00";
			}
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.BS.InstallDir, P.FILE.DLL.Hd_Frontend_UserControl), FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex(pattern);
				if (regex.Match(input).Success)
				{
					byte[] array2 = Utils.StringToByteArray(regex.Replace(input, replacement, 1));
					using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.BS.InstallDir, P.FILE.DLL.Hd_Frontend_UserControl), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
					flag = true;
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.REPLACE_PATTERN, e);
			}
			Logs.L_4(S.Action.REPLACE_PATTERN, flag);
		}

		internal void CheckBoxLogRotator_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as CheckBox).Checked);
			CheckBoxLogRotator(onOff);
		}

		private void SetStateLogLotator()
		{
			string text = BsServices.SdShow(BsServices.NameOfService.BstHdLogRotatorSvc);
			if (text.Contains("CCLCSWRPWPDT"))
			{
				main.checkBoxLogRotator.Enabled = true;
				main.checkBoxLogRotator.Checked = true;
			}
			else if (text.Contains("LCSWWPDT"))
			{
				main.checkBoxLogRotator.Enabled = true;
				main.checkBoxLogRotator.Checked = false;
			}
			else
			{
				main.checkBoxLogRotator.Enabled = false;
				main.checkBoxLogRotator.Checked = true;
			}
		}

		private bool CheckBoxLogRotator(bool OnOff)
		{
			bool flag = false;
			string text = BsServices.SdShow(BsServices.NameOfService.BstHdLogRotatorSvc);
			if (OnOff)
			{
				text = text.Replace("DCLCSWWPDT", "CCDCLCSWRPWPDT");
				text = text.Replace("LCSWWPDT", "CCLCSWRPWPDT");
			}
			else
			{
				string text2 = text.Replace("DCLCSWWPDT", "CCDCLCSWRPWPDT");
				text2 = text.Replace("LCSWWPDT", "CCLCSWRPWPDT");
				BsServices.SdSet(BsServices.NameOfService.BstHdLogRotatorSvc, text2);
				text = text.Replace("CCDCLCSWRPWPDT", "DCLCSWWPDT");
				text = text.Replace("CCLCSWRPWPDT", "LCSWWPDT");
			}
			string startType = (OnOff ? "auto" : "disabled");
			BsServices.StopService(BsServices.NameOfService.BstHdLogRotatorSvc);
			BsServices.ServiceStartType(BsServices.NameOfService.BstHdLogRotatorSvc, startType);
			BsServices.SdSet(BsServices.NameOfService.BstHdLogRotatorSvc, text);
			BsServices.ServiceStartType(BsServices.NameOfService.BstHdLogRotatorSvc, startType);
			string text3 = BsServices.SdShow(BsServices.NameOfService.BstHdLogRotatorSvc);
			if (OnOff)
			{
				if (text3.Contains("CCLCSWRPWPDT"))
				{
					flag = true;
				}
			}
			else if (text3.Contains("LCSWWPDT"))
			{
				flag = true;
			}
			Logs.L_5(OnOff ? S.Action.UNPATCH : S.Action.PATCH, BsServices.NameOfService.BstHdLogRotatorSvc.ToString(), flag);
			SetStateLogLotator();
			return flag;
		}

		internal void buttonWipeData_Click(object sender, EventArgs e)
		{
			bool flag = new Adb("shell /system/xbin/bstk/su 0 wipe data", Adb.Redirect.RedirectStandardOutput).RunWOLog().Contains("Done");
			Logs.L_4("Wipe Data", flag);
		}

		internal void buttonWipeSDCard_Click(object sender, EventArgs e)
		{
			bool flag = new Adb("shell /system/xbin/bstk/su 0 newfs_msdos -F 32 -O android -c 8 /dev/block/vold/8:33", Adb.Redirect.RedirectStandardOutput).RunWOLog().Contains("4096");
			Logs.L_4("Wipe SDCard", flag);
		}

		internal void buttonWipeSDCardResize_Click(object sender, EventArgs e)
		{
			WipeResize(VdiEnum.SDCard);
		}

		internal void buttonWipeDataResize_Click(object sender, EventArgs e)
		{
			WipeResize(VdiEnum.Data);
		}

		private void WipeResize(VdiEnum vdiEnum)
		{
			if (Instance.GetList().Count > 1)
			{
				MessageBox.Show(Lng.REMOVE_INSTANCES, "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				return;
			}
			main.comboBoxInstance.SelectedIndex = 0;
			ComboBox comboBox = ((vdiEnum == VdiEnum.Data) ? main.comboBoxDataSizes : main.comboBoxSDCardSizes);
			string path;
			if (comboBox.Items.Count >= 0 && comboBox.SelectedIndex != -1 && (path = comboBox.SelectedValue.ToString()) != null)
			{
				Bs.ForceKillAll();
				Global.QueueLog.Clear();
				Global.tokenSource = new CancellationTokenSource();
				CancellationToken token = Global.tokenSource.Token;
				GZip gzVdi = new GZip();
				gzVdi.ProgressChanged += GzVdi_ProgressChanged;
				gzVdi.WorkCompleted += GzVdi_WorkCompleted;
				FileInfo inputFile = new FileInfo(Path.Combine(P.DIR.Tweaker.Vdi, path));
				string outputFile = Path.Combine(P.DIR.Tweaker.Vdi, vdiEnum.ToString() + ".vdi");
				Task<bool>.Factory.StartNew(() => gzVdi.Decompress(vdiEnum, inputFile, outputFile, token), token);
				Global.WorkerBusy = true;
			}
		}

		private void GzVdi_ProgressChanged(object sender, ProgressInfoEventArgs e)
		{
			Logs.L_5("Unzipping. Progress", e.TransferredBytes, true);
		}

		private void GzVdi_WorkCompleted(object sender, VdiEventArgs e)
		{
			bool flag = e.Result;
			if (flag)
			{
				string text = Path.Combine(P.DIR.BS.Android, e.vdiEnum.ToString() + ".vdi");
				try
				{
					if (File.Exists(text))
					{
						File.Delete(text);
					}
					File.Move(Path.Combine(P.DIR.Tweaker.Vdi, e.vdiEnum.ToString() + ".vdi"), text);
				}
				catch (Exception e2)
				{
					Logs.E("Move files", e2);
				}
				List<FileInfo> list = new List<FileInfo>();
				List<FileInfo> filesInfo = Utils.GetFilesInfo(Path.Combine(P.DIR.BS.Android, "Snapshots"), "{*}.vdi");
				List<FileInfo> filesInfo2 = Utils.GetFilesInfo(P.DIR.BS.Android, "*_fd.vdi");
				List<FileInfo> filesInfo3 = Utils.GetFilesInfo(P.DIR.BS.Android, "*Data_*.vdi");
				List<FileInfo> filesInfo4 = Utils.GetFilesInfo(P.DIR.BS.Android, "*SDCard_*.vdi");
				List<FileInfo> filesInfo5 = Utils.GetFilesInfo(P.DIR.BS.Android, "*Root_*.vdi");
				list.AddRange(filesInfo);
				list.AddRange(filesInfo2);
				list.AddRange(filesInfo3);
				list.AddRange(filesInfo4);
				list.AddRange(filesInfo5);
				foreach (FileInfo item in list)
				{
					try
					{
						File.Delete(item.FullName);
					}
					catch
					{
					}
				}
				Logs.L_4("Resize + Wipe " + e.vdiEnum.ToString(), "Replacing", flag);
				new VirtualBox("unregistervm Android", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
				flag = CreateAndroidOrig();
				if (!Global.BlueStacks3)
				{
					if (e.vdiEnum == VdiEnum.Data)
					{
						flag = SetHdUuid(text, "e99dab6a-1e34-4579-ae6b-4a7e520933c5");
					}
					if (e.vdiEnum == VdiEnum.SDCard)
					{
						flag = SetHdUuid(text, "282c22bd-9c58-44ea-8223-2e64ed82fe82");
					}
				}
				else
				{
					if (e.vdiEnum == VdiEnum.Data)
					{
						flag = SetHdUuid(text, "a9d1a5d3-cd0c-4169-9284-69b19f57b517");
					}
					if (e.vdiEnum == VdiEnum.SDCard)
					{
						flag = SetHdUuid(text, "6efd17fd-926c-4337-b9c7-63b2003c4ae4");
					}
				}
				new VirtualBox("registervm \"" + Path.Combine(Info.DataDir, "Android", "Android.bstk") + "\"", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
			}
			Logs.L_4("Resize + Wipe " + e.vdiEnum.ToString(), "End", flag);
			Global.WorkerBusy = false;
		}

		private bool CreateAndroidOrig()
		{
			bool result = false;
			string path = Path.Combine(P.DIR.BS.InstallDir, P.FILE.XML.Android_bstk_in);
			if (!File.Exists(path))
			{
				path = Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk_in);
			}
			string empty = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					empty = File.ReadAllText(path);
					empty = empty.Replace("@@HD_PLUS_DEVICES_DLL_PATH@@", Path.Combine(P.DIR.BS.InstallDir, P.FILE.DLL.Hd_Plus_Devices));
					empty = empty.Replace("@@BST_VM_MEMORY_SIZE@@", Info.RAM.ToString());
					empty = empty.Replace("@@USER_PICTURES_FOLDER@@", string.Format("<SharedFolder name=\"Pictures\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder1));
					empty = empty.Replace("@@USER_DOCUMENTS_FOLDER@@", string.Format("<SharedFolder name=\"Documents\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder3));
					empty = empty.Replace("@@INPUT_MAPPER_FOLDER@@", Info.SharedFolder5);
					empty = empty.Replace("@@BST_SHARED_FOLDER@@", Info.SharedFolder0);
					File.WriteAllText(Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk_orig), empty);
					File.WriteAllText(Path.Combine(P.DIR.BS.Android, P.FILE.XML.Android_bstk), empty);
					result = true;
				}
				catch (Exception e)
				{
					Logs.E(S.Action.CREATE_ANDROID_BSTK, e);
				}
			}
			return result;
		}

		private bool CreateChild(string parentFullPath, string childFullPath)
		{
			bool result = false;
			try
			{
				if (File.Exists(childFullPath))
				{
					File.Delete(childFullPath);
				}
				result = new VirtualBox("createhd  --filename \"" + childFullPath + "\" --diffparent \"" + parentFullPath + "\"", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress().Contains("100%");
			}
			catch (Exception e)
			{
				Logs.E("Create child", e);
			}
			return result;
		}

		private bool SetHdUuidChild(string childFullPath, string childUuid)
		{
			new VirtualBox("internalcommands sethduuid \"" + childFullPath + "\" " + childUuid, VirtualBox.Redirect.RedirectStandardOutput).Run().Contains("UUID changed to: " + childUuid);
			return true;
		}

		private bool SetHdUuid(string vdiFullPath, string Uuid)
		{
			new VirtualBox("internalcommands sethduuid \"" + vdiFullPath + "\" " + Uuid, VirtualBox.Redirect.RedirectStandardOutput).Run().Contains("UUID changed to: " + Uuid);
			return true;
		}
	}
}
