using System;
using Engine.Sub;
using NLog;
using VirtualMachines;

namespace Engine
{
	public class MainEngine : IDisposable
	{
		private static MainEngine _instance;

		private AnyVMCompress anyVMCompressor;

		private AnyVMCollection anyVMCollection;

		private AnyVMMonitor anyVMMonitor;

		private AnyVMMainDevice anyVMMainDevice;

		private AnyVMMainInfoPath anyVMMainInfoPath;

		private AnyVMMainInfo anyVMMainInfo;

		private AnyVMActions anyVMActions;

		private AdbServerMonitor adbServerMonitor;

		private AnyVMInfoPath anyVMInfoPath;

		private AnyVMDeviceExtend anyVMDeviceExtend;

		private AnyVMDevice anyVMDevice;

		private WebServer anyVMWebServer;

		private SpecificVMBSRoot specificVMBSRoot;

		private SpecificVMBSHelper specificVMBSHelper;

		private SpecificVMBSHiddenFeature specificVMBSHiddenFeature;

		private BSTest bSTest;

		private Logger log = LogManager.GetCurrentClassLogger();

		public static MainEngine Instance => _instance ?? (_instance = new MainEngine());

		public EmulatorSelector EmulatorSelector { get; }

		public AdbServerMonitor AdbServerMonitor => adbServerMonitor ?? (adbServerMonitor = new AdbServerMonitor(AnyVMCollection, AnyVMMain.Instance.InfoPath.AdbExe));

		public AnyVMActions AnyVMActions => anyVMActions ?? (anyVMActions = new AnyVMActions(AnyVMCollection));

		public AnyVMCollection AnyVMCollection => anyVMCollection ?? (anyVMCollection = new AnyVMCollection(AnyVMMain.Instance));

		public AnyVMMonitor AnyVMMonitor => anyVMMonitor ?? (anyVMMonitor = new AnyVMMonitor(AnyVMCollection));

		public AnyVMMainDevice AnyVMMainDevice => anyVMMainDevice ?? (anyVMMainDevice = new AnyVMMainDevice(AnyVMMain.Instance.Device, AnyVMCollection));

		public AnyVMMainInfo AnyVMMainInfo => anyVMMainInfo ?? (anyVMMainInfo = new AnyVMMainInfo(AnyVMMain.Instance.Info));

		public AnyVMMainInfoPath AnyVMMainInfoPath => anyVMMainInfoPath ?? (anyVMMainInfoPath = new AnyVMMainInfoPath(AnyVMMain.Instance.InfoPath));

		public AnyVMInfoPath AnyVMInfoPath => anyVMInfoPath ?? (anyVMInfoPath = new AnyVMInfoPath(AnyVMMain.Instance.InfoPath, AnyVMCollection));

		public AnyVMDevice AnyVMDevice => anyVMDevice ?? (anyVMDevice = new AnyVMDevice(AnyVMCollection));

		public AnyVMDeviceExtend AnyVMDeviceExtend => anyVMDeviceExtend ?? (anyVMDeviceExtend = new AnyVMDeviceExtend(AnyVMCollection));

		public AnyVMCompress AnyVMCompressor => anyVMCompressor ?? (anyVMCompressor = new AnyVMCompress(AnyVMCollection));

		public WebServer AnyVMWebServer => anyVMWebServer ?? (anyVMWebServer = new WebServer(AnyVMCollection));

		public SpecificVMBSRoot SpecificVMBSRoot => specificVMBSRoot ?? (specificVMBSRoot = new SpecificVMBSRoot(AnyVMCollection));

		public SpecificVMBSHelper SpecificVMBSHelper => specificVMBSHelper ?? (specificVMBSHelper = new SpecificVMBSHelper(AnyVMCollection));

		public SpecificVMBSHiddenFeature SpecificVMBSHiddenFeature => specificVMBSHiddenFeature ?? (specificVMBSHiddenFeature = new SpecificVMBSHiddenFeature(AnyVMCollection));

		public BSTest BSTest => bSTest ?? (bSTest = new BSTest());

		public event EventHandler<EventArgsEmulator> EmulatorChanged;

		private void OnEmulatorChanged(object sender, EventArgsEmulator e)
		{
			this.EmulatorChanged?.Invoke(sender, e);
		}

		public bool CheckVersionSupport(out string version)
		{
			return CheckSupport.IsVersionSupport(out version);
		}

		private MainEngine()
		{
			if (!CheckSupport.FindEmulator(Settings.Instance.Emulator, out var instance))
			{
				throw new Exception("Emulator not found (Registry)");
			}
			AnyVMMain.SetEmulator(instance);
			AnyVMMain.Instance.InitAsm();
			EmulatorSelector = new EmulatorSelector();
			EmulatorSelector.EmulatorChanged += EmulatorSelector_EmulatorChanged;
		}

		private void EmulatorSelector_EmulatorChanged(object sender, EventArgsEmulator e)
		{
			OnEmulatorChanged(sender, e);
		}

		public void Dispose()
		{
			AnyVMWebServer.Dispose();
			AdbServerMonitor.Dispose();
		}
	}
}
