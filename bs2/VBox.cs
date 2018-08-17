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

		public event EventHandler<ProgressInfoVboxEventArgs> Run_ProgressChanged;

		public VBox()
		{
			_ps = new Process();
		}

		private void Initialize(string arguments, Redirect redirect, CancellationToken token)
		{
			_psi = new ProcessStartInfo
			{
				FileName = Path.Combine(P.DIR.BS.InstallDir, P.FILE.EXE.BstkVMMgr),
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

		private ReturnCode RunWithProgress()
		{
			StringBuilder stringBuilder = new StringBuilder();
			ReturnCode returnCode;
			try
			{
				string empty = string.Empty;
				_ps.Start();
				StreamReader streamReader = (Redirect.RedirectStandardError.Equals(_redirect) ? _ps.StandardError : _ps.StandardOutput);
				this.Run_ProgressChanged(this, new ProgressInfoVboxEventArgs(0));
				while (!streamReader.EndOfStream)
				{
					_token.ThrowIfCancellationRequested();
					empty = ((char)streamReader.Read()).ToString();
					stringBuilder.Append(empty);
					int percentFromStringVB = GetPercentFromStringVB(stringBuilder.ToString());
					this.Run_ProgressChanged(this, new ProgressInfoVboxEventArgs(percentFromStringVB));
					Thread.Sleep(1);
				}
				this.Run_ProgressChanged(this, new ProgressInfoVboxEventArgs(100));
				returnCode = ReturnCode.OK;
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
			Logs.L_3(S.Action.VBOX, returnCode == ReturnCode.OK);
			return returnCode;
		}

		public ReturnCode Compress(Info.BsDiskInfo bsDiskInfo, CancellationToken token)
		{
			string arguments = "modifyhd \"" + bsDiskInfo.FullPath + "\" --compact";
			Initialize(arguments, Redirect.RedirectStandardError, token);
			return RunWithProgress();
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
