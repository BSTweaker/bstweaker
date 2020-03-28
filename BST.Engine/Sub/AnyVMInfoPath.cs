using System;
using VirtualMachines;

namespace Engine.Sub
{
	public class AnyVMInfoPath
	{
		private IAnyVMMainInfoPath mainInfoPath;

		private AnyVMCollection anyVMCollection;

		public string CurrentVmDataDir { get; private set; }

		public string ProgramDir { get; private set; }

		public string UserDataDir { get; private set; }

		public event EventHandler<EventArgsBool> IsPrimaryChanged;

		private void OnIsPrimaryChanged(object sender, EventArgsBool e)
		{
			this.IsPrimaryChanged?.Invoke(sender, e);
		}

		public AnyVMInfoPath(IAnyVMMainInfoPath mainInfoPath, AnyVMCollection anyVMCollection)
		{
			this.mainInfoPath = mainInfoPath;
			this.anyVMCollection = anyVMCollection;
			ProgramDir = mainInfoPath.ProgramDir;
			UserDataDir = mainInfoPath.UserDataDir;
			anyVMCollection.IsPrimaryChanged += AnyVMCollection_IsPrimaryChanged;
		}

		private void UpdateVmInfo()
		{
			CurrentVmDataDir = anyVMCollection.GetInfoPath(anyVMCollection.GetPrimaryVmName).CurrentVmDataDir;
		}

		private void AnyVMCollection_IsPrimaryChanged(object sender, EventArgsBool e)
		{
			UpdateVmInfo();
			OnIsPrimaryChanged(sender, e);
		}
	}
}
