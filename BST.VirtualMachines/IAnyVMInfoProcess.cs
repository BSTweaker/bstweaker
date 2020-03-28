using System.Diagnostics;

namespace VirtualMachines
{
	public interface IAnyVMInfoProcess
	{
		Process GetProcess { get; }

		Process GetHeadlessProcess { get; }

		bool IsProcessRunning { get; }
	}
}
