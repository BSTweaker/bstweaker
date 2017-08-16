using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;

namespace bs
{
	public static class BsServices
	{
		public class bsService
		{
			private NameOfService nameOfService;

			private ServiceControllerStatus statusOfService;

			public NameOfService NameOfService
			{
				get
				{
					return nameOfService;
				}
				set
				{
					nameOfService = value;
				}
			}

			public ServiceControllerStatus StatusOfService
			{
				get
				{
					return statusOfService;
				}
				set
				{
					statusOfService = value;
				}
			}

			public bsService(NameOfService nameOfService)
			{
				this.nameOfService = nameOfService;
				statusOfService = GetStatus(nameOfService);
			}
		}

		public enum NameOfService
		{
			BstHdAndroidSvc,
			BstHdDrv,
			BstHdPlusAndroidSvc,
			BstkDrv,
			BstHdLogRotatorSvc,
			BstkDrvERROR
		}

		private enum Controller
		{
			Service,
			Device
		}

		private static int TIMEOUT = 5;

		public static string UNKNOWN = "Unknown";

		public static List<bsService> GetBsServicesList()
		{
			List<bsService> list = new List<bsService>();
			foreach (NameOfService value in Enum.GetValues(typeof(NameOfService)))
			{
				if (new bsService(value).StatusOfService != 0)
				{
					list.Add(new bsService(value));
				}
			}
			return list;
		}

		public static void ServiceStartType(NameOfService nameOfService, string StartType)
		{
			bool flag = false;
			try
			{
				if (IsServiceExists(nameOfService))
				{
					string arguments = "config " + nameOfService.ToString() + " start= " + StartType;
					Utils.ProcessStartWithRedirectStandardError("sc", arguments);
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.CHANGE, nameOfService, e).Write();
			}
			new Log(S.ACTION.CHANGE, nameOfService, flag, LogLevel.L_0).Write();
		}

		public static ServiceControllerStatus GetStatus(NameOfService nameOfService)
		{
			if (!IsServiceExists(nameOfService))
			{
				return (ServiceControllerStatus)0;
			}
			return new ServiceController(nameOfService.ToString()).Status;
		}

		public static bool StartService(NameOfService nameOfService)
		{
			bool flag = false;
			try
			{
				if (IsServiceExists(nameOfService))
				{
					ServiceController serviceController = new ServiceController(nameOfService.ToString());
					if (serviceController.Status.Equals(ServiceControllerStatus.Stopped))
					{
						serviceController.Start();
						serviceController.WaitForStatus(ServiceControllerStatus.Running, new TimeSpan(0, 0, TIMEOUT));
					}
					flag = serviceController.Status.Equals(ServiceControllerStatus.Running);
				}
				new Log(S.ACTION.START, nameOfService, flag, LogLevel.L_4).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.START, nameOfService, e).Write();
			}
			return flag;
		}

		public static bool StopService(NameOfService nameOfService)
		{
			bool flag = false;
			try
			{
				if (IsServiceExists(nameOfService))
				{
					ServiceController serviceController = new ServiceController(nameOfService.ToString());
					if (!serviceController.Status.Equals(ServiceControllerStatus.Stopped))
					{
						serviceController.Stop();
						serviceController.WaitForStatus(ServiceControllerStatus.Stopped, new TimeSpan(0, 0, TIMEOUT));
					}
					flag = serviceController.Status.Equals(ServiceControllerStatus.Stopped);
				}
				else
				{
					flag = true;
				}
				new Log(S.ACTION.STOP, nameOfService, flag, LogLevel.L_4).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.STOP, nameOfService, e).Write();
			}
			return flag;
		}

		public static void StartStopService(NameOfService nameOfService, bool start)
		{
			if (start)
			{
				StartService(nameOfService);
			}
			else
			{
				StopService(nameOfService);
			}
		}

		private static Controller GetController(NameOfService nameOfService)
		{
			if (!nameOfService.Equals(NameOfService.BstHdDrv) && !nameOfService.Equals(NameOfService.BstkDrv))
			{
				return Controller.Service;
			}
			return Controller.Device;
		}

		private static bool IsServiceExists(NameOfService nameOfService)
		{
			try
			{
				foreach (ServiceController item in object.Equals(GetController(nameOfService), Controller.Device) ? ServiceController.GetDevices().ToList() : ServiceController.GetServices().ToList())
				{
					if (item.ServiceName.Equals(nameOfService.ToString()))
					{
						return true;
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(nameOfService, e).Write();
			}
			return false;
		}

		public static string SdShow(NameOfService nameOfService)
		{
			string text = string.Empty;
			try
			{
				if (IsServiceExists(nameOfService))
				{
					string arguments = "sdshow " + nameOfService.ToString();
					text = Utils.ProcessStartWithRedirectStandardOutput("sc", arguments);
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.GET, nameOfService, e).Write();
			}
			new Log(S.ACTION.GET, nameOfService, text, !string.IsNullOrEmpty(text), LogLevel.L_00).Write();
			return text;
		}

		public static bool SdSet(NameOfService nameOfService, string SD)
		{
			string value = string.Empty;
			try
			{
				if (IsServiceExists(nameOfService))
				{
					string arguments = "sdset " + nameOfService.ToString() + " " + SD;
					value = Utils.ProcessStartWithRedirectStandardOutput("sc", arguments);
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.SET, nameOfService, e).Write();
			}
			new Log(S.ACTION.SET, nameOfService, value, !string.IsNullOrEmpty(value), LogLevel.L_00).Write();
			return !string.IsNullOrEmpty(value);
		}
	}
}
