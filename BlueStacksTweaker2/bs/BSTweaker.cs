using System.IO;
using Microsoft.Win32;

namespace bs
{
	public static class BSTweaker
	{
		public static string BlueStacksReg = "BlueStacks";

		public static string BlueStacksGPReg = "BlueStacksGP";

		public static string BlueStacksAndroid = "Android";

		private static string PATH_TO_BSTWEAKER = Path.Combine("SOFTWARE", BlueStacksReg, "BSTweaker");

		internal static BsRegistry.BsRegSummary Phone = new BsRegistry.BsRegSummary(PATH_TO_BSTWEAKER, "Phone", RegistryValueKind.String);

		internal static BsRegistry.BsRegSummary Language = new BsRegistry.BsRegSummary(PATH_TO_BSTWEAKER, "Language", RegistryValueKind.String);

		public static void WritePhone(string value)
		{
			BsRegistry.Write(Phone, value);
		}

		public static string ReadPhone()
		{
			return (string)BsRegistry.Read(Phone);
		}

		public static void WriteLanguage(string value)
		{
			BsRegistry.Write(Language, value);
		}

		public static string ReadLanguage()
		{
			return (string)BsRegistry.Read(Language);
		}
	}
}
