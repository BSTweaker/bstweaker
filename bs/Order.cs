namespace bs
{
	public class Order
	{
		public string LinkForInstall { get; set; }

		public int InstallCount { get; set; }

		public int SaveCount { get; set; }

		public string PackageName { get; set; }

		public string MinAndroidVersion { get; set; }

		public string ScriptName { get; set; }

		public string ProxyListName { get; set; }

		public int InstallCountDone { get; set; }

		public int SaveCountDone { get; set; }
	}
}
