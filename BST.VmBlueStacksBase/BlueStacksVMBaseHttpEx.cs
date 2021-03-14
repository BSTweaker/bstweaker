using System.Collections.Generic;
using System.Text;
using System.Web;
using Helpers.HttpEx;
using NLog;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public class BlueStacksVMBaseHttpEx
	{
		private HttpEx httpEx;

		private int port;

		private Logger log = LogManager.GetCurrentClassLogger();

		public BlueStacksVMBaseHttpEx(Method method, PortType portType, string name, string args, Dictionary<string, string> data)
			: this(method, portType, name, args, Encode(data))
		{
		}

		public BlueStacksVMBaseHttpEx(Method method, PortType portType, string name, string args, string data = null)
		{
			RegistryManager.Instance.Guest.TryGetValue(name, out var value);
			if (value == null)
			{
				value = RegistryManager.Instance.Guest[BlueStacksVMBaseMain.DefaultName];
			}
			switch (portType)
			{
			case PortType.BstAdbPort:
				port = value.BstAdbPort;
				break;
			case PortType.BstAndroidPort:
				port = value.BstAndroidPort;
				break;
			case PortType.FrontendServerPort:
				port = value.FrontendServerPort;
				break;
			case PortType.PartnerServerPort:
				port = RegistryManager.Instance.PartnerServerPort;
				break;
			}
			if (method == Method.GET)
			{
				if (data != null)
				{
					httpEx = new HttpExGet(string.Format("http://127.0.0.1:{0}/{1}", port, args), data);
				}
				else
				{
					httpEx = new HttpExGet(string.Format("http://127.0.0.1:{0}/{1}", port, args));
				}
			}
			else if (data != null)
			{
				httpEx = new HttpExPost(string.Format("http://127.0.0.1:{0}/{1}", port, args), data);
			}
			else
			{
				httpEx = new HttpExPost(string.Format("http://127.0.0.1:{0}", port), args);
			}
			httpEx.AddHeaders("x_api_token", RegistryManager.Instance.ApiToken);
			httpEx.AddHeaders("vmname", name);
		}

		private static string Encode(Dictionary<string, string> data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> datum in data)
			{
				stringBuilder.AppendFormat("{0}={1}&", datum.Key, HttpUtility.UrlEncode(datum.Value));
			}
			char[] trimChars = new char[1] { '&' };
			return stringBuilder.ToString().TrimEnd(trimChars);
		}

		public string Send()
		{
			return httpEx.Send();
		}
	}
}
