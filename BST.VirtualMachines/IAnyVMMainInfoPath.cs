namespace VirtualMachines
{
	public interface IAnyVMMainInfoPath
	{
		string ProgramDir { get; }

		string UserDataDir { get; }

		string AdbExe { get; }

		string VboxMgrExe { get; }

		string GetSharedFolderWindows(SharedFolders key);

		string GetSharedFolderAndroid(SharedFolders key);
	}
}
