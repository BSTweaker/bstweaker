using System;
using System.IO.Pipes;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using NLog;

namespace VmMemu7.Internal.Pipe
{
	public abstract class MemuPipeBase
	{
		protected readonly Logger log = LogManager.GetCurrentClassLogger();

		protected NamedPipeClientStream _pipeClient;

		protected bool _isNeedEnter;

		protected bool _isReadAnswerToEnd;

		protected static Func<string, string> fId = (string n) =>
		{
			string text = Regex.Replace(n, "MEmu.?", "");
			return (!string.IsNullOrEmpty(text)) ? text : "0";
		};

		protected void CheckConnection(int timeout)
		{
			if (!_pipeClient.IsConnected)
			{
				_pipeClient.Connect(timeout);
			}
		}

		protected MemuPipeBase(string pipeName, bool needEnter, bool readToEnd)
		{
			try
			{
				_isNeedEnter = needEnter;
				_isReadAnswerToEnd = readToEnd;
				_pipeClient = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.WriteThrough, TokenImpersonationLevel.Impersonation);
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public bool SendCommand(string command, out string answer)
		{
			return Send(command, true, out answer);
		}

		public bool SendCommand(string command)
		{
			string answer;
			return Send(command, false, out answer);
		}

		protected bool Send(string command, bool read, out string answer)
		{
			bool result = false;
			if (_isNeedEnter)
			{
				command += "\n";
			}
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				CheckConnection(1000);
				byte[] bytes = Encoding.UTF8.GetBytes(command);
				_pipeClient.Write(bytes, 0, bytes.Length);
				_pipeClient.Flush();
				_pipeClient.WaitForPipeDrain();
				if (read)
				{
					byte[] array = new byte[2048];
					int count;
					while ((count = _pipeClient.Read(array, 0, array.Length)) != 0)
					{
						stringBuilder.Append(Encoding.UTF8.GetString(array, 0, count));
						if (!_isReadAnswerToEnd)
						{
							break;
						}
					}
				}
				Stop();
				result = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			answer = stringBuilder.ToString();
			return result;
		}

		private void Stop()
		{
			_pipeClient?.Close();
			_pipeClient?.Dispose();
		}
	}
}
