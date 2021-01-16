using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace Helpers.Adb
{
	public class AdbServer : TcpCommand, IDisposable
	{
		private string hostname = "127.0.0.1";

		private int port = 5037;

		private TcpClient tcpClient = new TcpClient();

		private readonly object _syncObject = new object();

		private static readonly Lazy<AdbServer> _lazy = new Lazy<AdbServer>(() => new AdbServer());

		private string lastNameAdbExe;

		private string lastPathToAdbExe;

		public static AdbServer Instance => _lazy.Value;

		public string Hostname => hostname;

		public int Port => port;

		public bool IsConnected
		{
			get
			{
				try
				{
					if (tcpClient != null && tcpClient.Client != null && tcpClient.Client.Connected)
					{
						if (tcpClient.Client.Poll(0, SelectMode.SelectRead))
						{
							byte[] buffer = new byte[1];
							if (tcpClient.Client.Receive(buffer, SocketFlags.Peek) == 0)
							{
								return false;
							}
							return true;
						}
						return true;
					}
					return false;
				}
				catch
				{
					return false;
				}
			}
		}

		private AdbServer()
		{
			if (int.TryParse(Environment.GetEnvironmentVariable("ANDROID_ADB_SERVER_PORT"), out var result) && result > 0 && result < 65535)
			{
				port = result;
			}
		}

		public void Kill(string pathToAdb)
		{
			try
			{
				ProcessEx.KillProcess(Path.GetFileNameWithoutExtension(pathToAdb).ToUpper());
				ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd", string.Format("/c for /f \"tokens=5\" %a in ('netstat -ano ^| findStr \"{0}\"') do @echo %a", port));
				processStartInfo.SetDefault();
				using (Process process = Process.Start(processStartInfo))
				{
					(process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd()).Split('\n', '\r').Select((string s) =>
					{
						int.TryParse(s, out var result);
						return result;
					}).Where((int s) => s != 0)
						.ToList()
						.ForEach((int pid) =>
						{
							ProcessEx.KillProcess(pid);
						});
				}
				log.Debug("Adb.Server. Kill");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public void Start(string pathToAdb)
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(pathToAdb, string.Format("-P {0} start-server", port));
				processStartInfo.SetDefault();
				using (Process process = Process.Start(processStartInfo))
				{
					AdbReader(process.StandardOutput).Trim();
				}
				log.Debug("Adb.Server. Start");
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		private string AdbReader(StreamReader reader)
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (reader.Peek() > -1)
			{
				stringBuilder.AppendLine(reader.ReadLine());
			}
			return stringBuilder.ToString();
		}

		public bool CheckConnect(string pathToAdb)
		{
			bool flag = false;
			try
			{
				if (pathToAdb != lastPathToAdbExe)
				{
					lastPathToAdbExe = pathToAdb;
					lastNameAdbExe = Path.GetFileNameWithoutExtension(pathToAdb).ToUpper();
				}
				if (Process.GetProcessesByName(lastNameAdbExe).Count() > 0)
				{
					flag = IsConnected;
					if (!flag)
					{
						tcpClient = new TcpClient(hostname, port);
						flag = IsConnected;
					}
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return flag;
		}

		public string Devices()
		{
			Send(out var output, "host:devices");
			return output;
		}

		public void Dispose()
		{
			((IDisposable)tcpClient).Dispose();
		}
	}
}
