using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Text.RegularExpressions;
using bs;

namespace bs2
{
	public class CellPhone
	{
		public class Phone
		{
			public string PhoneName { get; private set; }

			public string BuildId { get; private set; }

			public string SDK { get; private set; }

			public object BuildDisplayId { get; set; }

			public object BuildVersionIncremental { get; set; }

			public object BuildVersionRelease { get; set; }

			public object BuildVersionSecurity_patch { get; set; }

			public object BuildFlavor { get; set; }

			public object BuildProduct { get; set; }

			public object ProductModel { get; set; }

			public object ProductBrand { get; set; }

			public object ProductName { get; set; }

			public object ProductDevice { get; set; }

			public object ProductBoard { get; set; }

			public object ProductManufacturer { get; set; }

			public object BoardPlatform { get; set; }

			public object BuildDescription { get; set; }

			public object BuildFingerprint { get; set; }

			public object ComGoogleClientidbase { get; set; }

			public object Hardware { get; set; }

			public object BuildDate { get; set; }

			public object BuildDateUtc { get; set; }

			public object BuildUser { get; set; }

			public object BuildHost { get; set; }

			public object GsmVersionRilImpl { get; set; }

			public object SpecificProperties { get; set; }

			public Phone(object phoneName, object buildId, object sdk)
			{
				PhoneName = (string)phoneName;
				BuildId = (string)buildId;
				SDK = (string)sdk;
			}

			public override bool Equals(object obj)
			{
				if (obj == null)
				{
					return false;
				}
				if (obj is Phone)
				{
					return PhoneName == ((Phone)obj).PhoneName;
				}
				if (obj is string)
				{
					return PhoneName == (string)obj;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return PhoneName.GetHashCode();
			}
		}

		public class Operator
		{
			public string OperatorCode { get; private set; }

			public string OperatorName { get; private set; }

			public string CountryCode { get; private set; }

			public string BstSerial { get; set; }

			public Operator(object operatorCode, object operatorName, object countryCode)
			{
				OperatorCode = (string)operatorCode;
				OperatorName = (string)operatorName;
				CountryCode = (string)countryCode;
			}

			public override bool Equals(object obj)
			{
				if (obj == null)
				{
					return false;
				}
				if (obj is Operator)
				{
					return OperatorCode == ((Operator)obj).OperatorCode;
				}
				if (obj is string)
				{
					return OperatorCode == (string)obj;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return OperatorCode.GetHashCode();
			}
		}

		public class Country
		{
			public string CountryCode { get; private set; }

			public string CountryName { get; private set; }

			public Country(object countryCode, object countryName)
			{
				CountryCode = (string)countryCode;
				CountryName = (string)countryName;
			}

			public override bool Equals(object obj)
			{
				if (obj == null)
				{
					return false;
				}
				if (obj is Country)
				{
					return CountryCode == ((Country)obj).CountryCode;
				}
				if (obj is string)
				{
					return CountryCode == (string)obj;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return CountryCode.GetHashCode();
			}
		}

		public Phone phone { get; private set; }

		public Country country { get; private set; }

		public Operator operatorr { get; private set; }

		public CellPhone(Phone phone, Country country, Operator operatorr)
		{
			this.phone = phone;
			this.country = country;
			this.operatorr = operatorr;
		}

		public bool SendProp(string fileName)
		{
			bool flag = Adb.AdbConnected() && string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " touch /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " chmod 666 /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " cat /dev/null > /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run());
			if (flag)
			{
				string text = new Adb("push \"" + fileName + "\" " + Global.anr + "/data/.bluestacks.prop", (!Global.BlueStacksAdbNewRedirect) ? Adb.Redirect.RedirectStandardError : Adb.Redirect.RedirectStandardOutput).Run();
				flag = (text.Contains("100%") | text.Contains("bytes")) && string.IsNullOrEmpty(new Adb("shell \"" + Global.su0 + " chmod 664 /data/.bluestacks.prop\"", Adb.Redirect.RedirectStandardOutput).Run());
			}
			Logs.L_4(S.Action.ADB, S.ADB.SET_PHONE, flag);
			return flag;
		}

		public bool CreateProp(string input, string outputFileName)
		{
			bool result = false;
			try
			{
				Replace(ref input, "ro.build.id", phone.BuildId);
				Replace(ref input, "ro.build.display.id", phone.BuildDisplayId);
				Replace(ref input, "ro.build.version.incremental", phone.BuildVersionIncremental);
				Replace(ref input, "ro.build.version.release", phone.BuildVersionRelease);
				Replace(ref input, "ro.build.version.security_patch", phone.BuildVersionSecurity_patch);
				Replace(ref input, "ro.build.flavor", phone.BuildFlavor);
				Replace(ref input, "ro.build.product", phone.BuildProduct);
				Replace(ref input, "ro.product.model", phone.ProductModel);
				Replace(ref input, "ro.product.brand", phone.ProductBrand);
				Replace(ref input, "ro.product.name", phone.ProductName);
				Replace(ref input, "ro.product.device", phone.ProductDevice);
				Replace(ref input, "ro.product.board", phone.ProductBoard);
				Replace(ref input, "ro.product.manufacturer", phone.ProductManufacturer);
				Replace(ref input, "ro.board.platform", phone.BoardPlatform);
				Replace(ref input, "ro.build.description", phone.BuildDescription);
				Replace(ref input, "ro.build.fingerprint", phone.BuildFingerprint);
				Replace(ref input, "ro.hardware", phone.Hardware);
				Replace(ref input, "ro.com.google.clientidbase", phone.ComGoogleClientidbase);
				Replace(ref input, "gsm.sim.operator.iso-country", country.CountryCode);
				Replace(ref input, "gsm.operator.iso-country", country.CountryCode);
				Replace(ref input, "gsm.sim.operator.alpha", operatorr.OperatorName);
				Replace(ref input, "gsm.operator.alpha", operatorr.OperatorName);
				Replace(ref input, "gsm.sim.operator.numeric", operatorr.OperatorCode);
				Replace(ref input, "gsm.operator.numeric", operatorr.OperatorCode);
				Replace(ref input, "gsm.sim.bstserial", operatorr.BstSerial);
				Replace(ref input, "ro.build.date", phone.BuildDate);
				Replace(ref input, "ro.build.date.utc", phone.BuildDateUtc);
				Replace(ref input, "ro.build.user", phone.BuildUser);
				Replace(ref input, "ro.build.host", phone.BuildHost);
				Replace(ref input, "gsm.version.ril-impl", phone.GsmVersionRilImpl);
				ReplaceSpecific(ref input, "#Specific Properties", phone.SpecificProperties);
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

		public static List<Phone> GetListPhones()
		{
			List<Phone> list = new List<Phone>();
			foreach (DataRow row in GetObjectList("SELECT * FROM phones").Rows)
			{
				list.Add(new Phone(row["PhoneName"], row["BuildId"], row["SDK"])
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
			list.Sort((Phone p1, Phone p2) => p1.PhoneName.CompareTo(p2.PhoneName));
			return list;
		}

		public static List<Country> GetListCountries()
		{
			List<Country> list = new List<Country>();
			foreach (DataRow row in GetObjectList("SELECT * FROM countries").Rows)
			{
				list.Add(new Country(row["CountryCode"], row["CountryName"]));
			}
			list.Sort((Country c1, Country c2) => c1.CountryName.CompareTo(c2.CountryName));
			return list;
		}

		public static List<Operator> GetListOperators()
		{
			List<Operator> list = new List<Operator>();
			foreach (DataRow row in GetObjectList("SELECT * FROM operators").Rows)
			{
				list.Add(new Operator(row["OperatorCode"], row["OperatorName"], row["CountryCode"])
				{
					BstSerial = (string)row["BstSerial"]
				});
			}
			return list;
		}
	}
}
