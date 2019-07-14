using System;
using System.Windows.Forms;
using BlueStacksTweaker5.Properties;
using bs;

namespace BlueStacksTweaker5
{
	internal class TabOem
	{
		private static MainForm main;

		private static readonly Lazy<TabOem> _lazy = new Lazy<TabOem>(() => new TabOem());

		public static TabOem Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabOem()
		{
			main = MainForm.MainFormThis;
		}

		public void TabPageOem_Enter(object sender, EventArgs e)
		{
			FillCheckBoxOnOff(main.checkBoxIsAddGoLiveButton, OemEnum.IsAddGoLiveButton);
			FillCheckBoxOnOff(main.checkBoxIsAddChatButton, OemEnum.IsAddChatButton);
			FillCheckBoxOnOff(main.checkBoxIsOnlyStopButtonToBeAddedInContextMenuOFSysTray, OemEnum.IsOnlyStopButtonToBeAddedInContextMenuOFSysTray);
			FillCheckBoxOnOff(main.checkBoxIsGamePadEnabled, OemEnum.IsGamePadEnabled);
			FillCheckBoxOnOff(main.checkBoxIsUseFrontendBanner, OemEnum.IsUseFrontendBanner);
			if (Global.Instance.BlueStacks3)
			{
				main.checkBoxIsShowSigninScreen.Checked = Convert.ToBoolean(Info.GM.IsOneTimeSetupDone);
			}
			else
			{
				FillCheckBoxOnOff(main.checkBoxIsShowSigninScreen, OemEnum.IsShowSigninScreen);
			}
			FillCheckBoxOnOff(main.checkBoxIsGiftPackEnabled, BstConfigEnum.IsGiftPackEnabled);
			FillCheckBoxOnOff(main.checkBoxIsFriendsEnabled, BstConfigEnum.IsFriendsEnabled);
			FillCheckBoxOnOff(main.checkBoxIsWallpaperChangeAllowed, BstConfigEnum.IsWallpaperChangeAllowed);
			FillCheckBoxOnOff(main.checkBoxAreWebTabsVisible, BstConfigEnum.AreWebTabsVisible);
			Global.Instance.UpdateEventDataStatus(sender);
			main.LoadReady(GetType().Name, e);
		}

		private void FillCheckBoxOnOff(CheckBox checkBox, OemEnum oemEnum)
		{
			Oem oem = new Oem(oemEnum.ToString(), true);
			checkBox.Enabled = oem.Available;
			checkBox.Checked = oem.OnOff;
		}

		private void FillCheckBoxOnOff(CheckBox checkBox, BstConfigEnum bstConfigEnum)
		{
			BstConfig bstConfig = new BstConfig(bstConfigEnum.ToString(), true);
			checkBox.Enabled = bstConfig.Available;
			checkBox.Checked = bstConfig.OnOff;
		}

		internal void CheckBoxOnOff_CheckedChanged(object sender, EventArgs e)
		{
			(sender as CheckBox).Image = ((sender as CheckBox).Checked ? Resources.OnMiddle : Resources.OffMiddle);
		}

		internal void CheckBoxOnOff_Click(object sender, EventArgs e)
		{
			if (!Global.Instance.BlueStacks3)
			{
				Oem oem = new Oem((sender as CheckBox).Name.Replace("checkBox", string.Empty));
				oem.OnOff = (sender as CheckBox).Checked;
				oem.Save();
				TabPageOem_Enter(sender, e);
				return;
			}
			if ((sender as CheckBox).Name.Replace("checkBox", string.Empty) == OemEnum.IsShowSigninScreen.ToString())
			{
				Info.GM.IsOneTimeSetupDone = Convert.ToInt32(!Convert.ToBoolean(main.checkBoxIsShowSigninScreen.Checked));
				if (!main.checkBoxIsShowSigninScreen.Checked && string.IsNullOrEmpty(Info.Token))
				{
					Info.Token = "token";
				}
			}
			else if ((sender as CheckBox).Name.Replace("checkBox", string.Empty) == OemEnum.IsOnlyStopButtonToBeAddedInContextMenuOFSysTray.ToString())
			{
				Oem oem2 = new Oem((sender as CheckBox).Name.Replace("checkBox", string.Empty));
				oem2.OnOff = (sender as CheckBox).Checked;
				oem2.Save();
			}
			else if ((sender as CheckBox).Name.Replace("checkBox", string.Empty) == BstConfigEnum.IsWallpaperTempHack.ToString())
			{
				Info.IsPremium = Convert.ToInt32(Convert.ToBoolean(main.checkBoxIsWallpaperTempHack.Checked));
			}
			else
			{
				BstConfig bstConfig = new BstConfig((sender as CheckBox).Name.Replace("checkBox", string.Empty));
				bstConfig.OnOff = (sender as CheckBox).Checked;
				bstConfig.Save();
			}
			TabPageOem_Enter(sender, e);
		}
	}
}
