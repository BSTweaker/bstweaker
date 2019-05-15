using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace bs
{
	public class VirtualBox
	{
		public enum Redirect
		{
			RedirectStandardOutput,
			RedirectStandardError,
			Both
		}

		private ProcessStartInfo psi;

		private Redirect redirect;

		public VirtualBox(string arguments, Redirect redirect)
		{
			psi = new ProcessStartInfo
			{
				FileName = Path.Combine(RegistryManager.Instance.InstallDir, P.FILE.EXE.BstkVMMgr),
				Arguments = arguments,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				StandardOutputEncoding = Encoding.UTF8
			};
			this.redirect = redirect;
		}

		public string Run()
		{
			try
			{
				Process process = Process.Start(psi);
				string text = ((!redirect.Equals(Redirect.Both)) ? (redirect.Equals(Redirect.RedirectStandardOutput) ? process.StandardOutput.ReadToEnd().Trim() : process.StandardError.ReadToEnd().Trim()) : (process.StandardOutput.ReadToEnd().Trim() + process.StandardError.ReadToEnd().Trim()));
				if (!string.IsNullOrEmpty(text))
				{
					Logs.L_3(S.Action.VBOX, text);
				}
				return text.Trim();
			}
			catch (Exception e)
			{
				Logs.E(S.Action.VBOX, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
				return string.Empty;
			}
		}

		public string RunWithProgress()
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				string empty = string.Empty;
				Process process = Process.Start(psi);
				while (!process.StandardError.EndOfStream)
				{
					empty = ((char)process.StandardError.Read()).ToString();
					stringBuilder.Append(empty);
				}
				if (!string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					Logs.L_3(S.Action.VBOX, stringBuilder);
				}
				return stringBuilder.ToString();
			}
			catch (Exception e)
			{
				Logs.E(S.Action.VBOX, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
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
				Logs.E(S.Action.VBOX, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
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
				Logs.E(S.Action.VBOX, string.Format("{0} {1}", psi.FileName, psi.Arguments), e);
			}
		}

		public static List<Child> GetChildForVdi(string FullPathToVdi)
		{
			List<Child> list = new List<Child>();
			string text = new VirtualBox("showhdinfo " + FullPathToVdi, Redirect.Both).Run();
			Match match = new Regex("Child UUIDs:([\\s\\S]*)").Match(text);
			if (match.Success)
			{
				string[] array = match.Groups[1].ToString().Trim().Split();
				foreach (string text2 in array)
				{
					if (string.IsNullOrEmpty(text2))
					{
						continue;
					}
					foreach (Child item in GetChildForVdi(text2))
					{
						list.Insert(0, item);
					}
					string pathForVdi = GetPathForVdi(text2);
					if (!string.IsNullOrEmpty(pathForVdi) && !pathForVdi.Contains("_fd"))
					{
						list.Insert(0, new Child
						{
							Name = "Child",
							UUID = text2,
							FullPath = pathForVdi
						});
					}
					Logs.L_4(S.Action.GetChild, text2, true);
				}
			}
			else
			{
				Logs.L_4(S.Action.GetChild, FullPathToVdi + " has no childs\r\n", text, true);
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
			return new Cmd(P.FILE.EXE.HD_DataManager, Param, ProcessWindowStyle.Normal).Run();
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
				Logs.E(S.Action.RUN, e);
			}
			Logs.L_5(S.Action.RAM, Size, flag);
		}
	}
}
