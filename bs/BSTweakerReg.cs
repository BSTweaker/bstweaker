using System;
using System.IO;
using Microsoft.Win32;

namespace bs
{
	public static class BSTweakerReg
	{
		public static string Oem = "";

		public static string BlueStacksAndroid = "Android";

		public static string BlueStacksReg { get; set; }

		public static string BlueStacksGPReg { get; set; }

		public static string BlueStacksAndroidNum
		{
			get
			{
				return BlueStacksAndroid.Substring("Android".Length);
			}
		}

		private static string PathToBSTweaker
		{
			get
			{
				return Path.Combine("SOFTWARE", "BSTweaker");
			}
		}

		internal static BsRegistry.BsRegSummary Phone
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "Phone", RegistryValueKind.String);
			}
		}

		internal static BsRegistry.BsRegSummary PhoneOperator
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "PhoneOperator", RegistryValueKind.String);
			}
		}

		internal static BsRegistry.BsRegSummary PhoneCountry
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "PhoneCountry", RegistryValueKind.String);
			}
		}

		internal static BsRegistry.BsRegSummary Language
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "Language", RegistryValueKind.String);
			}
		}

		internal static BsRegistry.BsRegSummary LastCheckUpdate
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "LastCheckUpdate", RegistryValueKind.String);
			}
		}

		internal static BsRegistry.BsRegSummary CheckUpdateTimer
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "CheckUpdateTimer", RegistryValueKind.DWord);
			}
		}

		internal static BsRegistry.BsRegSummary LastDirectoryLeft
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "LastDirectoryLeft", RegistryValueKind.String);
			}
		}

		internal static BsRegistry.BsRegSummary LastDirectoryRight
		{
			get
			{
				return new BsRegistry.BsRegSummary(PathToBSTweaker, "LastDirectoryRight", RegistryValueKind.String);
			}
		}

		public static void WritePhone(string value)
		{
			BsRegistry.Write(Phone, value);
		}

		public static string ReadPhone()
		{
			return (string)BsRegistry.Read(Phone);
		}

		public static void WritePhoneOperator(string value)
		{
			BsRegistry.Write(PhoneOperator, value);
		}

		public static string ReadPhoneOperator()
		{
			return (string)BsRegistry.Read(PhoneOperator);
		}

		public static void WritePhoneCountry(string value)
		{
			BsRegistry.Write(PhoneCountry, value);
		}

		public static string ReadPhoneCountry()
		{
			return (string)BsRegistry.Read(PhoneCountry);
		}

		public static void WriteLanguage(string value)
		{
			BsRegistry.Write(Language, value);
		}

		public static string ReadLanguage()
		{
			return (string)BsRegistry.Read(Language);
		}

		public static string ReadCheckUpdateTimer()
		{
			string text = Convert.ToString(BsRegistry.Read(CheckUpdateTimer));
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return "2";
		}

		public static void WriteCheckUpdateTimer(string value)
		{
			BsRegistry.Write(CheckUpdateTimer, value);
		}

		public static DateTime ReadLastCheckUpdate()
		{
			DateTime result = DateTime.UtcNow.AddDays(-365.0);
			string text = (string)BsRegistry.Read(LastCheckUpdate, false);
			if (!string.IsNullOrEmpty(text))
			{
				DateTime.TryParse(text, out result);
			}
			return result;
		}

		public static void WriteLastCheckUpdate(DateTime value)
		{
			BsRegistry.Write(LastCheckUpdate, value.ToString());
		}

		public static void WriteLastDirectoryLeft(string value)
		{
			BsRegistry.Write(LastDirectoryLeft, value);
		}

		public static string ReadLastDirectoryLeft()
		{
			return (string)BsRegistry.Read(LastDirectoryLeft);
		}

		public static void WriteLastDirectoryRight(string value)
		{
			BsRegistry.Write(LastDirectoryRight, value);
		}

		public static string ReadLastDirectoryRight()
		{
			return (string)BsRegistry.Read(LastDirectoryRight);
		}
	}
}
