using System;
using System.IO;
using System.Net;
using System.Text;

namespace Helpers.HttpEx
{
	public class HttpExGet : HttpEx
	{
		public HttpExGet(string url)
			: this(url, "")
		{
		}

		public HttpExGet(string url, string arg)
			: base(url, arg)
		{
			if (!string.IsNullOrEmpty(arguments))
			{
				base.url = base.url + "?" + arguments;
			}
			request = (HttpWebRequest)WebRequest.Create(base.url);
			request.AllowAutoRedirect = false;
			request.Method = "GET";
			request.ContentType = "text/html; charset=utf-8";
			request.KeepAlive = true;
		}

		public override string Send(int timeOut = 15)
		{
			string text = "";
			try
			{
				request.Timeout = timeOut * 1000;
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
