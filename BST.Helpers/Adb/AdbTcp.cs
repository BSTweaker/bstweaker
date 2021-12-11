using System;
using System.Net.Sockets;

namespace Helpers.Adb
{
	public class AdbTcp : TcpCommand
	{
		private string device;

		private string hostname;

		private int port;

		private AdbTcp()
		{
		}

		public AdbTcp(string hostname, int port)
		{
			this.hostname = hostname;
			this.port = port;
			device = string.Format("{0}:{1}", hostname, port);
		}

		public string Connect()
		{
			Cports.CloseByPort(hostname, port);
			Send(1000, out var output, "host:connect:" + device);
			return output;
		}

		public string Disconnect()
		{
			Send(1000, out var output, "host:disconnect:" + device);
			return output;
		}

		public bool SendMessage(string command)
		{
			string answer;
			return SendMessage(command, out answer, true);
		}

		public bool SendMessage(string command, out string answer, bool needLog)
		{
			command = command.Replace("shell ", "");
			return Send(out answer, "host:transport:" + device, "shell:" + command);
		}

		public AdbState GetState()
		{
			string value = "";
			try
			{
				using (TcpClient tcpClient = new TcpClient
				{
					ReceiveTimeout = 1000
				})
				{
					tcpClient.Connect(AdbServer.Instance.Hostname, AdbServer.Instance.Port);
					value = SendCommand(tcpClient, "host-serial:" + device + ":get-state");
				}
			}
			catch (Exception exception)
			{
				log.Error(exception, device);
			}
			Enum.TryParse<AdbState>(value, out var result);
			return result;
		}
	}
}
