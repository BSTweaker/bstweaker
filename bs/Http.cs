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
				Logs.L_3(S.ACTION.HTTP_POST, "Answer", text);
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.HTTP_POST, url, e);
			}
			return text.Trim();
		}

		public string Get(bool UsePass, int TimeOut = 15)
		{
			string text = string.Empty;
			try
			{
				if (UsePass)
				{
					arguments += string.Format("&{0}={1}", Sql.ParName.login, Global.SiteLogin);
					arguments += string.Format("&{0}={1}", Sql.ParName.password, Global.SitePassword);
				}
				url += arguments;
				Console.WriteLine(url);
				Logs.L_3("Url", url, true);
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
				Logs.L_3(S.ACTION.HTTP_GET, "Answer", text);
				Console.WriteLine(text);
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.HTTP_GET, url, e);
			}
			return text.Trim();
		}
	}
}
