namespace VirtualMachines
{
	public interface IAnyVMRun
	{
		bool StartVM();

		bool StopVM();

		bool RestartVm(int timeOut);
	}
}
