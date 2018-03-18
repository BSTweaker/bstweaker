using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.ServiceProcess;

namespace bs
{
	public class bBsDynamicInfo
	{
		private bool IsBlueStacksProcessRunning
		{
			get
			{
				return Process.GetProcessesByName(Path.GetFileNameWithoutExtension(P.FILE.EXE.BlueStacks)).Length != 0;
			}
		}

		private bool IsBlueStacksServiceRunning
		{
			get
			{
				bool result = false;
				List<BsServices.bsService> bsServicesList = BsServices.GetBsServicesList();
				if (bsServicesList != null)
				{
					foreach (BsServices.bsService item in bsServicesList)
					{
						if ((item.NameOfService == BsServices.NameOfService.BstHdAndroidSvc && item.StatusOfService == ServiceControllerStatus.Running) | (item.NameOfService == BsServices.NameOfService.BstHdPlusAndroidSvc && item.StatusOfService == ServiceControllerStatus.Running) | (item.NameOfService == BsServices.NameOfService.BstkDrv && item.StatusOfService == ServiceControllerStatus.Running))
						{
							result = true;
							break;
						}
					}
				}
				return result;
			}
		}

		public bool IsBlueStacksRunning
		{
			get
			{
				bool flag = IsBlueStacksProcessRunning;
				if (!flag)
				{
					flag = IsBlueStacksServiceRunning;
				}
				return flag;
			}
		}
	}
}
