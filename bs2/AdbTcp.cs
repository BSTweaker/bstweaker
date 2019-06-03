using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using bs;

namespace bs2
{
	public class AdbTcp
	{
		public enum AdbState
		{
			unknown,
			offline,
			device
		}

		private const string ERROR = "Error";

		private static readonly Lazy<AdbTcp> _lazy = new Lazy<AdbTcp>(() => new AdbTcp());

		public static AdbTcp Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		public string Device { get; set; } = "127.0.0.1:5555";

		public bool AdbConnected
		{
			get
			{
				return GetState() == AdbState.device;
			}
		}

		private AdbTcp()
		{
		}

		public string Connect(string device)
		{
			device = device.Replace(":5555", "");
			string text = Send("host:connect:" + device);
			Logs.L_0(S.Action.AdbTcp, text, true);
			return text;
		}

		public string Disconnect(string device)
		{
			return Send("host:disconnect:" + device);
		}

		public string SendMessage(string command)
		{
			return SendMessageFullCmd(Global.Instance.su0 + " " + command, Device);
		}

		public string SendMessage(string command, bool needLog)
		{
			return SendMessageFullCmd(Global.Instance.su0 + " " + command, Device, needLog);
		}

		public string SendMessageNoRoot(string command)
		{
			return SendMessageFullCmd(command, Device);
		}

		public string SendMessageNoRoot(string command, bool needLog)
		{
			return SendMessageFullCmd(command, Device, needLog);
		}

		private string SendMessageFullCmd(string command, string device = "", bool needLog = true)
		{
			command = command.Replace("shell ", "");
			string text = Send("host:transport:" + device, "shell:" + command);
			if (needLog && text != "device" && !text.Contains("daemon"))
			{
				Logs.L_1(S.Action.AdbTcp, command, text, true);
			}
			return text;
		}

		public string Devices()
		{
			Thread.Sleep(250);
			return Send("host:devices");
		}

		public void Kill_Server()
		{
			Utils.ProcessStartWithRedirectStandardOutput("cmd", "/C TASKKILL /IM \"HD-Adb*\" /F");
		}

		public void Start_ADB_Server(string pathToAdb)
		{
			Process.Start(new ProcessStartInfo(pathToAdb, "start-server")
			{
				RedirectStandardOutput = false,
				RedirectStandardInput = false,
				RedirectStandardError = false,
				UseShellExecute = false,
				CreateNoWindow = true,
				WindowStyle = ProcessWindowStyle.Hidden
			});
		}

		public AdbState GetState()
		{
			return GetState(Device);
		}

		public AdbState GetState(string device)
		{
			Thread.Sleep(250);
			string value = "";
			try
			{
				using (TcpClient tcpClient = new TcpClient
				{
					ReceiveTimeout = 10000
				})
				{
					tcpClient.Connect("127.0.0.1", 5037);
					value = Send_File(tcpClient, "host-serial:" + device + ":get-state");
					tcpClient.Close();
				}
			}
			catch (Exception ex)
			{
				Logs.L_1(S.Action.AdbTcp, ex.Message, false);
			}
			AdbState result;
			Enum.TryParse<AdbState>(value, out result);
			return result;
		}

		private string Send(params string[] commands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				TcpClient tcpClient = new TcpClient();
				tcpClient.Connect("127.0.0.1", 5037);
				foreach (string command in commands)
				{
					stringBuilder.Append(Send_File(tcpClient, command));
				}
				tcpClient.Close();
			}
			catch (Exception ex)
			{
				Logs.L_1(S.Action.AdbTcp, ex.Message, false);
			}
			return stringBuilder.ToString().Trim();
		}

		private string Send_File(TcpClient tcp, string command)
		{
			string s = string.Format("{0}{1}", Encoding.UTF8.GetBytes(command).Length.ToString("X4"), command);
			NetworkStream stream = tcp.GetStream();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			stream.Write(bytes, 0, bytes.Length);
			byte[] array = new byte[4];
			int count = stream.Read(array, 0, array.Length);
			string text = Encoding.UTF8.GetString(array, 0, count);
			if (!text.StartsWith("OKAY"))
			{
				throw new Exception(text);
			}
			if (command.StartsWith("host:transport") || command.StartsWith("host:kill"))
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
			else if (stream.Read(array, 0, array.Length) != 0)
			{
				while ((count = stream.Read(array2, 0, array2.Length)) != 0)
				{
					stringBuilder.Append(Encoding.UTF8.GetString(array2, 0, count));
				}
			}
			return stringBuilder.ToString();
		}
	}
}
