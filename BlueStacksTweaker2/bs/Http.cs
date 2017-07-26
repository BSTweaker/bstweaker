using System;
using System.IO;
using System.Net;
using System.Text;

namespace bs
{
	public class Http
	{
		private HttpWebRequest request;

		private string arguments;

		private string url;

		private WebProxy webProxy;

		public Http(string Url, string Arguments)
		{
			url = Url;
			arguments = Arguments;
		}

		public Http(string Url, string Arguments, WebProxy proxy)
		{
			url = Url;
			arguments = Arguments;
			webProxy = proxy;
		}

		public Http(string Url, WebProxy proxy)
		{
			url = Url;
			arguments = string.Empty;
			webProxy = proxy;
		}

		public Http(string Url)
		{
			url = Url;
			arguments = string.Empty;
		}

		public string Post(int TimeOut = 15)
		{
			string text = string.Empty;
			try
			{
				Console.WriteLine(url);
				request = (HttpWebRequest)WebRequest.Create(url);
				request.Timeout = TimeOut * 1000;
				request.AllowAutoRedirect = false;
				request.Method = "POST";
				if (webProxy != null)
				{
					request.Proxy = webProxy;
				}
				byte[] bytes = Encoding.UTF8.GetBytes(arguments);
				request.ContentType = "application/x-www-form-urlencoded";
				request.ContentLength = bytes.Length;
				Stream requestStream = request.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				text = new StreamReader(((HttpWebResponse)request.GetResponse()).GetResponseStream(), Encoding.UTF8).ReadToEnd();
				Console.WriteLine(text);
				new Log(S.ACTION.HTTP_POST, "Answer", text, LogLevel.L_0).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.HTTP_POST, e).Write();
			}
			return text.Trim();
		}

		public string Get(int TimeOut = 15)
		{
			string text = string.Empty;
			try
			{
				url += arguments;
				Console.WriteLine(url);
				request = (HttpWebRequest)WebRequest.Create(url);
				request.Timeout = TimeOut * 1000;
				request.AllowAutoRedirect = false;
				request.Method = "GET";
				request.ContentType = "text/html; charset=utf-8";
				request.KeepAlive = true;
				if (webProxy != null)
				{
					request.Proxy = webProxy;
				}
				text = new StreamReader(((HttpWebResponse)request.GetResponse()).GetResponseStream(), Encoding.UTF8).ReadToEnd();
				new Log(S.ACTION.HTTP_GET, "Answer", text, LogLevel.L_0).Write();
				Console.WriteLine(text);
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.HTTP_GET, e).Write();
			}
			return text.Trim();
		}
	}
}
