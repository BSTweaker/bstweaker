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

		public Http(string Url, string Arguments)
		{
			url = Url;
			arguments = Arguments;
		}

		public Http(string Url)
			: this(Url, "")
		{
		}

		public string Post(int TimeOut = 15)
		{
			string text = string.Empty;
			try
			{
				if (Global.Instance.Refactoring)
				{
					Console.WriteLine(url);
				}
				request = (HttpWebRequest)WebRequest.Create(url);
				request.Timeout = TimeOut * 1000;
				request.AllowAutoRedirect = false;
				request.Method = "POST";
				AddCommonRequestHeaders(ref request);
				byte[] bytes = Encoding.UTF8.GetBytes(arguments);
				request.ContentType = "application/x-www-form-urlencoded";
				request.ContentLength = bytes.Length;
				Stream requestStream = request.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				text = new StreamReader(((HttpWebResponse)request.GetResponse()).GetResponseStream(), Encoding.UTF8).ReadToEnd();
				if (Global.Instance.Refactoring)
				{
					Console.WriteLine(text);
				}
				Logs.L_3(S.Action.HTTP_POST, "Answer", text, true);
			}
			catch (Exception e)
			{
				Logs.E(S.Action.HTTP_POST, url, e);
			}
			return text.Trim();
		}

		public string Get(int TimeOut = 15)
		{
			string text = string.Empty;
			try
			{
				url += arguments;
				Logs.L_3("Url", url, true);
				request = (HttpWebRequest)WebRequest.Create(url);
				request.Timeout = TimeOut * 1000;
				request.AllowAutoRedirect = false;
				request.Method = "GET";
				request.ContentType = "text/html; charset=utf-8";
				request.KeepAlive = true;
				AddCommonRequestHeaders(ref request);
				text = new StreamReader(((HttpWebResponse)request.GetResponse()).GetResponseStream(), Encoding.UTF8).ReadToEnd();
				if (Global.Instance.Refactoring)
				{
					Console.WriteLine(text);
				}
			}
			catch (Exception ex)
			{
				Logs.E(S.Action.HTTP_GET, url, ex);
				if (Global.Instance.Refactoring)
				{
					Console.WriteLine(ex.Message);
				}
			}
			return text.Trim();
		}

		public static void AddCommonRequestHeaders(ref HttpWebRequest req)
		{
			if (req.RequestUri.Host.Contains("localhost") || req.RequestUri.Host.Contains("127.0.0.1"))
			{
				string apiToken = RegistryManager.Instance.ApiToken;
				if (!string.IsNullOrEmpty(apiToken))
				{
					req.Headers.Set("x_api_token", apiToken);
				}
				if (Global.Instance.Refactoring)
				{
					req.Headers.Set("vmname", "Android_1");
				}
			}
			else
			{
				req.Headers.Remove("x_api_token");
			}
		}
	}
}
