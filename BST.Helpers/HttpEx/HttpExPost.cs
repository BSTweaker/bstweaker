using System;
using System.IO;
using System.Net;
using System.Text;

namespace Helpers.HttpEx
{
	public class HttpExPost : HttpEx
	{
		public HttpExPost(string url, string arguments)
			: base(url, arguments)
		{
			request = (HttpWebRequest)WebRequest.Create(url);
			request.AllowAutoRedirect = false;
			request.Method = "POST";
		}

		public override string Send(int timeOut = 15)
		{
			string text = "";
			try
			{
				request.Timeout = timeOut * 1000;
				byte[] bytes = Encoding.UTF8.GetBytes(arguments);
				request.ContentType = "application/x-www-form-urlencoded";
				request.ContentLength = bytes.Length;
				using (Stream stream = request.GetRequestStream())
				{
					stream.Write(bytes, 0, bytes.Length);
				}
				text = new StreamReader(((HttpWebResponse)request.GetResponse()).GetResponseStream(), Encoding.UTF8).ReadToEnd();
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return text.Trim();
		}
	}
}
