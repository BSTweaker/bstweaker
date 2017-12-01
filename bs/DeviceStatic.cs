using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace bs
{
	public class DeviceStatic
	{
		private enum StaticErrorEnum
		{
			IMEI,
			AndroidID,
			WiFIMAC,
			SerialNumber,
			Build_Id,
			Build_Version_Incremental,
			Build_Date_Utc,
			Build_Version_Release,
			Product_Model,
			Product_Brand,
			Product_Name,
			Product_Device,
			Product_Board,
			Product_Manufacturer,
			Build_description,
			Build_fingerprint,
			GAID,
			Emulator
		}

		public string Emulator { get; set; }

		public string GAID { get; set; }

		public string AndroidID { get; set; }

		public string WiFIMAC { get; set; }

		public string SerialNumber { get; set; }

		public string SavedName { get; set; }

		public string IMEI { get; set; }

		public string Build_Id { get; set; }

		public string Build_Version_Incremental { get; set; }

		public string Build_Version_Release { get; set; }

		public string Build_Date_Utc { get; set; }

		public string Product_Model { get; set; }

		public string Product_Brand { get; set; }

		public string Product_Name { get; set; }

		public string Product_Device { get; set; }

		public string Product_Board { get; set; }

		public string Product_Manufacturer { get; set; }

		public string Build_description { get; set; }

		public string Build_fingerprint { get; set; }

		public string SimOperator { get; set; }

		public string SimOperatorName
		{
			get
			{
				return GetSimOperatorName;
			}
		}

		public string SubscriberID
		{
			get
			{
				return GetSubscriberID;
			}
		}

		public string SimSerialNumber
		{
			get
			{
				return GetSimSerialNumber;
			}
		}

		public string WiFiName
		{
			get
			{
				return string.Format("{0}{1}{2}", Product_Device, IMEI.Substring(0, 2), AndroidID.Substring(0, 2));
			}
		}

		public bool IsAllFilled
		{
			get
			{
				double num = 0.0;
				num = (string.IsNullOrEmpty(IMEI) ? Math.Pow(2.0, 0.0) : 0.0);
				num += (string.IsNullOrEmpty(AndroidID) ? Math.Pow(2.0, 1.0) : 0.0);
				num += (string.IsNullOrEmpty(WiFIMAC) ? Math.Pow(2.0, 2.0) : 0.0);
				num += (string.IsNullOrEmpty(SerialNumber) ? Math.Pow(2.0, 3.0) : 0.0);
				num += (string.IsNullOrEmpty(Build_Id) ? Math.Pow(2.0, 4.0) : 0.0);
				num += (string.IsNullOrEmpty(Build_Version_Incremental) ? Math.Pow(2.0, 5.0) : 0.0);
				num += (string.IsNullOrEmpty(Build_Date_Utc) ? Math.Pow(2.0, 6.0) : 0.0);
				num += (string.IsNullOrEmpty(Build_Version_Release) ? Math.Pow(2.0, 7.0) : 0.0);
				num += (string.IsNullOrEmpty(Product_Model) ? Math.Pow(2.0, 8.0) : 0.0);
				num += (string.IsNullOrEmpty(Product_Brand) ? Math.Pow(2.0, 9.0) : 0.0);
				num += (string.IsNullOrEmpty(Product_Name) ? Math.Pow(2.0, 10.0) : 0.0);
				num += (string.IsNullOrEmpty(Product_Device) ? Math.Pow(2.0, 11.0) : 0.0);
				num += (string.IsNullOrEmpty(Product_Manufacturer) ? Math.Pow(2.0, 13.0) : 0.0);
				num += (string.IsNullOrEmpty(Build_description) ? Math.Pow(2.0, 14.0) : 0.0);
				num += (string.IsNullOrEmpty(Build_fingerprint) ? Math.Pow(2.0, 15.0) : 0.0);
				num += (string.IsNullOrEmpty(GAID) ? Math.Pow(2.0, 16.0) : 0.0);
				num += ((!string.IsNullOrEmpty(Emulator)) ? Math.Pow(2.0, 17.0) : 0.0);
				if (num != 0.0)
				{
					IsAllFiledConvertLog(num);
				}
				return num == 0.0;
			}
		}

		private string GetSubscriberID
		{
			get
			{
				string text = null;
				string androidID = AndroidID;
				byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(androidID));
				string text2 = null;
				string text3 = null;
				for (int num = array.Length - 1; num >= 0; num--)
				{
					int num2 = 0xFF & array[num];
					if (text3 == null || text3.Trim().Length != 3)
					{
						text3 += (1 + num2 % 9).ToString();
					}
					else
					{
						if (text2 != null && text2.Trim().Length == 9)
						{
							break;
						}
						text2 += (1 + num2 % 9).ToString();
					}
				}
				text3.ToUpper();
				text = text2.ToUpper();
				string text4 = SimOperator + text;
				if (text4.Trim().Length == 14)
				{
					return text4 + "0";
				}
				return text4;
			}
		}

		private string GetSimSerialNumber
		{
			get
			{
				string text = "8970101";
				string text2 = null;
				string text3 = null;
				string androidID = AndroidID;
				byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(androidID));
				string text4 = null;
				string text5 = null;
				for (int num = array.Length - 1; num >= 0; num--)
				{
					int num2 = 0xFF & array[num];
					if (text5 == null || text5.Trim().Length != 3)
					{
						text5 += (1 + num2 % 9).ToString();
					}
					else
					{
						if (text4 != null && text4.Trim().Length == 9)
						{
							break;
						}
						text4 += (1 + num2 % 9).ToString();
					}
				}
				text3 = text5.ToUpper();
				text2 = text4.ToUpper();
				return text + text3 + text2;
			}
		}

		private string GetSimOperatorName
		{
			get
			{
				foreach (string item in Utils.GetTextFromFile(Path.Combine(P.DIR.ACCHANGER.Utils, P.FILE.BaseOfCarrierDB)))
				{
					if (item.Contains("|") && item.Split('|').Length >= 3 && SimOperator == item.Split('|')[1])
					{
						return item.Split('|')[2];
					}
				}
				return string.Empty;
			}
		}

		public DeviceStatic GetDeviceStaticFromProp(FileInfo fileInfo)
		{
			DeviceStatic deviceStatic = new DeviceStatic();
			foreach (string item in Utils.GetTextFromFile(fileInfo.FullName))
			{
				if (item.Contains("ro.build.id="))
				{
					deviceStatic.Build_Id = item.Replace("ro.build.id=", "");
				}
				if (item.Contains("ro.build.version.incremental="))
				{
					deviceStatic.Build_Version_Incremental = item.Replace("ro.build.version.incremental=", "");
				}
				if (item.Contains("ro.build.version.release="))
				{
					deviceStatic.Build_Version_Release = item.Replace("ro.build.version.release=", "");
				}
				if (item.Contains("ro.build.date.utc="))
				{
					deviceStatic.Build_Date_Utc = item.Replace("ro.build.date.utc=", "");
				}
				if (item.Contains("ro.product.brand="))
				{
					deviceStatic.Product_Brand = item.Replace("ro.product.brand=", "");
				}
				if (item.Contains("ro.product.name="))
				{
					deviceStatic.Product_Name = item.Replace("ro.product.name=", "");
				}
				if (item.Contains("ro.product.device="))
				{
					deviceStatic.Product_Device = item.Replace("ro.product.device=", "");
				}
				if (item.Contains("ro.product.board="))
				{
					deviceStatic.Product_Board = item.Replace("ro.product.board=", "");
				}
				if (item.Contains("ro.product.manufacturer="))
				{
					deviceStatic.Product_Manufacturer = item.Replace("ro.product.manufacturer=", "");
				}
				if (item.Contains("ro.build.description="))
				{
					deviceStatic.Build_description = item.Replace("ro.build.description=", "");
				}
				if (item.Contains("ro.build.fingerprint="))
				{
					deviceStatic.Build_fingerprint = item.Replace("ro.build.fingerprint=", "");
				}
				if (item.Contains("[ro.product.model]:") && item.Contains(":"))
				{
					string product_Model = item.Replace("[ro.product.model]:", "").Replace("[", "").Replace("]", "")
						.Trim();
					deviceStatic.Product_Model = product_Model;
				}
				if (item.Contains("ro.custom.myimei=") && !item.Contains("null"))
				{
					string text = item.Replace("ro.custom.myimei=", "");
					if (text.Length >= 15 && IsIMEIValid(text))
					{
						deviceStatic.IMEI = text;
					}
				}
				if (item.Contains("ro.custom.myid=") && !item.Contains("null"))
				{
					string text2 = item.Replace("ro.custom.myid=", "");
					if (text2.Length <= 16 && text2.Length >= 14)
					{
						deviceStatic.AndroidID = text2;
					}
				}
				if (item.Contains("ro.custom.mymac=") && item.Contains(":"))
				{
					string text3 = item.Replace("ro.custom.mymac=", "");
					if (text3.Length == 17)
					{
						deviceStatic.WiFIMAC = text3;
					}
				}
				if (item.Contains("[ro.serialno]:") && item.Contains(":"))
				{
					string text4 = item.Replace("[ro.serialno]:", "").Replace("[", "").Replace("]", "")
						.Trim();
					if (text4.Length >= 5)
					{
						deviceStatic.SerialNumber = text4;
					}
				}
				if (item.Contains("ro.custom.gaid="))
				{
					string text5 = item.Replace("ro.custom.gaid=", "");
					if (text5.Length == 36)
					{
						deviceStatic.GAID = text5;
					}
				}
				if (item.Contains("bstserial"))
				{
					deviceStatic.Emulator = "BlueStacks";
				}
			}
			if (!deviceStatic.IsAllFilled)
			{
				return null;
			}
			return deviceStatic;
		}

		private void IsAllFiledConvertLog(double result)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = Convert.ToString((int)result, 2);
			if (!string.IsNullOrEmpty(Emulator))
			{
				stringBuilder.Append(Emulator + " ");
			}
			for (int num = text.Length - 1; num >= 0; num--)
			{
				if (text[num] == '1')
				{
					stringBuilder.Append(((StaticErrorEnum)(text.Length - 1 - num)/*cast due to .constrained prefix*/).ToString() + " ");
				}
			}
			Logs.L_3(S.ACTION.Error, string.Format("IsNotAllFilled: {0} Code: {1}", IMEI, stringBuilder.ToString().Trim()));
		}

		public override bool Equals(object obj)
		{
			DeviceStatic deviceStatic = obj as DeviceStatic;
			if (deviceStatic == null)
			{
				return false;
			}
			return IMEI.Equals(deviceStatic.IMEI);
		}

		public override int GetHashCode()
		{
			return IMEI.GetHashCode();
		}

		public int CompareTo(object obj)
		{
			DeviceStatic deviceStatic = obj as DeviceStatic;
			if (deviceStatic == null)
			{
				return 0;
			}
			return Product_Model.CompareTo(deviceStatic.Product_Model);
		}

		public static bool IsIMEIValid(string source)
		{
			try
			{
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < source.Length - 1; i++)
				{
					if (i % 2 == 0)
					{
						num += Convert.ToInt32(source.Substring(i, 1));
						continue;
					}
					num2 = Convert.ToInt32(source.Substring(i, 1)) * 2;
					num += ((num2 < 10) ? num2 : (num2 / 10 + num2 % 10));
				}
				num = ((num % 10 != 0) ? (10 - num % 10) : 0);
				if (num.ToString() != source.Substring(source.Length - 1, 1))
				{
					Logs.L_3(S.ACTION.Error, string.Format("Invalid IMEI: {0}", source));
				}
				return num.ToString() == source.Substring(source.Length - 1, 1);
			}
			catch
			{
				return false;
			}
		}
	}
}
