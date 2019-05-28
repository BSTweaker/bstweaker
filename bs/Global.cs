using System;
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
		private static Global _global = null;

		private bool workerBusy;

		private bool workerSummaryInfoBusy;

		private bool isAdbConnected;

		private bool isBlueStacksRunning;

		public static CancellationTokenSource tokenSource = null;

		public static int X;

		public static int Y;

		public static List<string> listFavouriteFoldersLeft { get; set; } = new List<string>();

		public static Global Instance
		{
			get
			{
				if (_global == null)
				{
					_global = new Global();
				}
				return _global;
			}
		}

		public Stopwatch Sw { get; set; } = new Stopwatch();

		public bool WorkerBusy
		{
			get
			{
				return workerBusy;
			}
			set
			{
				workerBusy = value;
				UpdateEventDataStatus("WorkerBusy" + WorkerBusy.ToString());
			}
		}

		public bool WorkerSummaryInfoBusy
		{
			get
			{
				return workerSummaryInfoBusy;
			}
			set
			{
				workerSummaryInfoBusy = value;
				UpdateEventDataStatus("WorkerSummaryInfoBusy" + WorkerSummaryInfoBusy.ToString());
			}
		}

		public PatternStateEnum UpdaterState { get; set; }

		public PatternStateEnum ThemeState { get; set; }

		public PatternStateEnum PremiumState { get; set; }

		public PatternStateEnum PromoState { get; set; }

		public bool IsAdbConnected
		{
			get
			{
				return isAdbConnected;
			}
			set
			{
				if (value != isAdbConnected)
				{
					isAdbConnected = value;
					UpdateEventDataStatus("IsAdbConnected");
				}
			}
		}

		public bool IsBlueStacksRunning
		{
			get
			{
				return isBlueStacksRunning;
			}
			private set
			{
				if (value != isBlueStacksRunning)
				{
					isBlueStacksRunning = value;
					UpdateEventDataStatus("IsBlueStacksRunning");
				}
			}
		}

		public Instance CurrentInstance { get; set; }

		public LogLevel LogLevelCurrent { get; set; } = LogLevel.L_3;

		public LogLevel LogLevelMessage { get; set; } = LogLevel.L_5;

		public long DDBlockSize { get; set; } = 16777216L;

		public bool Debug { get; set; }

		public bool Refactoring { get; set; }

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

		public static List<string> listFavouriteFoldersRight { get; set; } = new List<string>();

		private static int autoCheck = 2;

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

		public static bool BlueStacksAdbLocked { get; set; } = false;

		public static bool BlueStacksAdb35Locked { get; set; } = false;

		public static bool BlueStacks3 { get; set; }

		public static bool BlueStacks35 { get; set; }

		public static bool BlueStacks64 { get; set; }

		public static bool BlueStacks3N { get; set; }

		public static bool BlueStacks4Pre { get; set; }

		public static BsGUID.HdUUIDState hHdUUIDState { get; set; }

		public static List<Child> ChildsRoot { get; set; }

		public static List<Child> ChildsData { get; set; }

		public static List<Child> ChildsSDCard { get; set; }

		public static BindingListEx<BsService> BsServicesBindingList { get; set; }

		public static List<BsService> BsServicesList { get; set; } = new List<BsService>();

		public static BindingSource BsDataSizeList { get; set; } = new BindingSource();

		public static BackgroundWorker WorkerCheckUpdate { get; set; } = new BackgroundWorker();

		public static BackgroundWorker Worker { get; set; } = new BackgroundWorker();

		public static BackgroundWorker WorkerTimer { get; set; } = new BackgroundWorker();

		public static BackgroundWorker WorkerAdb { get; set; } = new BackgroundWorker();

		public static BackgroundWorker WorkerFC { get; set; } = new BackgroundWorker();

		public static DataTable DtProfiles { get; set; }

		public static bool IsSystemGuidExist { get; set; }

		public event EventHandler<EventData> EventDataChanged;

		private Global()
		{
		}

		public void UpdateEventDataStatus(object sender)
		{
			this.EventDataChanged(sender, null);
		}

		public void IsBlueStacksRunningUpdateStatus()
		{
			bool flag = false;
			BsServicesList = BsServices.Instance.GetBsServicesList();
			foreach (BsService bsServices in BsServicesList)
			{
				if ((bsServices.NameOfService == NameOfService.BstHdAndroidSvc && bsServices.StatusOfService == ServiceControllerStatus.Running) | (bsServices.NameOfService == NameOfService.BstHdPlusAndroidSvc && bsServices.StatusOfService == ServiceControllerStatus.Running) | (bsServices.NameOfService == NameOfService.BstkDrv && bsServices.StatusOfService == ServiceControllerStatus.Running) | (bsServices.NameOfService == NameOfService.BlueStacksDrv && bsServices.StatusOfService == ServiceControllerStatus.Running))
				{
					flag = true;
				}
			}
			if (!flag && Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.BlueStacks)).Length != 0)
			{
				flag = true;
			}
			if (!flag && Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.Bluestacks)).Length != 0)
			{
				flag = true;
			}
			if (!flag && Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.Hd_Player)).Length != 0)
			{
				flag = true;
			}
			IsBlueStacksRunning = flag;
		}
	}
}
