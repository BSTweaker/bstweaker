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
			BlueStacksDrv,
			BstHdAndroidSvc,
			BstHdDrv,
			BstHdPlusAndroidSvc,
			BstkDrv,
			BstHdLogRotatorSvc,
			BstkDrvERROR
		}

		public enum NameOfService4
		{
			BstkDrv
		}

		private enum Controller
		{
			Service,
			Device
		}

		private static int TIMEOUT = 10;

		public static string UNKNOWN = "Unknown";

		public static List<bsService> GetBsServicesList(int id = 0)
		{
			List<bsService> list = new List<bsService>();
			if (Global.BlueStacks3N)
			{
				if (new bsService(NameOfService.BstkDrv).StatusOfService != 0)
				{
					list.Add(new bsService(NameOfService.BstkDrv));
				}
				if (new bsService(NameOfService.BlueStacksDrv).StatusOfService != 0)
				{
					list.Add(new bsService(NameOfService.BlueStacksDrv));
				}
			}
			else
			{
				foreach (NameOfService value in Enum.GetValues(typeof(NameOfService)))
				{
					if (new bsService(value).StatusOfService != 0)
					{
						list.Add(new bsService(value));
					}
				}
			}
			Console.WriteLine(string.Format("ID:{0} {1}", id, "End"));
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
				Logs.E(S.Action.CHANGE, nameOfService, e);
			}
			Logs.L_3(S.Action.CHANGE, nameOfService, flag);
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
				Logs.L_4(S.Action.START, nameOfService, flag);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.START, nameOfService, e);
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
				Logs.L_00(S.Action.STOP, nameOfService, flag);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.STOP, nameOfService, e);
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
			if (!(nameOfService.Equals(NameOfService.BstHdDrv) | nameOfService.Equals(NameOfService.BstkDrv) | nameOfService.Equals(NameOfService.BlueStacksDrv)))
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
				Logs.E(nameOfService, e);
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
				Logs.E(S.Action.GET, nameOfService, e);
			}
			Logs.L_00(S.Action.GET, nameOfService, text, !string.IsNullOrEmpty(text));
			return text;
		}

		public static bool SdSet(NameOfService nameOfService, string SD)
		{
			string text = string.Empty;
			try
			{
				if (IsServiceExists(nameOfService))
				{
					string arguments = "sdset " + nameOfService.ToString() + " " + SD;
					text = Utils.ProcessStartWithRedirectStandardOutput("sc", arguments);
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.SET, nameOfService, e);
			}
			Logs.L_00(S.Action.SET, nameOfService, text, !string.IsNullOrEmpty(text));
			return !string.IsNullOrEmpty(text);
		}
	}
}
