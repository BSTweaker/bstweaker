using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using bs;

namespace bs2
{
	public class CellPhone
	{
		public SubPhone Phone { get; private set; }

		public SubCountry Country { get; private set; }

		public SubOperator Operator { get; private set; }

		public CellPhone(SubPhone phone, SubCountry country, SubOperator @operator)
		{
			Phone = phone;
			Country = country;
			Operator = @operator;
		}

		public bool SendProp(string fileName)
		{
			FileInfoEx_Windows fileInfoEx_Windows = new FileInfoEx_Windows(FileInfoEx_FolderFile_Enums.File, fileName);
			FileInfoEx_Android fileInfoEx_Android = new FileInfoEx_Android(FileInfoEx_FolderFile_Enums.File, "/data/.bluestacks.prop");
			ReturnCode num = new FcCopyEx_Windows(fileInfoEx_Windows, CancellationToken.None).CopyFileToAndroidTo(fileInfoEx_Android);
			fileInfoEx_Windows.Delete();
			fileInfoEx_Android.Chmod("666");
			bool flag = num == ReturnCode.OK;
			Logs.L_4(S.Action.ADB, S.ADB.SET_PHONE, flag);
			return flag;
		}

		public bool CreateProp(string input, string outputFileName)
		{
			bool result = false;
			try
			{
				Replace(ref input, "ro.build.id", Phone.BuildId);
				Replace(ref input, "ro.build.display.id", Phone.BuildDisplayId);
				Replace(ref input, "ro.build.version.incremental", Phone.BuildVersionIncremental);
				Replace(ref input, "ro.build.version.release", Phone.BuildVersionRelease);
				Replace(ref input, "ro.build.version.security_patch", Phone.BuildVersionSecurity_patch);
				Replace(ref input, "ro.build.flavor", Phone.BuildFlavor);
				Replace(ref input, "ro.build.product", Phone.BuildProduct);
				Replace(ref input, "ro.product.model", Phone.ProductModel);
				Replace(ref input, "ro.product.brand", Phone.ProductBrand);
				Replace(ref input, "ro.product.name", Phone.ProductName);
				Replace(ref input, "ro.product.device", Phone.ProductDevice);
				Replace(ref input, "ro.product.board", Phone.ProductBoard);
				Replace(ref input, "ro.product.manufacturer", Phone.ProductManufacturer);
				Replace(ref input, "ro.board.platform", Phone.BoardPlatform);
				Replace(ref input, "ro.build.description", Phone.BuildDescription);
				Replace(ref input, "ro.build.fingerprint", Phone.BuildFingerprint);
				Replace(ref input, "ro.hardware", Phone.Hardware);
				Replace(ref input, "ro.com.google.clientidbase", Phone.ComGoogleClientidbase);
				Replace(ref input, "gsm.sim.operator.iso-country", Country.CountryCode);
				Replace(ref input, "gsm.operator.iso-country", Country.CountryCode);
				Replace(ref input, "gsm.sim.operator.alpha", Operator.OperatorName);
				Replace(ref input, "gsm.operator.alpha", Operator.OperatorName);
				Replace(ref input, "gsm.sim.operator.numeric", Operator.OperatorCode);
				Replace(ref input, "gsm.operator.numeric", Operator.OperatorCode);
				Replace(ref input, "gsm.sim.bstserial", Operator.BstSerial);
				Replace(ref input, "ro.build.date", Phone.BuildDate);
				Replace(ref input, "ro.build.date.utc", Phone.BuildDateUtc);
				Replace(ref input, "ro.build.user", Phone.BuildUser);
				Replace(ref input, "ro.build.host", Phone.BuildHost);
				Replace(ref input, "gsm.version.ril-impl", Phone.GsmVersionRilImpl);
				ReplaceSpecific(ref input, "#Specific Properties", Phone.SpecificProperties);
				File.WriteAllText(outputFileName, input);
				result = true;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.CreateProp, e);
			}
			return result;
		}

		private void Replace(ref string input, string search, object replacement)
		{
			input = Regex.Replace(input, search + "=.*\n", string.Format("{0}={1}\n", search, replacement));
		}

		private void ReplaceSpecific(ref string input, string search, object replacement)
		{
			input = Regex.Replace(input, search + ".*\n", string.Format("{0}\n", replacement));
		}

		private static DataTable GetObjectList(string query)
		{
			DataSet dataSet = new DataSet();
			try
			{
				using (OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Path.Combine(P.DIR.Tweaker.Utils, P.FILE.MDB.Phones) + ";Jet OLEDB:Database Password=f59a8aeb5f794833"))
				{
					oleDbConnection.Open();
					new OleDbDataAdapter(query, oleDbConnection).Fill(dataSet);
					oleDbConnection.Close();
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.LoadDb, e);
			}
			if (dataSet.Tables.Count <= 0)
			{
				return new DataTable();
			}
			return dataSet.Tables[0];
		}

		public static List<SubPhone> GetListPhones()
		{
			List<SubPhone> list = new List<SubPhone>();
			foreach (DataRow row in GetObjectList("SELECT * FROM phones").Rows)
			{
				list.Add(new SubPhone(row["PhoneName"], row["BuildId"], row["SDK"])
				{
					BuildDisplayId = row["BuildDisplayId"],
					BuildVersionRelease = row["BuildVersionRelease"],
					BuildVersionIncremental = row["BuildVersionIncremental"],
					BuildVersionSecurity_patch = row["BuildVersionSecurity_patch"],
					BuildFlavor = row["BuildFlavor"],
					BuildProduct = row["BuildProduct"],
					ProductModel = row["ProductModel"],
					ProductBrand = row["ProductBrand"],
					ProductName = row["ProductName"],
					ProductDevice = row["ProductDevice"],
					ProductBoard = row["ProductBoard"],
					ProductManufacturer = row["ProductManufacturer"],
					BoardPlatform = row["BoardPlatform"],
					BuildDescription = row["BuildDescription"],
					BuildFingerprint = row["BuildFingerprint"],
					ComGoogleClientidbase = row["ComGoogleClientidbase"],
					Hardware = row["Hardware"],
					BuildDate = row["BuildDate"],
					BuildDateUtc = row["BuildDateUtc"],
					BuildUser = row["BuildUser"],
					BuildHost = row["BuildHost"],
					GsmVersionRilImpl = row["GsmVersionRilImpl"],
					SpecificProperties = row["SpecificProperties"]
				});
			}
			list.Sort((SubPhone p1, SubPhone p2) => p1.PhoneName.CompareTo(p2.PhoneName));
			return list;
		}

		public static List<SubCountry> GetListCountries()
		{
			List<SubCountry> list = new List<SubCountry>();
			foreach (DataRow row in GetObjectList("SELECT * FROM countries").Rows)
			{
				list.Add(new SubCountry(row["CountryCode"], row["CountryName"]));
			}
			list.Sort((SubCountry c1, SubCountry c2) => c1.CountryName.CompareTo(c2.CountryName));
			return list;
		}

		public static List<SubOperator> GetListOperators()
		{
			List<SubOperator> list = new List<SubOperator>();
			foreach (DataRow row in GetObjectList("SELECT * FROM operators").Rows)
			{
				list.Add(new SubOperator(row["OperatorCode"], row["OperatorName"], row["CountryCode"])
				{
					BstSerial = (string)row["BstSerial"]
				});
			}
			return list;
		}
	}
}
