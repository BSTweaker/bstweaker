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
	public class Global
	{
		public static bool Debug { get; set; } = false;

		public static bool WorkerBusy = false;

		public static CancellationTokenSource tokenSource = null;

		public static int X;

		public static int Y;

		public static Stopwatch stopwatchTotal = new Stopwatch();

		public static List<string> listFavouriteFoldersLeft { get; set; } = new List<string>();

		private static string siteAddress;

		public static List<string> listFavouriteFoldersRight { get; set; } = new List<string>();

		public static App appSuperSu = new App
		{
			PackageName = "eu.chainfire.supersu",
			ActivityName = ".MainActivity",
			Name = "SuperSu",
			FullPath = Path.Combine(P.DIR.Tweaker.Utils, "SuperSU_v2.79.apk")
		};

		private static int autoCheck = 2;

		public static bool BlueStacksAdbNewRedirect { get; set; } = false;

		public static bool BlueStacksAdbLocked { get; set; } = false;

		public static bool BlueStacksAdb35Locked { get; set; } = false;

		private static BackgroundWorker worker = new BackgroundWorker();

		private static BackgroundWorker workerCheckUpdate = new BackgroundWorker();

		private static BackgroundWorker workerAdb = new BackgroundWorker();

		private static BackgroundWorker workerFC = new BackgroundWorker();

		private static BackgroundWorker workerScreen = new BackgroundWorker();

		private static BackgroundWorker workerCounter = new BackgroundWorker();

		public static bool Refactoring { get; set; }

		public static string anr
		{
			get
			{
				if (BlueStacksAdbLocked)
				{
					return "/data/anr/../..";
				}
				return "";
			}
		}

		public static string su0
		{
			get
			{
				return anr + "/system/xbin/bstk/su 0 ";
			}
		}

		private static BackgroundWorker workerCycle = new BackgroundWorker();

		private static long dDBlockSize = 16777216L;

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

		private static BindingSource bsServicesList = new BindingSource();

		private static BindingSource bsDataSizeList = new BindingSource();

		public static LogLevel LogLevelCurrent { get; set; } = LogLevel.L_4;

		public static bool BlueStacks3 { get; set; }

		public static bool BlueStacks35 { get; set; }

		public static bool BlueStacks3N { get; set; }

		public static bool BlueStacks4Pre { get; set; }

		public static bool BlueStacks4 { get; set; }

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

		public static List<Child> ChildsRoot { get; set; }

		public static List<Child> ChildsData { get; set; }

		public static List<Child> ChildsSDCard { get; set; }

		public static bool IsStopUpdate { get; set; }

		public static LogLevel LogLevelMessage { get; set; } = LogLevel.L_5;

		public static BackgroundWorker WorkerTimer { get; set; } = new BackgroundWorker();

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

		public static List<BsServices.bsService> ListServices = new List<BsServices.bsService>();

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

		public static DataTable DtProfiles { get; set; }

		public static DataTable DtBackups { get; set; }

		public static List<App> BackupAppList { get; set; }

		public static bool IsBlueStacksRunning
		{
			get
			{
				if (Refactoring)
				{
					Thread.Sleep(2500);
				}
				ListServices = BsServices.GetBsServicesList();
				if (ListServices != null)
				{
					foreach (BsServices.bsService listService in ListServices)
					{
						if ((listService.NameOfService == BsServices.NameOfService.BstHdAndroidSvc && listService.StatusOfService == ServiceControllerStatus.Running) | (listService.NameOfService == BsServices.NameOfService.BstHdPlusAndroidSvc && listService.StatusOfService == ServiceControllerStatus.Running) | (listService.NameOfService == BsServices.NameOfService.BstkDrv && listService.StatusOfService == ServiceControllerStatus.Running) | (listService.NameOfService == BsServices.NameOfService.BlueStacksDrv && listService.StatusOfService == ServiceControllerStatus.Running))
						{
							return true;
						}
					}
				}
				if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.BlueStacks)).Length != 0)
				{
					return true;
				}
				if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.Bluestacks)).Length != 0)
				{
					return true;
				}
				if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.Hd_Player)).Length != 0)
				{
					return true;
				}
				return false;
			}
		}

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
