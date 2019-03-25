using System.ServiceProcess;

namespace bs
{
	public class BsService
	{
		public NameOfService NameOfService { get; set; }

		public ServiceControllerStatus StatusOfService { get; set; }

		public BsService(NameOfService nameOfService)
		{
			NameOfService = nameOfService;
			StatusOfService = BsServices.GetStatus(nameOfService);
		}
	}
}
