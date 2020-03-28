using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using NLog;

namespace Engine
{
	public class CellPhone
	{
		private Logger log = LogManager.GetCurrentClassLogger();

		public SubPhone Phone { get; private set; }

		public SubCountry Country { get; private set; }

		public SubOperator Operator { get; private set; }

		public CellPhone(SubPhone phone, SubCountry country, SubOperator @operator)
		{
			Phone = phone;
			Country = country;
			Operator = @operator;
		}

		private void Replace(ref string input, string search, object replacement)
		{
			input = Regex.Replace(input, search + "=.*\n", string.Format("{0}={1}\n", search, replacement));
		}

		private void ReplaceSpecific(ref string input, string search, object replacement)
		{
			input = Regex.Replace(input, search + ".*\n", string.Format("{0}\n", replacement));
		}

		public static List<SubPhone> GetListPhones()
		{
			List<SubPhone> list = new List<SubPhone>();
			string query = "SELECT * FROM phones";
			foreach (DataRow row in new DbAdapter().GetObjectList(query).Rows)
			{
				list.Add(new SubPhone(row["PhoneName"], row["BuildId"], row["SDK"])
				{
					BuildDisplayId = row["BuildDisplayId"]?.ToString(),
					BuildVersionRelease = row["BuildVersionRelease"]?.ToString(),
					BuildVersionIncremental = row["BuildVersionIncremental"]?.ToString(),
					BuildVersionSecurity_patch = row["BuildVersionSecurity_patch"]?.ToString(),
					BuildFlavor = row["BuildFlavor"]?.ToString(),
					BuildProduct = row["BuildProduct"]?.ToString(),
					ProductModel = row["ProductModel"]?.ToString(),
					ProductBrand = row["ProductBrand"]?.ToString(),
					ProductName = row["ProductName"]?.ToString(),
					ProductDevice = row["ProductDevice"]?.ToString(),
					ProductBoard = row["ProductBoard"]?.ToString(),
					ProductManufacturer = row["ProductManufacturer"]?.ToString(),
					BoardPlatform = row["BoardPlatform"]?.ToString(),
					BuildDescription = row["BuildDescription"]?.ToString(),
					BuildFingerprint = row["BuildFingerprint"]?.ToString(),
					ComGoogleClientidbase = row["ComGoogleClientidbase"]?.ToString(),
					Hardware = row["Hardware"]?.ToString(),
					BuildDate = row["BuildDate"]?.ToString(),
					BuildDateUtc = row["BuildDateUtc"]?.ToString(),
					BuildUser = row["BuildUser"]?.ToString(),
					BuildHost = row["BuildHost"]?.ToString(),
					GsmVersionRilImpl = row["GsmVersionRilImpl"]?.ToString(),
					SpecificProperties = row["SpecificProperties"]?.ToString()
				});
			}
			list.Sort((SubPhone p1, SubPhone p2) => p1.PhoneName.CompareTo(p2.PhoneName));
			return list;
		}

		public static List<SubCountry> GetListCountries()
		{
			List<SubCountry> list = new List<SubCountry>();
			string query = "SELECT * FROM countries";
			foreach (DataRow row in new DbAdapter().GetObjectList(query).Rows)
			{
				if (Convert.ToInt32(row["Check"]) == 1)
				{
					list.Add(new SubCountry(row["CountryCode"], row["CountryCodeISO"], row["CountryName"], row["PhoneCode"]));
				}
			}
			list.Sort((SubCountry c1, SubCountry c2) => c1.CountryName.CompareTo(c2.CountryName));
			return list;
		}

		public static List<SubOperator> GetListOperators()
		{
			List<SubOperator> list = new List<SubOperator>();
			string query = "SELECT * FROM operators";
			foreach (DataRow row in new DbAdapter().GetObjectList(query).Rows)
			{
				list.Add(new SubOperator(row["OperatorCode"], row["OperatorName"], row["CountryCode"]));
			}
			return list;
		}
	}
}
