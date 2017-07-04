using System;
using System.Windows.Forms;
using BlueStacksTweaker2.Properties;
using bs;

namespace BlueStacksTweaker2
{
	internal class TabOem
	{
		private static MainForm main;

		public TabOem(MainForm Main)
		{
			main = Main;
			main.tabPageOem.Enter += TabPageOem_Enter;
		}

		private void TabPageOem_Enter(object sender, EventArgs e)
		{
			FillCheckBoxOnOff(main.checkBoxIsAddGoLiveButton, OemEnum.IsAddGoLiveButton);
			FillCheckBoxOnOff(main.checkBoxIsAddChatButton, OemEnum.IsAddChatButton);
			FillCheckBoxOnOff(main.checkBoxIsOnlyStopButtonToBeAddedInContextMenuOFSysTray, OemEnum.IsOnlyStopButtonToBeAddedInContextMenuOFSysTray);
			FillCheckBoxOnOff(main.checkBoxIsGamePadEnabled, OemEnum.IsGamePadEnabled);
			FillCheckBoxOnOff(main.checkBoxIsUseFrontendBanner, OemEnum.IsUseFrontendBanner);
			if (Global.BlueStacks3)
			{
				main.checkBoxIsShowSigninScreen.Checked = Convert.ToBoolean(Info.GM.IsOneTimeSetupDone);
			}
			else
			{
				FillCheckBoxOnOff(main.checkBoxIsShowSigninScreen, OemEnum.IsShowSigninScreen);
			}
		}

		private void FillCheckBoxOnOff(CheckBox checkBox, OemEnum oemEnum)
		{
			Oem oem = new Oem(oemEnum.ToString(), true);
			checkBox.Enabled = oem.Available;
			checkBox.Checked = oem.OnOff;
		}

		internal void CheckBoxOnOff_CheckedChanged(object sender, EventArgs e)
		{
			(sender as CheckBox).Image = ((sender as CheckBox).Checked ? Resources.OnMiddle : Resources.OffMiddle);
		}

		internal void CheckBoxOnOff_Click(object sender, EventArgs e)
		{
			if (!Global.BlueStacks3)
			{
				Oem oem = new Oem((sender as CheckBox).Name.Replace("checkBox", string.Empty));
				oem.OnOff = (sender as CheckBox).Checked;
				oem.Save();
				TabPageOem_Enter(sender, e);
			}
			else
			{
				Info.GM.IsOneTimeSetupDone = Convert.ToInt32(!Convert.ToBoolean(main.checkBoxIsShowSigninScreen.Checked));
			}
		}
	}
}
