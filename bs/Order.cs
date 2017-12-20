using System.IO;
using System.Windows.Forms;

namespace bs
{
	public class Order
	{
		private string orderName = "NoName";

		public string LinkForInstall { get; set; }

		public int InstallCount { get; set; }

		public int SaveCount { get; set; }

		public string PackageName { get; set; }

		public string MinAndroidVersion { get; set; }

		public string ScriptName { get; set; }

		public string BlackList { get; set; }

		public int InstallCountDone { get; set; }

		public int SaveCountDone { get; set; }

		public string FolderOrder
		{
			get
			{
				if (OrderName == null)
				{
					return "";
				}
				return Path.Combine(P.DIR.Orders, OrderName);
			}
		}

		public string FolderDevice
		{
			get
			{
				return Path.Combine(FolderOrder, "Device");
			}
		}

		public string FolderBackups
		{
			get
			{
				return Path.Combine(FolderOrder, "Backups");
			}
		}

		public string FolderProxy
		{
			get
			{
				return Path.Combine(FolderOrder, "Proxy");
			}
		}

		public string OrderName
		{
			get
			{
				return orderName;
			}
			set
			{
				orderName = value;
			}
		}

		public static BindingSource GetListOrders()
		{
			BindingSource bindingSource = new BindingSource();
			foreach (Order item in Serialize.LoadListOrders())
			{
				bindingSource.Add(item);
			}
			return bindingSource;
		}
	}
}
