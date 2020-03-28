namespace VirtualMachines
{
	public class VmCreateParam
	{
		public int AndroidVersion { get; set; }

		public string Arch { get; set; }

		public VmCreateParam()
		{
			AndroidVersion = 71;
			Arch = "x86";
		}
	}
}
