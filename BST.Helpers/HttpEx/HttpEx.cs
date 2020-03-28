using System.Net;
using NLog;

namespace Helpers.HttpEx
{
	public abstract class HttpEx
	{
		protected HttpWebRequest request;

		protected string arguments;

		protected string url;

		protected Logger log = LogManager.GetCurrentClassLogger();

		public HttpEx(string url, string arguments)
		{
			this.url = url;
			this.arguments = arguments;
		}

		public abstract string Send(int timeOut = 15);

		public void AddHeaders(string header, string value)
		{
			request.Headers.Add(header, value);
		}
	}
}
