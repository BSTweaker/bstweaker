using System;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace bs
{
	public class UUID
	{
		public class EUUID : Exception
		{
			public EUUID()
			{
			}

			public EUUID(string reason)
				: base(reason)
			{
			}
		}

		public class EUUIDLocalOnly : EUUID
		{
		}

		public class EUUIDNoAddress : EUUID
		{
		}

		public enum UUIDTYPE
		{
			GLOBAL,
			LOCAL
		}

		private static bool IsOneSystemIdentifierAvailable;

		private const long RPC_S_OK = 0L;

		private const long RPC_S_UUID_LOCAL_ONLY = 1824L;

		private const long RPC_S_UUID_NO_ADDRESS = 1739L;

		public static string sMachineGuid = string.Empty;

		private static int sPreviousFipsAlgorithmPolicy = -1;

		private static Stopwatch sw = new Stopwatch();

		public static string Key
		{
			get
			{
				return "03072008";
			}
		}

		public static string[] AdminsUuid
		{
			get
			{
				return new string[4] { "b88d6974-f61a-3599-e434-590d68615195", "b54f6bc4-272f-699a-d408-c8d263ddaced", "d62f0d2c-0591-383c-8365-67d967641965", "1bec1dc9-b277-7ba7-dade-6fae9286f193" };
			}
		}

		public static Guid GenerateUUID(UUIDTYPE type)
		{
			return CreateUniqueMachineGuid();
		}

		private static Guid CreateUniqueMachineGuid()
		{
			sw.Restart();
			if (string.IsNullOrEmpty(sMachineGuid))
			{
				IsOneSystemIdentifierAvailable = false;
				sMachineGuid = GetHash("CPU >> " + cpuId() + "\nBIOS >> " + biosId() + "\nBASE >> " + baseId() + "\nDISK >> " + getHDDId() + "\nMAC >> " + macId() + "\nMachineID >> " + getMachineID() + "\nBLUESTACKS >> " + getBluestacksID());
			}
			sw.Stop();
			Logs.L_4("Check time", sw.ElapsedMilliseconds, true);
			return new Guid(sMachineGuid);
		}

		private static string baseId()
		{
			return identifier("Win32_BaseBoard", "Model") + identifier("Win32_BaseBoard", "Manufacturer") + identifier("Win32_BaseBoard", "Name") + identifier("Win32_BaseBoard", "SerialNumber");
		}

		private static string biosId()
		{
			return identifier("Win32_BIOS", "Manufacturer") + identifier("Win32_BIOS", "SMBIOSBIOSVersion") + identifier("Win32_BIOS", "IdentificationCode") + identifier("Win32_BIOS", "SerialNumber") + identifier("Win32_BIOS", "ReleaseDate") + identifier("Win32_BIOS", "Version");
		}

		private static void CheckPreviousFIPSState()
		{
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Lsa");
				sPreviousFipsAlgorithmPolicy = (int)registryKey.GetValue("FIPSALGORITHMPOLICY", -1);
				registryKey.Close();
			}
			catch (Exception)
			{
				sPreviousFipsAlgorithmPolicy = 0;
			}
			if (sPreviousFipsAlgorithmPolicy == 1)
			{
				SetFIPSState(0);
			}
		}

		private static string cpuId()
		{
			string text = identifier("Win32_Processor", "ProcessorId");
			if (!(text == ""))
			{
				return text;
			}
			text = identifier("Win32_Processor", "Name");
			if (text == "")
			{
				text = identifier("Win32_Processor", "Manufacturer");
			}
			return text + identifier("Win32_Processor", "MaxClockSpeed");
		}

		private static string diskId()
		{
			return identifier("Win32_DiskDrive", "Model") + identifier("Win32_DiskDrive", "Manufacturer") + identifier("Win32_DiskDrive", "Signature") + identifier("Win32_DiskDrive", "TotalHeads");
		}

		private static string getBluestacksID()
		{
			return "acchanger";
		}

		private static string GetHash(string s)
		{
			if (!IsOneSystemIdentifierAvailable)
			{
				throw new EUUIDLocalOnly();
			}
			CheckPreviousFIPSState();
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			if (sPreviousFipsAlgorithmPolicy == 1)
			{
				SetFIPSState(sPreviousFipsAlgorithmPolicy);
			}
			byte[] bytes = aSCIIEncoding.GetBytes(s);
			return GetHexString(mD5CryptoServiceProvider.ComputeHash(bytes));
		}

		public static string getHDDId()
		{
			string text = string.Empty;
			try
			{
				string text2 = "C";
				ManagementObject managementObject = new ManagementObject("win32_logicaldisk.deviceid=\"" + text2 + ":\"");
				managementObject.Get();
				text = managementObject["VolumeSerialNumber"].ToString();
				if (!string.IsNullOrEmpty(text))
				{
					IsOneSystemIdentifierAvailable = true;
				}
			}
			catch (Exception)
			{
			}
			return text;
		}

		private static string GetHexString(byte[] bt)
		{
			string text = string.Empty;
			for (int i = 0; i < bt.Length; i++)
			{
				byte num = bt[i];
				int num2 = num & 0xF;
				int num3 = (num >> 4) & 0xF;
				text = ((num3 <= 9) ? (text + num3.ToString()) : (text + ((char)(num3 - 10 + 65)).ToString()));
				text = ((num2 <= 9) ? (text + num2.ToString()) : (text + ((char)(num2 - 10 + 65)).ToString()));
				switch (i)
				{
				case 3:
				case 5:
				case 7:
				case 9:
					text += "-";
					break;
				}
			}
			return text;
		}

		public static string getMachineID()
		{
			string result = string.Empty;
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography");
				if (registryKey != null)
				{
					result = (string)registryKey.GetValue("MachineGuid", string.Empty);
					IsOneSystemIdentifierAvailable = true;
				}
			}
			catch (Exception)
			{
			}
			return result;
		}

		private static string identifier(string wmiClass, string wmiProperty)
		{
			string text = "";
			try
			{
				foreach (ManagementObject instance in new ManagementClass(wmiClass).GetInstances())
				{
					if (!(text == ""))
					{
						continue;
					}
					try
					{
						object obj = instance[wmiProperty];
						if (obj != null)
						{
							text = obj.ToString();
						}
						IsOneSystemIdentifierAvailable = true;
						return text;
					}
					catch
					{
					}
				}
				return text;
			}
			catch (Exception)
			{
				return text;
			}
		}

		private static string identifier(string wmiClass, string wmiProperty, string wmiMustBeTrue)
		{
			string text = "";
			try
			{
				foreach (ManagementObject instance in new ManagementClass(wmiClass).GetInstances())
				{
					if (instance[wmiMustBeTrue].ToString() == "True" && text == "")
					{
						try
						{
							text = instance[wmiProperty].ToString();
							IsOneSystemIdentifierAvailable = true;
							return text;
						}
						catch
						{
						}
					}
				}
				return text;
			}
			catch (Exception)
			{
				return text;
			}
		}

		private static string macId()
		{
			return identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
		}

		private static void SetFIPSState(int state)
		{
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Lsa", true);
				registryKey.SetValue("FIPSALGORITHMPOLICY", state);
				registryKey.Flush();
				registryKey.Close();
			}
			catch (Exception)
			{
			}
		}

		[DllImport("rpcrt4.dll")]
		private static extern int UuidCreateSequential(out Guid guid);

		private static string videoId()
		{
			return identifier("Win32_VideoController", "DriverVersion") + identifier("Win32_VideoController", "Name");
		}
	}
}
