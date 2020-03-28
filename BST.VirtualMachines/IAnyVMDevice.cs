namespace VirtualMachines
{
	public interface IAnyVMDevice
	{
		bool SetIMEI(string value);

		bool SetAndroidId(string value);

		bool SetGps(double latitude, double longitude);

		bool SetIMSI(string value);

		bool SetSimSerial(string value);

		bool SetPhoneNumber(string value);

		string GetIMEI();

		string GetAndroidId();

		string GetIMSI();

		string GetSimSerial();

		string GetPhoneNumber();

		string GetWifiName();

		bool SetWiFiName(string value);

		bool SetPhone(string model, string brand, string manufacturer);

		bool SetPhoneOperator(string country_code, string phone_code, string operator_code, string operator_name);
	}
}
