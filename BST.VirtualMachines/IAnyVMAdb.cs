using Helpers.Adb;

namespace VirtualMachines
{
	public interface IAnyVMAdb
	{
		string Hostname { get; }

		int Port { get; }

		string Su { get; set; }

		bool IsSpecificBusybox { get; }

		void ConnectAdb();

		bool RunAsRoot(string cmd, out string answer, bool needLog);

		bool RunAsNoRoot(string cmd, out string answer, bool needLog);

		void OpenShell();

		AdbState GetState();
	}
}
