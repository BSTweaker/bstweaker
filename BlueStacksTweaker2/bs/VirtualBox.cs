using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace bs
{
	public class VirtualBox
	{
		public enum Redirect
		{
			RedirectStandardOutput,
			RedirectStandardError
		}

		private ProcessStartInfo psi;

		private Redirect redirect;

		public VirtualBox(string arguments, Redirect redirect)
		{
			psi = new ProcessStartInfo
			{
				FileName = Path.Combine(P.DIR.INSTALL_DIR, P.FILE.EXE.BSTK_VM_MGR),
				Arguments = arguments,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false
			};
			this.redirect = redirect;
		}

		public string Run()
		{
			try
			{
				Process process = Process.Start(psi);
				string text = (redirect.Equals(Redirect.RedirectStandardOutput) ? process.StandardOutput.ReadToEnd().Trim() : process.StandardError.ReadToEnd().Trim());
				if (!string.IsNullOrEmpty(text))
				{
					new Log(S.ACTION.VBOX, text, LogLevel.L_0).Write();
				}
				return text.Trim();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.VBOX, string.Format("{0} {1}", psi.FileName, psi.Arguments), e).Write();
				return string.Empty;
			}
		}

		public string RunWOLog()
		{
			try
			{
				Process process = Process.Start(psi);
				return (redirect.Equals(Redirect.RedirectStandardOutput) ? process.StandardOutput.ReadToEnd().Trim() : process.StandardError.ReadToEnd().Trim()).Trim();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.VBOX, string.Format("{0} {1}", psi.FileName, psi.Arguments), e).Write();
				return string.Empty;
			}
		}

		public void RunWORead()
		{
			try
			{
				psi.RedirectStandardOutput = false;
				psi.RedirectStandardError = false;
				Process.Start(psi);
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.VBOX, string.Format("{0} {1}", psi.FileName, psi.Arguments), e).Write();
			}
		}

		public static List<Child> GetChildForVdi(string FullPathToVdi)
		{
			List<Child> list = new List<Child>();
			string input = new VirtualBox("showhdinfo " + FullPathToVdi, Redirect.RedirectStandardOutput).Run();
			Match match = new Regex("Child UUIDs:([\\s\\S]*)").Match(input);
			if (match.Success)
			{
				string[] array = match.Groups[1].ToString().Trim().Split();
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text))
					{
						string pathForVdi = GetPathForVdi(text);
						if (!string.IsNullOrEmpty(pathForVdi) && !pathForVdi.Contains("_fd"))
						{
							list.Add(new Child
							{
								Name = "Child",
								UUID = text,
								FullPath = pathForVdi
							});
						}
					}
				}
			}
			return list;
		}

		public static string GetPathForVdi(string UUID)
		{
			string result = "";
			string input = new VirtualBox("showhdinfo " + UUID, Redirect.RedirectStandardOutput).RunWOLog();
			Match match = new Regex("Location:(.*)").Match(input);
			if (match.Success)
			{
				result = Path.GetFullPath(match.Groups[1].ToString().Trim());
			}
			return result;
		}

		private static bool Go(string Param)
		{
			return new Cmd(P.FILE.EXE.HD_DATA_MANAGER, Param, ProcessWindowStyle.Normal).Run();
		}

		public static void SetRam(int Size)
		{
			bool flag = true;
			try
			{
				flag = Go(string.Format("-setRam {0}", Size));
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.RUN, e).Write();
			}
			new Log(S.ACTION.RAM, Size, flag, LogLevel.L_5).Write();
		}
	}
}
