using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NLog;

namespace Helpers
{
	public class VBox
	{
		private readonly string pathToExe;

		private readonly object _syncObject = new object();

		private bool readStandartOutput = true;

		private bool readStandartError = true;

		private Logger log = LogManager.GetCurrentClassLogger();

		public event EventHandler<EventArgsProgress> PercentChanged;

		private void OnPercentChanged(object sender, EventArgsProgress e)
		{
			this.PercentChanged?.Invoke(sender, e);
		}

		public VBox(string pathToVbox)
		{
			pathToExe = pathToVbox;
		}

		public void DisableReadStandartError()
		{
			readStandartError = false;
		}

		public void DisableReadStandartOutput()
		{
			readStandartOutput = false;
		}

		public bool SendCommand(string command)
		{
			string output;
			return SendCommand(command, out output);
		}

		public bool SendCommand(string command, out string output, string filterPattern = null)
		{
			lock (_syncObject)
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					ProcessStartInfo processStartInfo = new ProcessStartInfo(pathToExe, command);
					processStartInfo.SetDefault();
					using (Process process = Process.Start(processStartInfo))
					{
						if (this.PercentChanged == null)
						{
							if (readStandartOutput)
							{
								stringBuilder.Append(LineReader(process.StandardOutput, filterPattern).Trim());
							}
							if (readStandartError)
							{
								stringBuilder.Append(LineReader(process.StandardError, filterPattern).Trim());
							}
						}
						else
						{
							if (readStandartOutput)
							{
								stringBuilder.Append(CharReader(process.StandardOutput).Trim());
							}
							if (readStandartError)
							{
								stringBuilder.Append(CharReader(process.StandardError).Trim());
							}
						}
					}
					return true;
				}
				catch (Exception value)
				{
					log.Error(value);
					return false;
				}
				finally
				{
					output = stringBuilder.ToString();
				}
			}
		}

		private string LineReader(StreamReader reader, string filterPattern)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text;
			while ((text = reader.ReadLine()) != null)
			{
				if (string.IsNullOrEmpty(filterPattern))
				{
					stringBuilder.Append(text);
				}
				else if (Regex.Match(text, filterPattern).Success)
				{
					stringBuilder.Append(text);
				}
			}
			return stringBuilder.ToString();
		}

		private string CharReader(StreamReader reader)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = -1;
			int num2;
			while ((num2 = reader.Read()) > -1)
			{
				stringBuilder.Append((char)num2);
				int num3 = ExtractPercent(stringBuilder.ToString());
				if (num3 != num)
				{
					num = num3;
					OnPercentChanged(this, new EventArgsProgress(num));
				}
			}
			return stringBuilder.ToString();
		}

		protected int ExtractPercent(string input)
		{
			Match match = Regex.Match(input, "(\\d{1,3})%", RegexOptions.RightToLeft);
			if (!match.Success)
			{
				return 0;
			}
			return Convert.ToInt32(match.Groups[1].Value);
		}
	}
}
