using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker3
{
	public class TabUtils
	{
		private class Vdi
		{
			public string FileName { get; set; }

			public string Size { get; set; }
		}

		private enum VdiEnum
		{
			Data,
			SDCard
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
			main.listBoxCompressInfo.Items.Add(S.INFO.BEFORE);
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
			foreach (string file in Utils.GetFiles(P.DIR.VDI, vdiEnum.ToString() + "*.vdi.gz"))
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
			if (!File.Exists(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.EXE.BSTK_VM_MGR)))
			{
				MessageBox.Show(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.EXE.BSTK_VM_MGR) + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				return;
			}
			if (Global.BlueStacks3 && !main.checkBoxWithChild.Checked)
			{
				main.checkBoxWithChild.Checked = true;
				main.gFormProgress.ShowDialog();
			}
			main.listBoxCompressInfo.Items.Clear();
			main.listBoxCompressInfo.Items.Add(S.INFO.BEFORE);
			List<Info.BsDiskInfo> bsDiskInfoList = Info.GetBsDiskInfoList();
			foreach (Info.BsDiskInfo item in bsDiskInfoList)
			{
				main.listBoxCompressInfo.Items.Add(item.DiskName + ":  " + item.DiskSize);
			}
			foreach (int checkedIndex in main.checkedListBoxCompress.CheckedIndices)
			{
				CopyArg copyArgsForPartition = GetCopyArgsForPartition(checkedIndex);
				UniversalMethods.WorkerUniversal(WorkerForButtonUtilsStage1_DoWork, WorkerForButtonUtilsStageBoth_ProgressChanged, WorkerForButtonUtilsStageBoth_RunWorkerCompleted, copyArgsForPartition);
				main.gFormProgress.ShowDialog();
				if (!Global.IsCompressionStageOK)
				{
					break;
				}
			}
			Global.IsCompressionStageOK = true;
			if (Global.IsCompressionStageOK)
			{
				for (int i = 0; i < 5; i++)
				{
					if (Bs.ForceKillAll())
					{
						break;
					}
					Thread.Sleep(5000);
				}
				Global.QueueLog.Clear();
				foreach (Info.BsDiskInfo item2 in bsDiskInfoList)
				{
					UniversalMethods.WorkerUniversal(WorkerForButtonUtilsStage2_DoWork, WorkerForButtonUtilsStageBoth_ProgressChanged, WorkerForButtonUtilsStageBoth_RunWorkerCompleted, item2);
					main.gFormProgress.ShowDialog();
					if (!Global.IsCompressionStageOK)
					{
						break;
					}
				}
				Bs.ForceKillAll();
				Global.QueueLog.Clear();
			}
			new Log(S.ACTION.COMPRESS, Global.IsCompressionStageOK, LogLevel.L_5).Write();
			main.listBoxCompressInfo.Items.Add(new string('-', 10));
			main.listBoxCompressInfo.Items.Add(S.INFO.AFTER);
			foreach (Info.BsDiskInfo bsDiskInfo in Info.GetBsDiskInfoList())
			{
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
			e.Result = false;
			if (!Global.IsRWMount)
			{
				Global.IsRWMount = string.IsNullOrEmpty(new Adb("shell \"/system/xbin/bstk/su 0 mount -o remount rw / & /system/xbin/bstk/su 0 mount -o remount rw /system \"", Adb.Redirect.RedirectStandardOutput).Run());
				new Log(S.ACTION.REMOUNT, Global.IsRWMount, LogLevel.L_0).Write();
			}
			long freeSpace = TabFileCommander.GetFreeSpace(false, partition);
			UniversalMethods.WorkerFC(WorkerFCForButtonUtilsAddZero_DoWork, e.Argument);
			while (Global.WorkerFC.IsBusy)
			{
				long freeSpace2 = TabFileCommander.GetFreeSpace(false, partition);
				Global.Worker.ReportProgress((int)((freeSpace > 0) ? ((freeSpace - freeSpace2) * 100 / freeSpace) : 0), new string[2]
				{
					name,
					S.INFO.PREPARE
				});
				if (freeSpace2 <= Global.DDBlockSize)
				{
					Global.WorkerFC.CancelAsync();
					e.Result = true;
				}
				if (Global.WorkerFC.CancellationPending)
				{
					new Adb("shell \" system/xbin/bstk/su 0 kill -USR1 $(pgrep '^dd$') \"", Adb.Redirect.RedirectStandardOutput).Run();
					e.Result = TabFileCommander.GetFreeSpace(false, partition) <= Global.DDBlockSize;
					new Adb("shell \"/system/xbin/bstk/su 0 rm -rf " + partition + "/Tmp", Adb.Redirect.RedirectStandardOutput).Run();
					break;
				}
				Thread.Sleep(100);
			}
		}

		private void _subWorkerForButtonUtilsCompress_DoWork(object sender, DoWorkEventArgs e)
		{
			string fullPath = (e.Argument as Info.BsDiskInfo).FullPath;
			string diskName = (e.Argument as Info.BsDiskInfo).DiskName;
			e.Result = false;
			string fileName = Path.Combine(P.DIR.INSTALL_DIR, P.FILE.EXE.BSTK_VM_MGR);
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
								S.INFO.COMPLETIONS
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
				new LogCatch(S.ACTION.START, e2).Write();
			}
			Bs.ForceKillAll();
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
			new Adb("shell \"/system/xbin/bstk/su 0 mkdir " + partition + "/Tmp", Adb.Redirect.RedirectStandardOutput).Run();
			for (int i = 0; i < 100; i++)
			{
				if (Global.WorkerFC.CancellationPending)
				{
					break;
				}
				e.Result = new Adb("shell \"/system/xbin/bstk/su 0 dd bs=" + Global.DDBlockSize + " count=20 if=/dev/zero of=" + partition + "/Tmp/zero" + i + "_" + Utils.RandomHEX(4) + "\"", Adb.Redirect.RedirectStandardOutput).Run();
			}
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
			new Log(S.ACTION.COMPRESS, (bool)e.Result, LogLevel.L_5).Write();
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
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_FRONTEND_USER_CONTROL), FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex(pattern);
				if (regex.Match(input).Success)
				{
					byte[] array2 = Utils.StringToByteArray(regex.Replace(input, replacement, 1));
					using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_FRONTEND_USER_CONTROL), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.REPLACE_PATTERN, e).Write();
			}
			new Log(S.ACTION.REPLACE_PATTERN, flag, LogLevel.L_4).Write();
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
			new Log(OnOff ? S.ACTION.UNPATCH : S.ACTION.PATCH, BsServices.NameOfService.BstHdLogRotatorSvc.ToString(), flag, LogLevel.L_5).Write();
			SetStateLogLotator();
			return flag;
		}

		internal void buttonWipeData_Click(object sender, EventArgs e)
		{
			bool flag = new Adb("shell /system/xbin/bstk/su 0 wipe data", Adb.Redirect.RedirectStandardOutput).RunWOLog().Contains("Done");
			new Log("Wipe Data", flag, LogLevel.L_4).Write();
		}

		internal void buttonWipeSDCard_Click(object sender, EventArgs e)
		{
			bool flag = new Adb("shell /system/xbin/bstk/su 0 newfs_msdos -F 32 -O android -c 8 /dev/block/vold/8:33", Adb.Redirect.RedirectStandardOutput).RunWOLog().Contains("4096");
			new Log("Wipe SDCard", flag, LogLevel.L_4).Write();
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
				MessageBox.Show(S.INFO.REMOVE_INSTANCES, "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				return;
			}
			bool flag = false;
			main.comboBoxInstance.SelectedIndex = 0;
			ComboBox comboBox = ((vdiEnum == VdiEnum.Data) ? main.comboBoxDataSizes : main.comboBoxSDCardSizes);
			if (!((comboBox.Items.Count == 0) | (comboBox.SelectedIndex == -1)))
			{
				string text = comboBox.SelectedValue.ToString();
				if (text != null)
				{
					Bs.ForceKillAll();
					Global.QueueLog.Clear();
					flag = Zip.Decompress(new FileInfo(Path.Combine(P.DIR.VDI, text)), Path.Combine(P.DIR.VDI, vdiEnum.ToString() + ".vdi"));
					if (flag)
					{
						string text2 = Path.Combine(P.DIR.ANDROID, vdiEnum.ToString() + ".vdi");
						try
						{
							if (File.Exists(text2))
							{
								File.Delete(text2);
							}
							File.Move(Path.Combine(P.DIR.VDI, vdiEnum.ToString() + ".vdi"), text2);
						}
						catch (Exception e)
						{
							new LogCatch("Move files", e).Write();
							flag = false;
						}
						List<FileInfo> list = new List<FileInfo>();
						List<FileInfo> filesInfo = Utils.GetFilesInfo(Path.Combine(P.DIR.ANDROID, "Snapshots"), "{*}.vdi");
						List<FileInfo> filesInfo2 = Utils.GetFilesInfo(P.DIR.ANDROID, "*_fd.vdi");
						List<FileInfo> filesInfo3 = Utils.GetFilesInfo(P.DIR.ANDROID, "*Data_*.vdi");
						List<FileInfo> filesInfo4 = Utils.GetFilesInfo(P.DIR.ANDROID, "*SDCard_*.vdi");
						list.AddRange(filesInfo);
						list.AddRange(filesInfo2);
						list.AddRange(filesInfo3);
						list.AddRange(filesInfo4);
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
						new VirtualBox("unregistervm Android", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
						flag = CreateAndroidOrig();
						if (!Global.BlueStacks3)
						{
							if (vdiEnum == VdiEnum.Data)
							{
								flag = SetHdUuid(text2, "e99dab6a-1e34-4579-ae6b-4a7e520933c5");
							}
							if (vdiEnum == VdiEnum.SDCard)
							{
								flag = SetHdUuid(text2, "282c22bd-9c58-44ea-8223-2e64ed82fe82");
							}
						}
						new VirtualBox("registervm \"" + Path.Combine(Info.DataDir, "Android", "Android.bstk") + "\"", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
					}
				}
			}
			new Log("Resize + Wipe " + vdiEnum.ToString(), flag, LogLevel.L_4).Write();
		}

		private bool CreateAndroidOrig()
		{
			bool result = false;
			string path = Path.Combine(P.DIR.INSTALL_DIR, P.FILE.XML.Android_bstk_in);
			string empty = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					empty = File.ReadAllText(path);
					empty = empty.Replace("@@HD_PLUS_DEVICES_DLL_PATH@@", Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES));
					empty = empty.Replace("@@BST_VM_MEMORY_SIZE@@", Info.RAM.ToString());
					empty = empty.Replace("@@USER_PICTURES_FOLDER@@", string.Format("<SharedFolder name=\"Pictures\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder1));
					empty = empty.Replace("@@USER_DOCUMENTS_FOLDER@@", string.Format("<SharedFolder name=\"Documents\" hostPath=\"{0}\" writable=\"true\" autoMount=\"false\" />", Info.SharedFolder3));
					empty = empty.Replace("@@INPUT_MAPPER_FOLDER@@", Info.SharedFolder5);
					empty = empty.Replace("@@BST_SHARED_FOLDER@@", Info.SharedFolder0);
					File.WriteAllText(Path.Combine(P.DIR.ANDROID, P.FILE.XML.Android_bstk_orig), empty);
					File.WriteAllText(Path.Combine(P.DIR.ANDROID, P.FILE.XML.Android_bstk), empty);
					result = true;
				}
				catch (Exception e)
				{
					new LogCatch(S.ACTION.CREATE_ANDROID_BSTK, e).Write();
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
				new LogCatch("Create child", e).Write();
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
