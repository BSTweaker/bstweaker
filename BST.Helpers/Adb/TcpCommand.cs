using System;
using System.Net.Sockets;
using System.Text;
using NLog;

namespace Helpers.Adb
{
	public abstract class TcpCommand
	{
		protected Logger log = LogManager.GetCurrentClassLogger();

		protected bool Send(out string output, params string[] commands)
		{
			return Send(0, out output, commands);
		}

		protected bool Send(int receiveTimeout, out string output, params string[] commands)
		{
			bool result = false;
			StringBuilder stringBuilder = new StringBuilder();
			TcpClient tcpClient = null;
			try
			{
				TcpClient obj = new TcpClient
				{
					ReceiveTimeout = receiveTimeout
				};
				tcpClient = obj;
				using (obj)
				{
					tcpClient.Connect(AdbServer.Instance.Hostname, AdbServer.Instance.Port);
					foreach (string command in commands)
					{
						stringBuilder.Append(SendCommand(tcpClient, command));
					}
				}
				result = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			output = stringBuilder.ToString().Trim();
			return result;
		}

		protected string SendCommand(TcpClient tcp, string command)
		{
			string s = string.Format("{0}{1}", Encoding.UTF8.GetBytes(command).Length.ToString("X4"), command);
			NetworkStream stream = tcp.GetStream();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			stream.Write(bytes, 0, bytes.Length);
			byte[] array = new byte[4];
			int count = stream.Read(array, 0, array.Length);
			bool flag = Encoding.UTF8.GetString(array, 0, count).StartsWith("OKAY");
			if (flag && (command.StartsWith("host:transport") || command.StartsWith("host:kill")))
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array2 = new byte[1024];
			if (command.StartsWith("shell:"))
			{
				while (true)
				{
					count = stream.Read(array2, 0, array2.Length);
					if (count == 0)
					{
						break;
					}
					stringBuilder.Append(Encoding.UTF8.GetString(array2, 0, count));
				}
			}
			else if (!command.StartsWith("host:transport") && stream.Read(array, 0, array.Length) != 0)
			{
				while ((count = stream.Read(array2, 0, array2.Length)) != 0)
				{
					stringBuilder.Append(Encoding.UTF8.GetString(array2, 0, count));
				}
			}
			if (!flag)
			{
				throw new Exception("FAIL");
			}
			return stringBuilder.ToString();
		}
	}
}
