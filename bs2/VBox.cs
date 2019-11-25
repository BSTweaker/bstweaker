using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using bs;

namespace bs2
{
	public class VBox
	{
		private Process _ps;

		private ProcessStartInfo _psi;

		private Redirect _redirect;

		private CancellationToken _token;

		public event EventHandler<ProgressInfoVboxEventArgs> Run_PercentChanged;

		public VBox(string arguments, Redirect redirect, CancellationToken token)
		{
			_ps = new Process();
			_psi = new ProcessStartInfo
			{
				FileName = Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.BstkVMMgr),
				Arguments = arguments,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			};
			_ps.StartInfo = _psi;
			_redirect = redirect;
			_token = token;
		}

		public ReturnCode RunWithReturnCode()
		{
			return RunWithReturnCode("");
		}

		public ReturnCode RunWithReturnCode(params string[] valueToMatch)
		{
			return RunWithReturnCode(false, valueToMatch);
		}

		public ReturnCode RunWithReturnCode(bool exactMatch, params string[] valueToMatch)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ReturnCode returnCode;
			try
			{
				string empty = string.Empty;
				_ps.Start();
				StreamReader streamReader = (Redirect.RedirectStandardError.Equals(_redirect) ? _ps.StandardError : _ps.StandardOutput);
				StreamReader streamReader2 = (Redirect.RedirectStandardError.Equals(_redirect) ? _ps.StandardOutput : _ps.StandardError);
				EventHandler<ProgressInfoVboxEventArgs> eventHandler = this.Run_PercentChanged;
				if (eventHandler != null)
				{
					eventHandler(this, new ProgressInfoVboxEventArgs(0));
				}
				if (this.Run_PercentChanged != null)
				{
					while (!streamReader.EndOfStream)
					{
						_token.ThrowIfCancellationRequested();
						empty = ((char)streamReader.Read()).ToString();
						stringBuilder.Append(empty);
						int percentFromStringVB = GetPercentFromStringVB(stringBuilder.ToString());
						this.Run_PercentChanged(this, new ProgressInfoVboxEventArgs(percentFromStringVB));
					}
				}
				else
				{
					stringBuilder.Append(streamReader.ReadToEnd().Trim());
				}
				stringBuilder.Append(streamReader2.ReadToEnd().Trim());
				EventHandler<ProgressInfoVboxEventArgs> eventHandler2 = this.Run_PercentChanged;
				if (eventHandler2 != null)
				{
					eventHandler2(this, new ProgressInfoVboxEventArgs(100));
				}
				if (valueToMatch != null && valueToMatch.Length == 1 && string.IsNullOrEmpty(valueToMatch[0]))
				{
					returnCode = ReturnCode.OK;
				}
				else
				{
					returnCode = ReturnCode.Error;
					foreach (string value in valueToMatch)
					{
						if (exactMatch)
						{
							if (stringBuilder.ToString().Equals(value))
							{
								returnCode = ReturnCode.OK;
								break;
							}
						}
						else if (stringBuilder.ToString().Contains(value))
						{
							returnCode = ReturnCode.OK;
							break;
						}
					}
				}
			}
			catch (OperationCanceledException)
			{
				returnCode = ReturnCode.Cancelled;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.VBOX, string.Format("{0} {1}", _psi.FileName, _psi.Arguments), e);
				returnCode = ReturnCode.Error;
			}
			Logs.L_3(S.Action.VBOX, "Output:" + ((stringBuilder != null) ? stringBuilder.ToString() : null), returnCode == ReturnCode.OK);
			return returnCode;
		}

		private int GetPercentFromStringVB(string input)
		{
			int result = -1;
			int num = input.LastIndexOf("%");
			if (num != -1 && num != 1)
			{
				int.TryParse(input.Substring(num - 2, 2), out result);
			}
			switch (result)
			{
			default:
				return result;
			case 0:
				return 100;
			case -1:
				return 0;
			}
		}
	}
}
