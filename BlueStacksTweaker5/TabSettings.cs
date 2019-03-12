using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BlueStacksTweaker5.Properties;
using bs;
using bs2;

namespace BlueStacksTweaker5
{
	internal class TabSettings
	{
		private static MainForm main;

		public TabSettings(MainForm Main)
		{
			main = Main;
			main.comboBoxPhones.DisplayMember = "PhoneName";
			main.comboBoxPhones.ValueMember = "";
			main.comboBoxCountries.DisplayMember = "CountryName";
			main.comboBoxCountries.ValueMember = "";
			main.comboBoxOperators.DisplayMember = "OperatorName";
			main.comboBoxOperators.ValueMember = "";
			main.tabPageSettings.Enter += TabPageSettings_Enter;
			main.maskedTextBoxGUID_Data.KeyPress += MaskedTextBoxGUID_Data_KeyPress;
			main.DataGridViewSettings(main.dataGridViewGUID);
			main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			main.dataGridViewGUID.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Parameter",
				DataPropertyName = "Parameter",
				FillWeight = 40f
			});
			main.dataGridViewGUID.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "CalculatedValue",
				DataPropertyName = "CalculatedValue",
				FillWeight = 60f
			});
			main.dataGridViewGUID.SelectionChanged += main.DataGridView_SelectionChanged;
		}

		internal void comboBoxCountries_SelectedIndexChanged(object sender, EventArgs e)
		{
			CellPhone.Country item = main.comboBoxCountries.SelectedValue as CellPhone.Country;
			List<CellPhone.Operator> dataSource = CellPhone.GetListOperators().Where((CellPhone.Operator c) => c.CountryCode == item.CountryCode).ToList();
			main.comboBoxOperators.DataSource = dataSource;
		}

		internal void comboBoxOperators_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		internal void ButtonPatchGUID_Click(object sender, EventArgs e)
		{
			if (Convert.ToBoolean((sender as Button).Tag))
			{
				if (Global.IsSystemGuidExist)
				{
					BsGUID.HdCommonPatch();
				}
				else
				{
					BsGUID.HdPlusDevicesPatch();
				}
			}
			else if (Global.IsSystemGuidExist)
			{
				BsGUID.HdCommonUnPatch();
			}
			else
			{
				BsGUID.HdPlusDevicesUnPatch();
			}
			main.maskedTextBoxGUID_Data.Text = Info.Guid;
			main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			TabPageSettings_Enter(sender, e);
		}

		internal void ButtonGoogleAdvIDChange_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerForButtonGoogleAdvIDChange_DoWork, Worker_RunWorkerForButtonGoogleAdvIDChangeCompleted);
		}

		private void WorkerForButtonGoogleAdvIDChange_DoWork(object sender, DoWorkEventArgs e)
		{
			Info.GoogleAdvID = "Clean";
		}

		private void Worker_RunWorkerForButtonGoogleAdvIDChangeCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			ButtonGoogleAdvIDRead_Click(sender, e);
		}

		internal void ButtonGoogleAdvIDRead_Click(object sender, EventArgs e)
		{
			UniversalMethods.WorkerUniversal(WorkerForButtonReadGoogleAdvID_DoWork, Worker_RunWorkerForButtonReadGoogleAdvIDCompleted);
		}

		private void Worker_RunWorkerForButtonReadGoogleAdvIDCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			main.labelGoogleAdvId.Text = (string)e.Result;
		}

		private void WorkerForButtonReadGoogleAdvID_DoWork(object sender, DoWorkEventArgs e)
		{
			if (Global.IsAdbConnected)
			{
				e.Result = Info.GoogleAdvID;
			}
		}

		internal void ButtonRefreshPhones_Click(object sender, EventArgs e)
		{
			main.maskedTextBoxGUID_Data.Text = Info.Guid;
			main.comboBoxPhones.DataSource = CellPhone.GetListPhones().Where((CellPhone.Phone c) => (!Info.Version.StartsWith("4.")) ? (c.SDK == "19") : (c.SDK == "25")).ToList();
			if ((main.comboBoxPhones.DataSource as List<CellPhone.Phone>).Count > 0)
			{
				main.comboBoxPhones.SelectedItem = BSTweakerReg.ReadPhone();
			}
			main.comboBoxCountries.DataSource = CellPhone.GetListCountries();
			if ((main.comboBoxCountries.DataSource as List<CellPhone.Country>).Count > 0)
			{
				main.comboBoxCountries.SelectedItem = BSTweakerReg.ReadPhoneCountry();
				CellPhone.Country item = main.comboBoxCountries.SelectedValue as CellPhone.Country;
				main.comboBoxOperators.DataSource = CellPhone.GetListOperators().Where((CellPhone.Operator c) => c.CountryCode == item.CountryCode).ToList();
				if ((main.comboBoxOperators.DataSource as List<CellPhone.Operator>).Count > 0)
				{
					main.comboBoxOperators.SelectedItem = BSTweakerReg.ReadPhoneOperator();
				}
			}
		}

		internal void ButtonOpenPhones_Click(object sender, EventArgs e)
		{
			if (Directory.Exists(P.DIR.Tweaker.Phones))
			{
				Process.Start(P.DIR.Tweaker.Phones);
			}
			else
			{
				MessageBox.Show(P.DIR.Tweaker.Phones + " is not exist.", "Critical warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
			}
		}

		internal async void ButtonPhoneApply_Click(object sender, EventArgs e)
		{
			Instance curInstance = main.comboBoxInstance.SelectedValue as Instance;
			bool result = false;
			try
			{
				if ((main.comboBoxPhones.Items.Count == 0) | (main.comboBoxCountries.Items.Count == 0) | (main.comboBoxOperators.Items.Count == 0))
				{
					return;
				}
				CellPhone cellPhone = new CellPhone(main.comboBoxPhones.SelectedValue as CellPhone.Phone, main.comboBoxCountries.SelectedValue as CellPhone.Country, main.comboBoxOperators.SelectedValue as CellPhone.Operator);
				string input = (Info.Version.StartsWith("4.") ? Resources.bluestacks_prop_default_7_1 : Resources.bluestacks_prop_default_4_4);
				if (Global.BlueStacks64)
				{
					input = Resources.bluestacks_x64_prop_default_7_1;
				}
				new FileCommander().CreateTmp();
				FileInfoEx_Windows file = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.File, Path.Combine(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp), "bluestacks.prop"));
				Global.Instance.WorkerBusy = true;
				Task task = new Task(() =>
				{
					if (Global.BlueStacks4Pre)
					{
						string url = string.Format("http://127.0.0.1:{0}/changePCode", curInstance.BstAndroidPort);
						string arguments = string.Format("arg={{\"createcustomprofile\":\"true\",\"model\":\"{0}\",\"brand\":\"{1}\",\"manufacturer\":\"{2}\"}}", cellPhone.phone.ProductModel, cellPhone.phone.ProductBrand, cellPhone.phone.ProductManufacturer);
						new Http(url, arguments).Post();
					}
					result = cellPhone.CreateProp(input, file.FullName) && cellPhone.SendProp(file.FullName);
					file.Delete();
					if (result)
					{
						BSTweakerReg.WritePhone(cellPhone.phone.PhoneName);
						BSTweakerReg.WritePhoneOperator(cellPhone.operatorr.OperatorCode);
						BSTweakerReg.WritePhoneCountry(cellPhone.country.CountryCode);
					}
					Logs.L_4(S.Action.ChangePhone, cellPhone.phone.PhoneName, result);
				});
				task.Start();
				await task.ContinueWith(r =>
				{
					Global.Instance.WorkerBusy = false;
				});
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.ChangePhone, e2);
			}
		}

		private void WorkerForButtonPhoneApply_DoWork(object sender, DoWorkEventArgs e)
		{
			Info.Phone = (string)e.Argument;
		}

		public void TabPageSettings_Enter(object sender, EventArgs e)
		{
			ButtonRefreshPhones_Click(sender, e);
			main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			Global.hHdUUIDState = (Global.IsSystemGuidExist ? BsGUID.HdCommonStateChecker : BsGUID.HdPlusDevicesStateChecker);
		}

		internal void ButtonGUIDApply_Click(object sender, EventArgs e)
		{
			if (main.maskedTextBoxGUID_Data.MaskFull)
			{
				Info.Guid = main.maskedTextBoxGUID_Data.Text;
				main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
			}
		}

		internal void ButtonGUIDRandom_Click(object sender, EventArgs e)
		{
			main.maskedTextBoxGUID_Data.Text = BsGUID.RandomGUID();
		}

		private void MaskedTextBoxGUID_Data_KeyPress(object sender, KeyPressEventArgs e)
		{
			Check.IsHex(e);
		}
	}
}
