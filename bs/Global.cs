using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.ServiceProcess;
using System.Threading;
using System.Windows.Forms;

namespace bs
{
	public static class Global
	{
		public static bool Debug = false;

		public static bool Refactoring = false;

		public static bool WorkerBusy = false;

		public static CancellationTokenSource tokenSource = null;

		public static Stopwatch stopwatchTotal = new Stopwatch();

		public static int X;

		public static int Y;

		public static App appSuperSu = new App
		{
			PackageName = "eu.chainfire.supersu",
			ActivityName = ".MainActivity",
			Name = "SuperSu",
			FullPath = Path.Combine(P.DIR.Tweaker.Utils, "SuperSU_v2.79.apk")
		};

		private static int autoCheck = 2;

		private static string siteAddress;

		private static Queue<string> queueLog = new Queue<string>(100);

		private static Queue<string> queueMessage = new Queue<string>(100);

		private static LogLevel logLevelCurrent = LogLevel.L_4;

		private static LogLevel logLevelMessage = LogLevel.L_5;

		private static BackgroundWorker worker = new BackgroundWorker();

		private static BackgroundWorker workerCheckUpdate = new BackgroundWorker();

		private static BackgroundWorker workerAdb = new BackgroundWorker();

		private static BackgroundWorker workerFC = new BackgroundWorker();

		private static BackgroundWorker workerScreen = new BackgroundWorker();

		private static BackgroundWorker workerCounter = new BackgroundWorker();

		private static BackgroundWorker workerCycle = new BackgroundWorker();

		private static object workerFCResult = new object();

		private static long dDBlockSize = 16777216L;

		private static BindingSource bsServicesList = new BindingSource();

		private static BindingSource bsDataSizeList = new BindingSource();

		public static int AutoCheck
		{
			get
			{
				return autoCheck;
			}
			set
			{
				autoCheck = value;
			}
		}

		public static bool BlueStacks3 { get; set; }

		public static bool BlueStacks35 { get; set; }

		public static bool BlueStacks3N { get; set; }

		public static bool BlueStacks4Pre { get; set; }

		public static string SiteAddress
		{
			get
			{
				if (!string.IsNullOrEmpty(siteAddress) && siteAddress.Length > 0 && siteAddress.Substring(siteAddress.Length - 1) != "/")
				{
					siteAddress += "/";
				}
				return siteAddress;
			}
			set
			{
				siteAddress = value;
			}
		}

		public static string SiteGuid { get; set; }

		public static BsGUID.HdUUIDState hHdUUIDState { get; set; }

		public static PremiumState pPremiumState { get; set; }

		public static PromoState pPromoState { get; set; }

		public static UpdaterState pUpdaterState { get; set; }

		public static ThemeState pThemeState { get; set; }

		public static List<Child> ChildsRoot { get; set; }

		public static List<Child> ChildsData { get; set; }

		public static List<Child> ChildsSDCard { get; set; }

		public static bool IsStopUpdate { get; set; }

		public static Queue<string> QueueLog
		{
			get
			{
				return queueLog;
			}
			set
			{
				queueLog = value;
			}
		}

		public static Queue<string> QueueMessage
		{
			get
			{
				return queueMessage;
			}
			set
			{
				queueMessage = value;
			}
		}

		public static LogLevel LogLevelCurrent
		{
			get
			{
				return logLevelCurrent;
			}
			set
			{
				logLevelCurrent = value;
			}
		}

		public static LogLevel LogLevelMessage
		{
			get
			{
				return logLevelMessage;
			}
			set
			{
				logLevelMessage = value;
			}
		}

		public static BindingSource BsServicesList
		{
			get
			{
				return bsServicesList;
			}
			set
			{
				bsServicesList = value;
			}
		}

		public static BindingSource BsDataSizeList
		{
			get
			{
				return bsDataSizeList;
			}
			set
			{
				bsDataSizeList = value;
			}
		}

		public static BackgroundWorker WorkerCheckUpdate
		{
			get
			{
				return workerCheckUpdate;
			}
			set
			{
				workerCheckUpdate = value;
			}
		}

		public static BackgroundWorker Worker
		{
			get
			{
				return worker;
			}
			set
			{
				worker = value;
			}
		}

		public static BackgroundWorker WorkerAdb
		{
			get
			{
				return workerAdb;
			}
			set
			{
				workerAdb = value;
			}
		}

		public static BackgroundWorker WorkerFC
		{
			get
			{
				return workerFC;
			}
			set
			{
				workerFC = value;
			}
		}

		public static BackgroundWorker WorkerCounter
		{
			get
			{
				return workerCounter;
			}
			set
			{
				workerCounter = value;
			}
		}

		public static DataTable DtDirectoryAndFileLeft { get; set; }

		public static DataTable DtDirectoryAndFileRight { get; set; }

		public static DataTable DtProfiles { get; set; }

		public static DataTable DtBackups { get; set; }

		public static FileInfoExtend CurrentPathFCLeft { get; set; }

		public static FileInfoExtend CurrentPathFCRight { get; set; }

		public static List<App> BackupAppList { get; set; }

		public static object WorkerFCResult
		{
			get
			{
				return workerFCResult;
			}
			set
			{
				workerFCResult = value;
			}
		}

		public static long DDBlockSize
		{
			get
			{
				return dDBlockSize;
			}
			set
			{
				dDBlockSize = value;
			}
		}

		public static bool IsBlueStacksRunning
		{
			get
			{
				if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.BlueStacks)).Length != 0)
				{
					return true;
				}
				if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.Bluestacks)).Length != 0)
				{
					return true;
				}
				List<BsServices.bsService> list = (List<BsServices.bsService>)BsServicesList.DataSource;
				if (list != null)
				{
					foreach (BsServices.bsService item in list)
					{
						if ((item.NameOfService == BsServices.NameOfService.BstHdAndroidSvc && item.StatusOfService == ServiceControllerStatus.Running) | (item.NameOfService == BsServices.NameOfService.BstHdPlusAndroidSvc && item.StatusOfService == ServiceControllerStatus.Running) | (item.NameOfService == BsServices.NameOfService.BstkDrv && item.StatusOfService == ServiceControllerStatus.Running))
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		public static bool IsRWMount { get; set; }

		public static bool IsCompressionStageOK { get; set; }

		public static bool IsAdbConnected { get; set; }

		public static bool IsSystemGuidExist { get; set; }

		public static BackgroundWorker WorkerScreen
		{
			get
			{
				return workerScreen;
			}
			set
			{
				workerScreen = value;
			}
		}

		public static BackgroundWorker WorkerCycle
		{
			get
			{
				return workerCycle;
			}
			set
			{
				workerCycle = value;
			}
		}
	}
}
