using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using bs;
using bs2;

namespace BlueStacksTweaker5
{
	public class TabUtils
	{
		private class Vdi
		{
			public string FileName { get; set; }

			public string Size { get; set; }
		}

		private class PartitionInfo
		{
			public string Name;

			public string Partition;
		}

		private static MainForm main;

		private static readonly Lazy<TabUtils> _lazy = new Lazy<TabUtils>(() => new TabUtils());

		public static TabUtils Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabUtils()
		{
			main = MainForm.MainFormThis;
			for (int i = 0; i < main.checkedListBoxCompress.Items.Count; i++)
			{
				main.checkedListBoxCompress.SetItemChecked(i, true);
			}
			main.comboBoxSDCardSizes.DataSource = GetVdi(VdiEnum.SDCard);
			main.comboBoxSDCardSizes.ValueMember = "FileName";
			main.comboBoxSDCardSizes.DisplayMember = "Size";
			main.comboBoxSDCardSizes.SelectedValue = "SDCard016.vdi.gz";
			main.comboBoxDataSizes.DataSource = GetVdi(VdiEnum.Data);
			main.comboBoxDataSizes.ValueMember = "FileName";
			main.comboBoxDataSizes.DisplayMember = "Size";
			main.comboBoxDataSizes.SelectedValue = "Data032.vdi.gz";
			main.listBoxCompressInfo.BackColor = main.BackColor;
			main.checkedListBoxCompress.BackColor = main.BackColor;
		}

		internal async Task TabPageUtils_Enter(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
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
				});
			});
			main.LoadReady(GetType().Name, e);
		}

		private ReturnCode ZeroAdd(string partition, CancellationToken token)
		{
			FcCopyEx_Android fcCopyEx_Android = new FcCopyEx_Android(null, token);
			fcCopyEx_Android.ZeroAdd_ProgressChanged += Fc_ZeroAdd_ProgressChanged;
			ReturnCode result = fcCopyEx_Android.ZeroAdd(partition, token);
			FileInfoEx_Android fileInfoEx_Android = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.Folder, partition + "/Tmp");
			foreach (FileInfoEx_Android item in FcPanel.Instance.GetListDirectoryAndFileAndroid(fileInfoEx_Android.FullName))
			{
				item.Delete();
				Logs.L_4(S.Action.DELETE, item.Name, true);
			}
			fileInfoEx_Android.Delete();
			Logs.L_4(S.Action.DELETE, fileInfoEx_Android.Name, true);
			Thread.Sleep(1000);
			return result;
		}

		private void Fc_ZeroAdd_ProgressChanged(object sender, ProgressInfoFreeSpaceEventArgs progressInfo)
		{
			main.InvokeEx(() =>
			{
				main.gFormProgress.customProgressBarTransfer.Value = 100 - progressInfo.Percent;
			});
		}

		private ReturnCode VboxCompressDisk(Info.BsDiskInfo bsDiskInfo, CancellationToken token)
		{
			VBox vBox = new VBox("modifyhd \"" + bsDiskInfo.FullPath + "\" --compact", Redirect.RedirectStandardError, token);
			vBox.Run_PercentChanged += Vbox_Run_PercentChanged;
			return vBox.RunWithReturnCode();
		}

		private void Vbox_Run_PercentChanged(object sender, ProgressInfoVboxEventArgs progressInfo)
		{
			main.InvokeEx(() =>
			{
				main.gFormProgress.customProgressBarTransfer.Value = progressInfo.Percent;
			});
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

		private PartitionInfo GetPartitionInfo(int index)
		{
			PartitionInfo partitionInfo = new PartitionInfo
			{
				Name = "System",
				Partition = "/system"
			};
			if (index == 1)
			{
				partitionInfo.Name = "Data";
				partitionInfo.Partition = "/data";
			}
			if (index == 2)
			{
				partitionInfo.Name = "SDCard";
				partitionInfo.Partition = "/storage/sdcard";
			}
			return partitionInfo;
		}

		internal async void buttonUtilsCompressFull(object sender, EventArgs e)
		{
			if (!File.Exists(Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.BstkVMMgr)))
			{
				MessageBox.Show(Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.BstkVMMgr) + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
				return;
			}
			main.gFormProgress = new FormProgress();
			main.gFormProgress.customProgressBarTotal.Visible = true;
			ReturnCode result = ReturnCode.Error;
			Global.Instance.TokenSource = new CancellationTokenSource();
			CancellationToken token = Global.Instance.TokenSource.Token;
			if (Global.Instance.BlueStacks3 && !main.checkBoxWithChild.Checked)
			{
				main.checkBoxWithChild.Checked = true;
			}
			main.listBoxCompressInfo.Items.Clear();
			main.listBoxCompressInfo.Items.Add(Lng.BEFORE);
			CheckedListBox.CheckedIndexCollection checkedPartitions = main.checkedListBoxCompress.CheckedIndices;
			Task<ReturnCode> task = new Task<ReturnCode>(() =>
			{
				try
				{
					main.InvokeEx(() =>
					{
						main.gFormProgress.labelTranferFile.Text = Lng.PREPARE;
					});
					Global.Instance.ChildsRoot = VirtualBox.GetChildForVdi(Info.RootVdi);
					Global.Instance.ChildsData = VirtualBox.GetChildForVdi(Info.DataVdi);
					if (!Global.Instance.BlueStacks3N)
					{
						Global.Instance.ChildsSDCard = VirtualBox.GetChildForVdi(Info.SDCardVdi);
					}
					List<Info.BsDiskInfo> listBsDiskInfo = Info.GetBsDiskInfoList();
					int currentIndex = 0;
					main.InvokeEx(() =>
					{
						foreach (Info.BsDiskInfo item in listBsDiskInfo)
						{
							token.ThrowIfCancellationRequested();
							main.gFormProgress.customProgressBarTotal.Value = 100 * currentIndex++ / listBsDiskInfo.Count;
							Logs.L_1("Disk size before compression", item.DiskName + ":  " + item.DiskSize);
							main.listBoxCompressInfo.Items.Add(item.DiskName + ":  " + item.DiskSize);
							if (Global.Instance.Refactoring)
							{
								Thread.Sleep(1000);
							}
						}
					});
					currentIndex = 0;
					foreach (int item2 in checkedPartitions)
					{
						token.ThrowIfCancellationRequested();
						PartitionInfo partitionInfo = GetPartitionInfo(item2);
						main.InvokeEx(() =>
						{
							CustomProgressBar customProgressBarTotal = main.gFormProgress.customProgressBarTotal;
							int num = currentIndex;
							currentIndex = num + 1;
							customProgressBarTotal.Value = 100 * num / checkedPartitions.Count;
							main.gFormProgress.labelTranferFile.Text = partitionInfo.Name;
						});
						if (!Global.Instance.BlueStacks35 || Info.IsRootUnlocked == RootState.Unlocked || !(partitionInfo.Name == "System"))
						{
							result = ZeroAdd(partitionInfo.Partition, token);
							if (result != ReturnCode.OK)
							{
								throw new ExceptionWithCode(result);
							}
							if (Global.Instance.Refactoring)
							{
								Thread.Sleep(1000);
							}
						}
					}
					if (!StopBS(token))
					{
						throw new ExceptionWithCode(ReturnCode.Can_Not_Stop);
					}
					currentIndex = 0;
					foreach (Info.BsDiskInfo bsDiskInfo in listBsDiskInfo)
					{
						main.InvokeEx(() =>
						{
							CustomProgressBar customProgressBarTotal = main.gFormProgress.customProgressBarTotal;
							int num = currentIndex;
							currentIndex = num + 1;
							customProgressBarTotal.Value = 100 * num / listBsDiskInfo.Count;
							main.gFormProgress.labelTranferFile.Text = bsDiskInfo.DiskName;
						});
						result = VboxCompressDisk(bsDiskInfo, token);
						if (result != ReturnCode.OK)
						{
							throw new ExceptionWithCode(result);
						}
						if (Global.Instance.Refactoring)
						{
							Thread.Sleep(1000);
						}
					}
				}
				catch (ExceptionWithCode)
				{
				}
				catch (Exception e2)
				{
					Logs.E(S.Action.COMPRESS, e2);
				}
				return result;
			});
			task.Start();
			new Task(() =>
			{
				main.InvokeEx(() =>
				{
					if (!main.gFormProgress.Visible)
					{
						main.gFormProgress.ShowDialog(main);
					}
				});
			}).Start();
			if (task == null)
			{
				return;
			}
			await task.ContinueWith((Task<ReturnCode> r) =>
			{
				main.InvokeEx(() =>
				{
					main.listBoxCompressInfo.Items.Add(new string('-', 10));
					main.listBoxCompressInfo.Items.Add(Lng.AFTER);
					foreach (Info.BsDiskInfo bsDiskInfo2 in Info.GetBsDiskInfoList())
					{
						Logs.L_1("Compress result", bsDiskInfo2.DiskName + ":  " + bsDiskInfo2.DiskSize, true);
						main.listBoxCompressInfo.Items.Add(bsDiskInfo2.DiskName + ":  " + bsDiskInfo2.DiskSize);
					}
					main.gFormProgress.Close();
				});
				Logs.L_5(S.Action.COMPRESS, r.Result, r.Result == ReturnCode.OK);
			});
		}

		private bool StopBS(CancellationToken token)
		{
			bool flag = false;
			int num = 5;
			int millisecondsTimeout = 10000;
			for (int i = 0; i < num; i++)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				Bs.FullStop();
				Global.Instance.IsBlueStacksRunningUpdateStatus();
				Logs.L_1(S.Action.STOP, string.Format("Try to stop BS. Bs is stopped: {0}", flag = !Global.Instance.IsBlueStacksRunning));
				if (flag)
				{
					break;
				}
				Thread.Sleep(millisecondsTimeout);
			}
			for (int j = 0; j < num; j++)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				flag = Bs.ForceKillAll();
				Logs.L_1(S.Action.STOP, string.Format("Try to kill BS. Bs is stopped: {0}", flag));
				if (flag)
				{
					break;
				}
				Thread.Sleep(millisecondsTimeout);
			}
			return flag;
		}

		internal void buttonOpenFolderBS(object sender, EventArgs e)
		{
			string dataDir = RegistryManager.Instance.DataDir;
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
				byte[] input;
				using (FileStream fileStream = new FileStream(Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.DLL.Hd_Frontend_UserControl), FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex(pattern);
				if (regex.Match(input2).Success)
				{
					byte[] array = Utils.StringToByteArray(regex.Replace(input2, replacement, 1));
					using (FileStream fileStream2 = new FileStream(Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.DLL.Hd_Frontend_UserControl), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array, 0, array.Length);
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
			string text = BsServices.SdShow(NameOfService.BstHdLogRotatorSvc);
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
			string text = BsServices.SdShow(NameOfService.BstHdLogRotatorSvc);
			if (OnOff)
			{
				text = text.Replace("DCLCSWWPDT", "CCDCLCSWRPWPDT");
				text = text.Replace("LCSWWPDT", "CCLCSWRPWPDT");
			}
			else
			{
				string text2 = text.Replace("DCLCSWWPDT", "CCDCLCSWRPWPDT");
				text2 = text.Replace("LCSWWPDT", "CCLCSWRPWPDT");
				BsServices.SdSet(NameOfService.BstHdLogRotatorSvc, text2);
				text = text.Replace("CCDCLCSWRPWPDT", "DCLCSWWPDT");
				text = text.Replace("CCLCSWRPWPDT", "LCSWWPDT");
			}
			string startType = (OnOff ? "auto" : "disabled");
			BsServices.StopService(NameOfService.BstHdLogRotatorSvc);
			BsServices.ServiceStartType(NameOfService.BstHdLogRotatorSvc, startType);
			BsServices.SdSet(NameOfService.BstHdLogRotatorSvc, text);
			BsServices.ServiceStartType(NameOfService.BstHdLogRotatorSvc, startType);
			string text3 = BsServices.SdShow(NameOfService.BstHdLogRotatorSvc);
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
			Logs.L_5(OnOff ? S.Action.UNPATCH : S.Action.PATCH, NameOfService.BstHdLogRotatorSvc.ToString(), flag);
			SetStateLogLotator();
			return flag;
		}

		internal void buttonWipeData_Click(object sender, EventArgs e)
		{
			bool flag = AdbTcp.Instance.SendMessage("wipe data").Contains("Done");
			Logs.L_4("Wipe Data", flag);
		}

		internal void buttonWipeSDCard_Click(object sender, EventArgs e)
		{
			bool flag = AdbTcp.Instance.SendMessage("newfs_msdos -F 32 -O android -c 8 /dev/block/vold/8:33").Contains("4096");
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
			if (bs.Instance.GetList().Count > 1)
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
				Global.Instance.TokenSource = new CancellationTokenSource();
				CancellationToken token = Global.Instance.TokenSource.Token;
				GZip gzVdi = new GZip();
				gzVdi.ProgressChanged += GzVdi_ProgressChanged;
				gzVdi.WorkCompleted += GzVdi_WorkCompleted;
				FileInfo inputFile = new FileInfo(Path.Combine(P.DIR.Tweaker.Vdi, path));
				string outputFile = Path.Combine(P.DIR.Tweaker.Vdi, vdiEnum.ToString() + ".vdi");
				Task<bool>.Factory.StartNew(() => gzVdi.DecompressVdi(vdiEnum, inputFile, outputFile, token), token);
				Global.Instance.WorkerBusy = true;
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
				if (Global.Instance.BlueStacks4Pre)
				{
					new VirtualBox("storageattach Android --storagectl SATA --port 1 --device 0  --type hdd --mtype normal --medium none", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
					for (int i = 0; i < 10; i++)
					{
						string text2 = Path.Combine(P.DIR.BS.Android, e.vdiEnum.ToString() + "_" + i.ToString() + ".vdi");
						if (File.Exists(text2))
						{
							new VirtualBox("closemedium disk  \"" + text2 + "\" --delete", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
						}
					}
				}
				List<FileInfo> list = new List<FileInfo>();
				List<FileInfo> filesInfo = Utils.GetFilesInfo(Path.Combine(P.DIR.BS.Android, "Snapshots"), "{*}.vdi");
				List<FileInfo> filesInfo2 = Utils.GetFilesInfo(P.DIR.BS.Android, "*_fd.vdi");
				List<FileInfo> filesInfo3 = Utils.GetFilesInfo(P.DIR.BS.Android, "*Data_*.vdi");
				List<FileInfo> filesInfo4 = Utils.GetFilesInfo(P.DIR.BS.Android, "*SDCard_*.vdi");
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
				Logs.L_4("Resize + Wipe " + e.vdiEnum.ToString(), "Replacing", flag);
				new VirtualBox("unregistervm Android", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
				flag = CreateAndroidOrig();
				if (!Global.Instance.BlueStacks3)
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
				new VirtualBox("registervm \"" + Path.Combine(RegistryManager.Instance.DataDir, "Android", "Android.bstk") + "\"", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
				if (Global.Instance.BlueStacks4Pre)
				{
					new VirtualBox("createmedium --filename  \"" + Path.Combine(P.DIR.BS.Android, e.vdiEnum.ToString() + "_0.vdi") + "\" --diffparent \"" + text + "\"", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
					new VirtualBox("storageattach Android --storagectl SATA --port 1 --device 0  --type hdd --mtype normal --medium \"" + Path.Combine(P.DIR.BS.Android, e.vdiEnum.ToString() + "_0.vdi") + "\"", VirtualBox.Redirect.RedirectStandardOutput).RunWithProgress();
				}
			}
			Logs.L_4("Resize + Wipe " + e.vdiEnum.ToString(), "End", flag);
			Global.Instance.WorkerBusy = false;
		}

		private bool CreateAndroidOrig()
		{
			bool result = false;
			string path = Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.XML.Android_bstk_in);
			string empty = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					empty = File.ReadAllText(path);
					empty = empty.Replace("@@HD_PLUS_DEVICES_DLL_PATH@@", Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.DLL.Hd_Plus_Devices));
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
			new VirtualBox("internalcommands sethduuid \"" + childFullPath + "\" " + childUuid, VirtualBox.Redirect.Both).Run().Contains("UUID changed to: " + childUuid);
			return true;
		}

		private bool SetHdUuid(string vdiFullPath, string Uuid)
		{
			new VirtualBox("internalcommands sethduuid \"" + vdiFullPath + "\" " + Uuid, VirtualBox.Redirect.Both).Run().Contains("UUID changed to: " + Uuid);
			return true;
		}
	}
}
