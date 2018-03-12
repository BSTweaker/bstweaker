using System.IO;

namespace bs
{
	public class Xposed
	{
		public static class s
		{
			public const string sGUID = "GUID";

			public const string sAPP_PREFERENCES = "xpref_config";

			public const string sFirstTime = "first_time";

			public const string sUNKNOWN = "unknown";

			public const string sAndroid_ID = "android_id";

			public const string sIMEI = "imei";

			public const string sSubscriberId = "subscriber_id";

			public const string sSimSerialNumber = "sim_serial_number";

			public const string sWiFiMAC = "mac_address";

			public const string sWiFiName = "wifi_name";

			public const string sAndroidSerial = "serial";

			public const string sBluetoothMAC = "bluetooth_mac";

			public const string sGoogleAdvID = "googlead_id";

			public const string sPhoneID = "display_id";

			public const string sPhoneRelease = "release";

			public const string sDateUtc = "dat_utc";

			public const string sPhoneModel = "model";

			public const string sPhoneBrand = "brand";

			public const string sPhoneName = "product";

			public const string sPhoneDevice = "device";

			public const string sPhoneBoard = "board";

			public const string sPhoneManufacturer = "manufacturer";

			public const string sPhoneDescription = "build_description";

			public const string sPhoneFingerprint = "build_fingerprint";

			public const string sLocale = "locale";

			public const string sRegion = "region";

			public const string sOperator = "operator";

			public const string sOperatorName = "operator_name";

			public const string sCountryIso = "country_iso";

			public const string sGoogleAccount = "google_account";
		}

		public static bool GetCurrentSetting(string path, string xpref_config)
		{
			bool flag = false;
			if (File.Exists(Path.Combine(path, xpref_config)))
			{
				File.Delete(Path.Combine(path, xpref_config));
			}
			flag = Adb.AdbConnected() && new Adb("pull -p /data/data/com.lab.acchanger/shared_prefs/xpref_config.xml \"" + Path.Combine(path, xpref_config) + "\"", Adb.Redirect.RedirectStandardError).Run().Contains("100%");
			Logs.L_3(S.Action.GetXposedSettings, flag);
			return flag;
		}

		public static bool SetCurrentSettings(string path, string xpref_config)
		{
			bool flag = Adb.AdbConnected();
			if (flag)
			{
				App app = new App
				{
					PackageName = "com.lab.acchanger",
					ActivityName = ".MainActivity"
				};
				string uidGuid = app.GetUidGuid();
				if (!string.IsNullOrEmpty(uidGuid))
				{
					app.Close();
					flag = string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 rm -rf /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 mkdir /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 chmod 777 /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 chown 2000.2000 /data/data/tmp", Adb.Redirect.RedirectStandardOutput).Run()) && new Adb("push \"" + Path.Combine(path, xpref_config) + "\" /data/data/tmp/xpref_config.xml", Adb.Redirect.RedirectStandardError).Run().Contains("bytes") && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 mv /data/data/tmp/xpref_config.xml /data/data/com.lab.acchanger/shared_prefs/xpref_config.xml", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 chown " + uidGuid + "." + uidGuid + " /data/data/com.lab.acchanger/shared_prefs/xpref_config.xml", Adb.Redirect.RedirectStandardOutput).Run()) && string.IsNullOrEmpty(new Adb("shell /system/xbin/bstk/su 0 chmod 666 /data/data/com.lab.acchanger/shared_prefs/xpref_config.xml", Adb.Redirect.RedirectStandardOutput).Run()) && app.Open("--ez auto true");
				}
				else
				{
					flag = false;
				}
			}
			Logs.L_3(S.Action.ChangeXposed, flag);
			return flag;
		}

		public static void Xml_for_android_creator(DeviceStatic device, string SimOperator, string Country, string Locale, string path, string file)
		{
			device.SimOperator = SimOperator;
			using (StreamWriter streamWriter = new StreamWriter(new FileStream(Path.Combine(path, file), FileMode.Create, FileAccess.Write)))
			{
				streamWriter.WriteLine("<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\" ?>");
				streamWriter.WriteLine("<map>");
			}
			using (StreamWriter streamWriter2 = new StreamWriter(new FileStream(Path.Combine(path, file), FileMode.Append, FileAccess.Write)))
			{
				streamWriter2.WriteLine(csharp_to_android("first_time", "false"));
				streamWriter2.WriteLine(csharp_to_android("imei", device.IMEI));
				streamWriter2.WriteLine(csharp_to_android("build_description", device.Build_description));
				streamWriter2.WriteLine(csharp_to_android("model", device.Product_Model));
				streamWriter2.WriteLine(csharp_to_android("android_id", device.AndroidID));
				streamWriter2.WriteLine(csharp_to_android("sim_serial_number", device.SimSerialNumber));
				streamWriter2.WriteLine(csharp_to_android("operator_name", device.SimOperatorName));
				streamWriter2.WriteLine(csharp_to_android("subscriber_id", device.SubscriberID));
				streamWriter2.WriteLine(csharp_to_android("board", device.Product_Board));
				streamWriter2.WriteLine(csharp_to_android("operator", device.SimOperator));
				streamWriter2.WriteLine(csharp_to_android("bluetooth_mac", ""));
				streamWriter2.WriteLine(csharp_to_android("mac_address", device.WiFIMAC));
				streamWriter2.WriteLine(csharp_to_android("manufacturer", device.Product_Manufacturer));
				streamWriter2.WriteLine(csharp_to_android("build_fingerprint", device.Build_fingerprint));
				streamWriter2.WriteLine(csharp_to_android("device", device.Product_Device));
				streamWriter2.WriteLine(csharp_to_android("brand", device.Product_Brand));
				streamWriter2.WriteLine(csharp_to_android("product", device.Product_Name));
				streamWriter2.WriteLine(csharp_to_android("serial", device.SerialNumber));
				streamWriter2.WriteLine(csharp_to_android("display_id", device.Build_Id));
				streamWriter2.WriteLine(csharp_to_android("release", device.Build_Version_Release));
				streamWriter2.WriteLine(csharp_to_android("wifi_name", device.WiFiName));
				streamWriter2.WriteLine(csharp_to_android("country_iso", Country));
				streamWriter2.WriteLine(csharp_to_android("region", Country));
				streamWriter2.WriteLine(csharp_to_android("locale", Country));
				streamWriter2.WriteLine(csharp_to_android("googlead_id", device.GAID));
				streamWriter2.WriteLine("</map>");
			}
		}

		private static string csharp_to_android(string Item, string Value)
		{
			return "<string name=\"" + Item + "\">" + Value + "</string>";
		}
	}
}
