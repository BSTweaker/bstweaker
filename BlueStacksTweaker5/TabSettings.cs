using System;
using System.Collections.Generic;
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

		private static readonly Lazy<TabSettings> _lazy = new Lazy<TabSettings>(() =>
		{
			TabSettings tabSettings = new TabSettings();
			tabSettings.Init();
			return tabSettings;
		});

		public static TabSettings Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabSettings()
		{
			main = MainForm.MainFormThis;
			main.comboBoxPhones.DisplayMember = "PhoneName";
			main.comboBoxPhones.ValueMember = "";
			main.comboBoxCountries.DisplayMember = "CountryName";
			main.comboBoxCountries.ValueMember = "";
			main.comboBoxOperators.DisplayMember = "OperatorName";
			main.comboBoxOperators.ValueMember = "";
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

		private async void Init()
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
				{
					main.comboBoxPhones.DataSource = CellPhone.GetListPhones().Where((SubPhone c) => (!RegistryManager.Instance.Version.StartsWith("4.")) ? (c.SDK == "19") : (c.SDK == "25")).ToList();
					if ((main.comboBoxPhones.DataSource as List<SubPhone>).Count > 0)
					{
						main.comboBoxPhones.SelectedItem = BSTweakerReg.ReadPhone();
					}
					main.comboBoxCountries.DataSource = CellPhone.GetListCountries();
					if ((main.comboBoxCountries.DataSource as List<SubCountry>).Count > 0)
					{
						main.comboBoxCountries.SelectedItem = BSTweakerReg.ReadPhoneCountry();
						SubCountry item = main.comboBoxCountries.SelectedValue as SubCountry;
						main.comboBoxOperators.DataSource = CellPhone.GetListOperators().Where((SubOperator c) => c.CountryCode == item.CountryCode).ToList();
						if ((main.comboBoxOperators.DataSource as List<SubOperator>).Count > 0)
						{
							main.comboBoxOperators.SelectedItem = BSTweakerReg.ReadPhoneOperator();
						}
						main.comboBoxCountries.SelectedIndexChanged += ComboBoxCountries_SelectedIndexChanged;
					}
				});
			});
		}

		public async Task TabPageSettings_Enter(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				main.InvokeEx(() =>
				{
					if (Global.Instance.IsAdbConnected)
					{
						main.labelGoogleAdvId.Text = InfoInner.Instance.GoogleAdvID;
					}
					main.maskedTextBoxGUID_Data.Text = Info.Guid;
					main.dataGridViewGUID.DataSource = Info.GetBsGUIDInfoList();
				});
				Global.Instance.hHdUUIDState = (Global.Instance.IsSystemGuidExist ? BsGUID.HdCommonStateChecker : BsGUID.HdPlusDevicesStateChecker);
			});
			main.LoadReady(GetType().Name, e);
		}

		internal async void ButtonGoogleAdvIDRead_Click(object sender, EventArgs e)
		{
			string id = "";
			await UniversalMethods.WorkerAsync(() =>
			{
				id = InfoInner.Instance.GoogleAdvID;
			});
			main.labelGoogleAdvId.Text = id;
		}

		internal void ComboBoxCountries_SelectedIndexChanged(object sender, EventArgs e)
		{
			SubCountry item = main.comboBoxCountries.SelectedValue as SubCountry;
			List<SubOperator> dataSource = CellPhone.GetListOperators().Where((SubOperator c) => c.CountryCode == item.CountryCode).ToList();
			main.comboBoxOperators.DataSource = dataSource;
		}

		internal async void ButtonPatchGUID_Click(object sender, EventArgs e)
		{
			bool onOff = Convert.ToBoolean((sender as Button).Tag);
			await UniversalMethods.WorkerAsync(() =>
			{
				if (onOff)
				{
					if (Global.Instance.IsSystemGuidExist)
					{
						BsGUID.HdCommonPatch();
					}
					else
					{
						BsGUID.HdPlusDevicesPatch();
					}
				}
				else if (Global.Instance.IsSystemGuidExist)
				{
					BsGUID.HdCommonUnPatch();
				}
				else
				{
					BsGUID.HdPlusDevicesUnPatch();
				}
			});
			await TabPageSettings_Enter(sender, e);
		}

		internal async void ButtonGoogleAdvIDChange_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				InfoInner.Instance.GoogleAdvID = "Clean";
			});
			ButtonGoogleAdvIDRead_Click(sender, e);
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
			bool result = false;
			try
			{
				if ((main.comboBoxPhones.Items.Count == 0) | (main.comboBoxCountries.Items.Count == 0) | (main.comboBoxOperators.Items.Count == 0))
				{
					return;
				}
				CellPhone cellPhone = new CellPhone(main.comboBoxPhones.SelectedValue as SubPhone, main.comboBoxCountries.SelectedValue as SubCountry, main.comboBoxOperators.SelectedValue as SubOperator);
				string input = (RegistryManager.Instance.Version.StartsWith("4.") ? Resources.bluestacks_prop_default_7_1 : Resources.bluestacks_prop_default_4_4);
				if (Global.Instance.BlueStacks64)
				{
					input = Resources.bluestacks_x64_prop_default_7_1;
				}
				FileCommander.Instance.CreateTmp();
				FileInfoEx_Windows file = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.File, Path.Combine(Path.Combine(P.DIR.BS.SharedFolder, P.DIR.Tweaker.Tmp), "bluestacks.prop"));
				Global.Instance.WorkerBusy = true;
				Task task = new Task(() =>
				{
					string text = "";
					if (Global.Instance.BlueStacks4Pre)
					{
						string url = string.Format("http://127.0.0.1:{0}/changeDeviceProfile", Global.Instance.CurrentInstance.BstAndroidPort);
						string arguments = string.Format("arg={{\"createcustomprofile\":\"true\",\"model\":\"{0}\",\"brand\":\"{1}\",\"manufacturer\":\"{2}\"}}", cellPhone.Phone.ProductModel, cellPhone.Phone.ProductBrand, cellPhone.Phone.ProductManufacturer);
						text = new Http(url, arguments).Post();
						if (text.Contains("error"))
						{
							text = new Http(string.Format("http://127.0.0.1:{0}/changePCode", Global.Instance.CurrentInstance.BstAndroidPort), arguments).Post();
						}
					}
					if (!text.Contains("error"))
					{
						result = cellPhone.CreateProp(input, file.FullName) && cellPhone.SendProp(file.FullName);
						file.Delete();
						if (result)
						{
							BSTweakerReg.WritePhone(cellPhone.Phone.PhoneName);
							BSTweakerReg.WritePhoneOperator(cellPhone.Operator.OperatorCode);
							BSTweakerReg.WritePhoneCountry(cellPhone.Country.CountryCode);
						}
					}
					Logs.L_4(S.Action.ChangePhone, cellPhone.Phone.PhoneName, result);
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
