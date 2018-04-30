using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker4
{
	internal class Language
	{
		private static MainForm main;

		public Language(MainForm Main)
		{
			main = Main;
			main.toolStripDropDownButtonLng.DropDownItems.AddRange(GetList());
		}

		public static void Load(string FileName)
		{
			if (string.IsNullOrEmpty(FileName))
			{
				FileName = "English.xml";
			}
			string text = Path.Combine(P.DIR.Tweaker.Lng, FileName);
			if (File.Exists(text))
			{
				new Lng();
				FillControls(Serialize.LoadClass<Lng>(text), true);
				main.toolStripDropDownButtonLng.Text = Path.GetFileNameWithoutExtension(FileName);
				BSTweakerReg.WriteLanguage(FileName);
			}
		}

		public static void Save(string FileName)
		{
			string fileName = Path.Combine(P.DIR.Tweaker.Lng, FileName);
			Lng lng = new Lng();
			FillControls(lng, false);
			Serialize.SaveClass<Lng>(lng, fileName);
		}

		private static void FillControls(Lng lng, bool Load)
		{
			try
			{
				FillControl(main.tabPageMain, ref lng.Tabs.Main, Load);
				FillControl(main.tabPageSettings, ref lng.Tabs.Settings, Load);
				FillControl(main.tabPageConfig, ref lng.Tabs.Config, Load);
				FillControl(main.tabPageHelpers, ref lng.Tabs.Helpers, Load);
				FillControl(main.tabPageUtils, ref lng.Tabs.Utils, Load);
				FillControl(main.tabPageOem, ref lng.Tabs.Oem, Load);
				FillControl(main.tabPageFileCommander, ref lng.Tabs.FileManager, Load);
				FillControl(main.tabPageBackup, ref lng.Tabs.Backup, Load);
				FillControl(main.groupBoxActions, ref lng.GroupBoxes.Actions, Load);
				FillControl(main.groupBoxStaticInfo, ref lng.GroupBoxes.Info, Load);
				FillControl(main.groupBoxDiskSize, ref lng.GroupBoxes.DiskSize, Load);
				FillControl(main.groupBoxServices, ref lng.GroupBoxes.Services, Load);
				FillControl(main.groupBoxGUID, ref lng.GroupBoxes.GUID, Load);
				FillControl(main.groupBoxGUIDCalculated, ref lng.GroupBoxes.CalculatedValues, Load);
				FillControl(main.groupBoxPhone, ref lng.GroupBoxes.Phone, Load);
				FillControl(main.groupBoxResolution, ref lng.GroupBoxes.Resolution, Load);
				FillControl(main.groupBoxRAM, ref lng.GroupBoxes.RAM, Load);
				FillControl(main.groupBoxCompress, ref lng.GroupBoxes.CompressData, Load);
				FillControl(main.groupBoxProfiles, ref lng.GroupBoxes.Profiles, Load);
				FillControl(main.groupBoxFactoryReset, ref lng.GroupBoxes.FactoryReset, Load);
				FillControl(main.groupBoxFactoryResetWipe, ref lng.GroupBoxes.FactoryResetWipe, Load);
				FillControl(main.groupBoxRadioAutoCheck, ref lng.GroupBoxes.Autocheck, Load);
				FillControl(main.labelStartBSForUsePhone, ref lng.Labels.StartBSForUse, Load);
				Label labelStartBSForUseRoot = main.labelStartBSForUseRoot;
				Label labelStartBSForUseHelpers = main.labelStartBSForUseHelpers;
				Label labelStartBSForUseUtilsCompress = main.labelStartBSForUseUtilsCompress;
				string text = (main.labelStartBSForUseUtilsFactoryReset.Text = main.labelStartBSForUsePhone.Text);
				string text3 = (labelStartBSForUseUtilsCompress.Text = text);
				string text5 = (labelStartBSForUseHelpers.Text = text3);
				labelStartBSForUseRoot.Text = text5;
				FillControl(main.labelStopBSForUseGUID, ref lng.Labels.StopBSForUse, Load);
				Label labelStopBSPremium = main.labelStopBSPremium;
				Label labelStopBSForUseRoot = main.labelStopBSForUseRoot;
				Label labelStopBSForUseResolution = main.labelStopBSForUseResolution;
				text = main.labelStopBSForUseUtilsFactoryReset.Text = main.labelStopBSForUseGUID.Text;
				text3 = labelStopBSForUseResolution.Text = text;
				text5 = labelStopBSForUseRoot.Text = text3;
				labelStopBSPremium.Text = text5;
				FillControl(main.labelGuestResolution, ref lng.Labels.GuestResolution, Load);
				FillControl(main.labelRootForBlueStacks, ref lng.Labels.RootForBlueStacks, Load);
				FillControl(main.labelDisableWindowOfPurchase, ref lng.Labels.DisableWindowOfPurchase, Load);
				FillControl(main.labelDisableAutoupdater, ref lng.Labels.DisableUpdater, Load);
				FillControl(main.labelDPI, ref lng.Labels.DPI, Load);
				FillControl(main.labelCopyRecommend, ref lng.Labels.CopyRecommend, Load);
				FillControl(main.labelRemovePreinstalledShortcuts, ref lng.Labels.RemovePreinstalledShortcuts, Load);
				FillControl(main.labelDisableLogRotatorSvc, ref lng.Labels.DisableLogRotatorSvc, Load);
				FillControl(main.labelRemoveAppCenter, ref lng.Labels.RemoveAppCenter, Load);
				FillControl(main.labelAreWebTabsVisible, ref lng.Labels.AppCenter, Load);
				FillControl(main.labelRemoveSetupWizard, ref lng.Labels.RemoveGoogleSignin, Load);
				try
				{
					if (Load)
					{
						string LngText = string.Format(lng.Labels.NotSupport, "(" + Info.Version + ")");
						FillControl(main.labelNotSupport, ref LngText, Load);
					}
				}
				catch
				{
				}
				FillControl(main.labelInstance, ref lng.Labels.Instance, Load);
				FillControl(main.labelIsAddGoLiveButton, ref lng.Labels.IsAddGoLiveButton, Load);
				FillControl(main.labelIsAddChatButton, ref lng.Labels.IsAddChatButton, Load);
				FillControl(main.labelIsOnlyStopButtonToBeAddedInContextMenuOFSysTray, ref lng.Labels.IsOnlyStopButtonToBeAddedInContextMenuOFSysTray, Load);
				FillControl(main.labelIsGamePadEnabled, ref lng.Labels.IsGamePadEnabled, Load);
				FillControl(main.labelIsUseFrontendBanner, ref lng.Labels.IsUseFrontendBanner, Load);
				FillControl(main.labelIsGiftPackEnabled, ref lng.Labels.IsGiftPackEnabled, Load);
				FillControl(main.labelIsFriendsEnabled, ref lng.Labels.IsFriendsEnabled, Load);
				FillControl(main.labelIsWallpaperChangeAllowed, ref lng.Labels.IsWallpaperChangeAllowed, Load);
				FillControl(main.labelWallPaperTempHack, ref lng.Labels.WallPaperTempHack, Load);
				FillControl(main.labelLoginWithGoogle, ref lng.Labels.LoginWithGoogle, Load);
				FillControl(main.labelRestartBStoApllyChanges, ref lng.Labels.RestartBStoApllyChanges, Load);
				FillControl(main.labelManualCheck, ref lng.Labels.ManualCheck, Load);
				FillControl(main.labelPremium, ref lng.Labels.Premium, Load);
				FillControl(main.labelDisablePromo, ref lng.Labels.Promo, Load);
				FillControl(main.labelTheme, ref lng.Labels.Theme, Load);
				FillControl(main.gFormFolderFileDialog.labelDialogName, ref lng.Labels.DialogName, Load);
				FillControl(main.gFormFolderFileDialog.labelDialogOwner, ref lng.Labels.DialogOwner, Load);
				FillControl(main.gFormFolderFileDialog.labelDialogGroup, ref lng.Labels.DialogGroup, Load);
				FillControl(main.gFormFolderFileDialog.labelDialogOthers, ref lng.Labels.DialogOthers, Load);
				FillControl(main.gFormFolderFileDialog.labelDialogRead, ref lng.Labels.DialogRead, Load);
				FillControl(main.gFormFolderFileDialog.labelDialogWrite, ref lng.Labels.DialogWrite, Load);
				FillControl(main.gFormFolderFileDialog.labelDialogExecute, ref lng.Labels.DialogExecute, Load);
				FillControl(main.checkBoxWriteToFile, ref lng.CheckBoxes.EnableLog, Load);
				FillControl(main.checkBoxWithChild, ref lng.CheckBoxes.InstanceChild, Load);
				FillControl(main.checkBoxLockFactoryReset, ref lng.CheckBoxes.LockFactoryReset, Load);
				main.checkBoxLockFactoryResetWipe.Text = main.checkBoxLockFactoryReset.Text;
				FillControl(main.gFormFolderFileDialog.checkBoxDialogIncludeSubfolderOwner, ref lng.CheckBoxes.DialogIncudeSubfolders, Load);
				FillControl(main.gFormFolderFileDialog.checkBoxDontSetExecuteChild, ref lng.CheckBoxes.DontSetExecuteChild, Load);
				FillControl(main.buttonGUIDApply, ref lng.Buttons.Apply, Load);
				Button buttonDPIApply = main.buttonDPIApply;
				Button buttonUtilsCompressFull = main.buttonUtilsCompressFull;
				Button buttonPhoneApply = main.buttonPhoneApply;
				Button buttonRAMApply = main.buttonRAMApply;
				text = buttonRAMApply.Text = main.buttonResolutionApply.Text = main.buttonGUIDApply.Text;
				text3 = buttonPhoneApply.Text = text;
				text5 = buttonUtilsCompressFull.Text = text3;
				buttonDPIApply.Text = text5;
				FillControl(main.buttonRootUnlock, ref lng.Buttons.Unlock, Load);
				FillControl(main.buttonInstallSuperSu, ref lng.Buttons.SuInstall, Load);
				FillControl(main.buttonOpenSuperSu, ref lng.Buttons.SuOpen, Load);
				FillControl(main.buttonShell, ref lng.Buttons.Shell, Load);
				FillControl(main.buttonStartBS, ref lng.Buttons.StartBS, Load);
				FillControl(main.buttonStopBS, ref lng.Buttons.StopBS, Load);
				FillControl(main.buttonFullStopBS, ref lng.Buttons.FullStopBS, Load);
				FillControl(main.buttonForceKillBS, ref lng.Buttons.ForceKillBS, Load);
				FillControl(main.buttonWipeData, ref lng.Buttons.WipeData, Load);
				FillControl(main.buttonWipeSDCard, ref lng.Buttons.WipeSDCard, Load);
				FillControl(main.buttonWipeDataResize, ref lng.Buttons.WipeDataResize, Load);
				FillControl(main.buttonWipeSDCardResize, ref lng.Buttons.WipeSDCardResize, Load);
				FillControl(main.buttonHowToSettings, ref lng.Buttons.HowTo, Load);
				Button buttonHowToConfig = main.buttonHowToConfig;
				Button buttonHowToHelpers = main.buttonHowToHelpers;
				Button buttonHowToUtils = main.buttonHowToUtils;
				text = main.buttonHowToOem.Text = main.buttonHowToSettings.Text;
				text3 = buttonHowToUtils.Text = text;
				text5 = buttonHowToHelpers.Text = text3;
				buttonHowToConfig.Text = text5;
				FillControl(main.buttonGoogleAdvIDRead, ref lng.Buttons.Read, Load);
				FillControl(main.buttonGoogleAdvIDChange, ref lng.Buttons.Change, Load);
				FillControl(main.buttonGUIDRandom, ref lng.Buttons.Random, Load);
				FillControl(main.buttonOpenPhones, ref lng.Buttons.OpenFolder, Load);
				FillControl(main.buttonOpenFolderBS, ref lng.Buttons.GoTo, Load);
				FillControl(main.buttonRefreshPhones, ref lng.Buttons.Refresh, Load);
				FillControl(main.buttonProfileLoad, ref lng.Buttons.ProfileLoad, Load);
				FillControl(main.buttonProfileCreate, ref lng.Buttons.ProfileCreate, Load);
				FillControl(main.buttonProfileDelete, ref lng.Buttons.ProfileDelete, Load);
				FillControl(main.buttonBackupLoad, ref lng.Buttons.BackupLoad, Load);
				FillControl(main.buttonBackupNewSave, ref lng.Buttons.BackupSave, Load);
				FillControl(main.buttonClose, ref lng.Buttons.Close, Load);
				FillControl(main.buttonFCUpLeft, ref lng.Buttons.UpFC, Load);
				main.buttonFCUpRight.Text = main.buttonFCUpLeft.Text;
				FillControl(main.buttonFCUpdateLeft, ref lng.Buttons.RefreshFC, Load);
				main.buttonFCUpdateRight.Text = main.buttonFCUpdateLeft.Text;
				FillControl(main.buttonFCCopyLeft, ref lng.Buttons.CopyFC, Load);
				main.buttonFCCopyRight.Text = main.buttonFCCopyLeft.Text;
				FillControl(main.gFormProgress.buttonFCCancelCopy, ref lng.Buttons.ProgressCancel, Load);
				FillControl(main.gFormFolderFileDialog.buttonDialogCancel, ref lng.Buttons.DialogCancel, Load);
				FillControl(main.buttonCheckUpd, ref lng.Buttons.CheckUpd, Load);
				main.buttonFindPatchMyAppsOnly.Text = main.buttonCheckUpd.Text;
				FillControl(main.groupBoxCheckForUpdateBST, ref lng.GroupBoxes.CheckForUpdBST, Load);
				FillControl(main.toolStripMenuItemFCMakeFolderLeft, ref lng.MenuItems.CreateFolder, Load);
				FillControl(main.toolStripMenuItemFCDeleteLeft, ref lng.MenuItems.DeleteFolderFile, Load);
				FillControl(main.toolStripMenuItemFCRenameRight, ref lng.MenuItems.Rename, Load);
				FillControl(main.toolStripMenuItemFCChown, ref lng.MenuItems.ChangeOwner, Load);
				FillControl(main.toolStripMenuItemFCChmod, ref lng.MenuItems.ChangePermissions, Load);
				FillControl(main.toolStripMenuItemGoToFolder, ref lng.MenuItems.GoToFolder, Load);
				FillControl(main.dataGridViewFCRight.Columns[TabFileCommander.ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.Name)], ref lng.Columns.Name, Load);
				main.dataGridViewFCLeft.Columns[TabFileCommander.ColIndex(main.dataGridViewFCLeft, FileCommander.HeaderEnums.Name)].HeaderText = main.dataGridViewFCRight.Columns[TabFileCommander.ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.Name)].HeaderText;
				FillControl(main.dataGridViewFCRight.Columns[TabFileCommander.ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.SLength)], ref lng.Columns.SLength, Load);
				main.dataGridViewFCLeft.Columns[TabFileCommander.ColIndex(main.dataGridViewFCLeft, FileCommander.HeaderEnums.SLength)].HeaderText = main.dataGridViewFCRight.Columns[TabFileCommander.ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.SLength)].HeaderText;
				FillControl(main.dataGridViewFCRight.Columns[TabFileCommander.ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.Attr)], ref lng.Columns.Attr, Load);
				FillControl(main.dataGridViewFCRight.Columns[TabFileCommander.ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.Owner)], ref lng.Columns.Owner, Load);
				FillControl(main.dataGridViewFCRight.Columns[TabFileCommander.ColIndex(main.dataGridViewFCRight, FileCommander.HeaderEnums.Group)], ref lng.Columns.Group, Load);
				FillControl(main.dataGridViewProfiles.Columns[Profile.HeaderEnums.Active.ToString()], ref lng.Columns.ProfileActive, Load);
				FillControl(main.dataGridViewProfiles.Columns[Profile.HeaderEnums.Name.ToString()], ref lng.Columns.ProfileName, Load);
				FillControl(main.dataGridViewBackup.Columns[BackupDevice.HeaderEnums.Name.ToString()], ref lng.Columns.ProfileName, Load);
				FillControl(main.dataGridViewProfiles.Columns[Profile.HeaderEnums.DataDir.ToString()], ref lng.Columns.ProfileDataDir, Load);
				FillControl(main.radioButton1, ref lng.RadioButtons.Every1Day, Load);
				FillControl(main.radioButton7, ref lng.RadioButtons.Every7Day, Load);
				FillControl(main.radioButton30, ref lng.RadioButtons.Every30Day, Load);
				FillControl(main.radioButton0, ref lng.RadioButtons.EveryDayOff, Load);
				FillControl(main.checkedListBoxCompress, 0, ref lng.MenuItems.System, Load);
				FillControl(main.checkedListBoxCompress, 1, ref lng.MenuItems.Data, Load);
				FillControl(main.checkedListBoxCompress, 2, ref lng.MenuItems.SDCard, Load);
				FillControl(ref Lng.BS_RUNNING, ref lng.StaticStrings.BSRunning, Load);
				FillControl(ref Lng.ADB_CONNECTED, ref lng.StaticStrings.ADBConnected, Load);
				FillControl(ref Lng.PROGRAM_DIR, ref lng.StaticStrings.ProgramDir, Load);
				FillControl(ref Lng.USERDATA_DIR, ref lng.StaticStrings.UserDataDir, Load);
				FillControl(ref Lng.VERSION, ref lng.StaticStrings.Version, Load);
				FillControl(ref Lng.CLIENT_VERSION, ref lng.StaticStrings.ClientVersion, Load);
				FillControl(ref Lng.TOTAL_RAM, ref lng.StaticStrings.TotalRam, Load);
				FillControl(ref Lng.FREE_SPACE, ref lng.StaticStrings.FreeSpace, Load);
				FillControl(ref Lng.ACCEPT_DELETE_FOLDER, ref lng.StaticStrings.AcceptDeleteFolder, Load);
				FillControl(ref Lng.ACCEPT_DELETE_FILE, ref lng.StaticStrings.AcceptDeleteFile, Load);
				FillControl(ref Lng.BEFORE, ref lng.StaticStrings.Before, Load);
				FillControl(ref Lng.AFTER, ref lng.StaticStrings.After, Load);
				FillControl(ref Lng.UPDATE_PROFILE, ref lng.StaticStrings.UpdateProfile, Load);
				FillControl(ref Lng.ENABLE_PROFILE, ref lng.StaticStrings.EnableProfile, Load);
				FillControl(ref Lng.NEW_VERSION, ref lng.StaticStrings.NewVersion, Load);
				FillControl(ref Lng.NO_UPDATES, ref lng.StaticStrings.NoUpdate, Load);
				FillControl(ref Lng.REMOVE_INSTANCES, ref lng.StaticStrings.RemoveInstances, Load);
				main.labelHintFactoryReset.Text = Lng.REMOVE_INSTANCES;
				if (main.IsShown)
				{
					main.dataGridViewStaticInfo.DataSource = bBsStaticInfo.GetBsStaticInfoList();
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.READ, e);
			}
		}

		private static void FillControl(Control control, ref string LngText, bool Load)
		{
			if (Load)
			{
				if (!string.IsNullOrEmpty(LngText))
				{
					control.Text = LngText;
				}
			}
			else
			{
				LngText = control.Text;
			}
		}

		private static void FillControl(CheckedListBox checkedListBox, int index, ref string LngText, bool Load)
		{
			if (Load)
			{
				if (checkedListBox.Items.Count > index && !string.IsNullOrEmpty(LngText))
				{
					checkedListBox.Items[index] = LngText;
				}
			}
			else if (checkedListBox.Items.Count > index)
			{
				LngText = checkedListBox.Items[index].ToString();
			}
		}

		private static void FillControl(ToolStripMenuItem MenuItem, ref string LngText, bool Load)
		{
			if (Load)
			{
				if (!string.IsNullOrEmpty(LngText))
				{
					MenuItem.Text = LngText;
				}
			}
			else
			{
				LngText = MenuItem.Text;
			}
		}

		private static void FillControl(ToolStripItem MenuItem, ref string LngText, bool Load)
		{
			if (Load)
			{
				if (!string.IsNullOrEmpty(LngText))
				{
					MenuItem.Text = LngText;
				}
			}
			else
			{
				LngText = MenuItem.Text;
			}
		}

		private static void FillControl(DataGridViewColumn Column, ref string LngText, bool Load)
		{
			if (Load)
			{
				if (!string.IsNullOrEmpty(LngText))
				{
					Column.HeaderText = LngText;
				}
			}
			else
			{
				LngText = Column.HeaderText;
			}
		}

		private static void FillControl(ref string Str, ref string LngText, bool Load)
		{
			if (Load)
			{
				if (!string.IsNullOrEmpty(LngText))
				{
					Str = LngText;
				}
			}
			else
			{
				LngText = Str;
			}
		}

		public static ToolStripMenuItem[] GetList()
		{
			List<string> files = Utils.GetFiles(P.DIR.Tweaker.Lng, "*.xml");
			ToolStripMenuItem[] array = new ToolStripMenuItem[files.Count];
			for (int i = 0; i < files.Count; i++)
			{
				array[i] = new ToolStripMenuItem
				{
					Text = Path.GetFileNameWithoutExtension(files[i]),
					Tag = files[i]
				};
				array[i].Click += Lng_Click;
			}
			return array;
		}

		public static void Lng_Click(object sender, EventArgs e)
		{
			Load((string)(sender as ToolStripMenuItem).Tag);
		}
	}
}
