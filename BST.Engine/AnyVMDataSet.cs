using VirtualMachines;

namespace Engine
{
	public class AnyVMDataSet
	{
		private readonly object _syncObject = new object();

		private int progress = 100;

		private bool isConnected;

		private bool isBusy;

		private bool isListening;

		private bool isChecked;

		private bool isRunning;

		private bool isPrimary;

		private readonly string name;

		private IAnyVM anyVM;

		private IAnyVMInfo info;

		private IAnyVMInfoPath infoPath;

		private IAnyVMInfoProcess infoProcess;

		private IAnyVMRun run;

		private IAnyVMAdb adb;

		private IAnyVMDevice device;

		private IAnyVMDeviceExtend deviceExtend;

		private IAnyVMCompress compress;

		internal IAnyVMInfo Info => info ?? (info = anyVM.Info);

		internal IAnyVMInfoPath InfoPath => infoPath ?? (infoPath = anyVM.InfoPath);

		internal IAnyVMInfoProcess InfoProcess => infoProcess ?? (infoProcess = anyVM.InfoProcess);

		internal IAnyVMRun Run => run ?? (run = anyVM.Run);

		internal IAnyVMAdb Adb => adb ?? (adb = anyVM.Adb);

		internal IAnyVMCompress Compress => compress ?? (compress = anyVM.Compress);

		internal IAnyVMDevice Device => device ?? (device = anyVM.Device);

		internal IAnyVMDeviceExtend DeviceExtend => deviceExtend ?? (deviceExtend = anyVM.DeviceExtend);

		public bool IsConnected
		{
			get
			{
				return isConnected;
			}
			internal set
			{
				lock (_syncObject)
				{
					isConnected = value;
				}
			}
		}

		public bool IsBusy
		{
			get
			{
				return isBusy;
			}
			internal set
			{
				lock (_syncObject)
				{
					isBusy = value;
				}
			}
		}

		public bool IsChecked
		{
			get
			{
				return isChecked;
			}
			internal set
			{
				lock (_syncObject)
				{
					isChecked = value;
				}
			}
		}

		public bool IsRunning
		{
			get
			{
				return isRunning;
			}
			internal set
			{
				lock (_syncObject)
				{
					isRunning = value;
				}
			}
		}

		public bool IsPrimary
		{
			get
			{
				return isPrimary;
			}
			internal set
			{
				lock (_syncObject)
				{
					isPrimary = value;
				}
			}
		}

		public bool IsListening
		{
			get
			{
				return isListening;
			}
			internal set
			{
				lock (_syncObject)
				{
					isListening = value;
				}
			}
		}

		public int Progress
		{
			get
			{
				return progress;
			}
			internal set
			{
				lock (_syncObject)
				{
					progress = value;
				}
			}
		}

		public string VmName => name;

		public string Title => Info.Title;

		internal AnyVMDataSet(IAnyVM anyVM)
		{
			this.anyVM = anyVM;
			name = anyVM.Name;
		}
	}
}
