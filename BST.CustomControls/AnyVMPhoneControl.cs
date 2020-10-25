using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using Engine;
using Engine.Sub;
using Helpers;
using VirtualMachines;

namespace CustomControls
{
	public partial class AnyVMPhoneControl : AnyVMBaseControl
	{
		private bool phoneNumAllowed;

		private string phoneBrand;

		private string phoneManufacturer;

		private string phoneModel;

		private string phoneNumber;

		private SubPhone subPhone;

		private SubCountry subCountry;

		private SubOperator subOperator;

		private AnyVMDevice device;

		private List<SubPhone> listSubPhones;

		private List<SubCountry> listSubCountries;

		private List<SubOperator> listSubOperators;

		public string PhoneBrand
		{
			get
			{
				return phoneBrand;
			}
			set
			{
				if (!(value == phoneBrand))
				{
					phoneBrand = value;
					OnPropertyChanged("PhoneBrand");
				}
			}
		}

		public string PhoneManufacturer
		{
			get
			{
				return phoneManufacturer;
			}
			set
			{
				if (!(value == phoneManufacturer))
				{
					phoneManufacturer = value;
					OnPropertyChanged("PhoneManufacturer");
				}
			}
		}

		public string PhoneModel
		{
			get
			{
				return phoneModel;
			}
			set
			{
				if (!(value == phoneModel))
				{
					phoneModel = value;
					OnPropertyChanged("PhoneModel");
				}
			}
		}

		public SubCountry SubCountry
		{
			get
			{
				return subCountry;
			}
			set
			{
				subCountry = value;
			}
		}

		public SubOperator SubOperator
		{
			get
			{
				return subOperator;
			}
			set
			{
				subOperator = value;
			}
		}

		public SubPhone SubPhone
		{
			get
			{
				return subPhone;
			}
			set
			{
				subPhone = value;
			}
		}

		public string PhoneNumber
		{
			get
			{
				return phoneNumber;
			}
			set
			{
				if (!(value == phoneNumber))
				{
					phoneNumber = value;
					OnPropertyChanged("PhoneNumber");
				}
			}
		}

		public AnyVMPhoneControl()
		{
			InitializeComponent();
		}

		protected override void OnLoad(object sender, EventArgs e)
		{
			device = MainEngine.Instance.AnyVMDevice;
			if (device != null && anyVMCollection != null)
			{
				tePhoneBrand.DataBindings.Add("Text", this, "PhoneBrand", false, DataSourceUpdateMode.OnPropertyChanged);
				tePhoneManufacturer.DataBindings.Add("Text", this, "PhoneManufacturer", false, DataSourceUpdateMode.OnPropertyChanged);
				tePhoneModel.DataBindings.Add("Text", this, "PhoneModel", false, DataSourceUpdateMode.OnPropertyChanged);
				tePhoneNumber.DataBindings.Add("Text", this, "PhoneNumber", false, DataSourceUpdateMode.OnPropertyChanged);
				phoneNumAllowed = device.GetDeviceProperties().ContainsKey(DevicePropertyKey.phonenumber);
				pPhoneNum.Visible = phoneNumAllowed;
				if (Settings.Instance.Emulator < Emulator.Memu7)
				{
					sbApply.DataBindings.Add("Enabled", this, "IsAdbButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
					sbApply.DotColor = Color.Lime;
				}
				if (Settings.Instance.Emulator == Emulator.LDPlayer3 || Settings.Instance.Emulator == Emulator.LDPlayer4 || Settings.Instance.Emulator == Emulator.LDPlayer64)
				{
					lcPhoneOperatorTitle.Visible = false;
					luePhoneOperator.Visible = false;
					sbApply.DataBindings.Add("Enabled", this, "IsStopButtonsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
					sbApply.DotColor = Color.Red;
				}
				InitCombo();
			}
		}

		private void InitCombo()
		{
			Task.Factory.StartNew(() =>
			{
				this.InvokeEx(() =>
				{
					try
					{
						listSubPhones = CellPhone.GetListPhones();
						listSubCountries = CellPhone.GetListCountries();
						listSubOperators = CellPhone.GetListOperators();
						luePhoneModel.Properties.DisplayMember = "PhoneName";
						luePhoneModel.Properties.ValueMember = "";
						luePhoneModel.Properties.DataSource = listSubPhones.ToList();
						luePhoneModel.EditValueChanged += LuePhoneModel_EditValueChanged;
						luePhoneCountry.Properties.DisplayMember = "CountryName";
						luePhoneCountry.Properties.ValueMember = "";
						luePhoneCountry.Properties.DataSource = listSubCountries;
						luePhoneCountry.EditValueChanged += LuePhoneCountry_EditValueChanged;
						luePhoneOperator.Properties.DisplayMember = "OperatorName";
						luePhoneOperator.Properties.ValueMember = "";
						luePhoneOperator.EditValueChanged += LuePhoneOperator_EditValueChanged;
						luePhoneModel.EditValue = listSubPhones.FirstOrDefault();
						luePhoneCountry.EditValue = listSubCountries.FirstOrDefault();
					}
					catch (Exception value)
					{
						log.Error(value);
					}
				});
			});
		}

		private void LuePhoneOperator_EditValueChanged(object sender, EventArgs e)
		{
			SubOperator = (sender as LookUpEdit).EditValue as SubOperator;
		}

		private void LuePhoneCountry_EditValueChanged(object sender, EventArgs e)
		{
			SubCountry = (sender as LookUpEdit).EditValue as SubCountry;
			if (listSubOperators.Count > 0)
			{
				List<SubOperator> list = listSubOperators.Where((SubOperator c) => c.CountryCode == SubCountry.CountryCode).ToList();
				luePhoneOperator.Properties.DataSource = list;
				luePhoneOperator.EditValue = list.FirstOrDefault();
			}
		}

		private void LuePhoneModel_EditValueChanged(object sender, EventArgs e)
		{
			SubPhone subPhone = (sender as LookUpEdit).EditValue as SubPhone;
			SubPhone = subPhone;
			PhoneBrand = SubPhone.ProductBrand;
			PhoneManufacturer = SubPhone.ProductManufacturer;
			PhoneModel = SubPhone.ProductModel;
		}

		private void sbPhoneApply_Click(object sender, EventArgs e)
		{
			Task.Factory.StartNew(() =>
			{
				if (Settings.Instance.Emulator == Emulator.Memu7)
				{
					device.SetPhone(anyVMCollection.GetPrimaryVmName, PhoneModel, PhoneBrand, PhoneManufacturer);
					device.SetPhoneOperator(anyVMCollection.GetPrimaryVmName, SubCountry.CountryCode, SubCountry.PhoneCode, SubOperator.OperatorCode, SubOperator.OperatorName);
				}
				else if (Settings.Instance.Emulator == Emulator.LDPlayer3 || Settings.Instance.Emulator == Emulator.LDPlayer4 || Settings.Instance.Emulator == Emulator.LDPlayer4)
				{
					device.SetPhone(anyVMCollection.GetPrimaryVmName, PhoneModel, PhoneBrand, PhoneManufacturer);
				}
				else
				{
					device.SetPhone(anyVMCollection.GetPrimaryVmName, PhoneModel, PhoneBrand, PhoneManufacturer, SubCountry.CountryCodeISO, SubOperator.OperatorCode);
				}
				if (phoneNumAllowed)
				{
					device.SetPhoneNumber(anyVMCollection.GetPrimaryVmName, PhoneNumber);
				}
			});
		}

		private void sbRandomPhone_Click(object sender, EventArgs e)
		{
			PhoneNumber = SubCountry.PhoneCode + Utils.Random09(11 - SubCountry.PhoneCode.Length);
		}
	}
}
