using System.Text.RegularExpressions;
using System.Threading;
using NLog;
using VirtualMachines;

namespace FileEx
{
	public class FileInfoExA : IFileDirInfoExA, IFileDirInfoEx, IFileInfoEx
	{
		private readonly Actions actions;

		private readonly string fileName;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public string DirectoryName => PathExA.GetDirectoryName(fileName);

		public string Name => PathExA.GetFileName(fileName);

		public string FullName => fileName;

		public bool Exists => FileExA.Exists(fileName, actions);

		public int Owner
		{
			get
			{
				int result = 0;
				if (actions.RunAsRoot("busybox ls -ldn \"" + fileName + "\" | busybox awk {'print $3'}", out var answer, false) && !answer.Contains("No such file or directory"))
				{
					string pattern = "(\\d{1,5})";
					Match match = Regex.Match(answer, pattern);
					if (match.Success)
					{
						int.TryParse(match.Groups[1].Value, out result);
					}
				}
				return result;
			}
		}

		public int Group
		{
			get
			{
				int result = 0;
				if (actions.RunAsRoot("busybox ls -ldn \"" + fileName + "\" | busybox awk {'print $4'}", out var answer, false) && !answer.Contains("No such file or directory"))
				{
					string pattern = "(\\d{1,5})";
					Match match = Regex.Match(answer, pattern);
					if (match.Success)
					{
						int.TryParse(match.Groups[1].Value, out result);
					}
				}
				return result;
			}
		}

		public long Length
		{
			get
			{
				long result = 0L;
				if (actions.RunAsRoot("busybox ls -ldn \"" + fileName + "\" | busybox awk {'print $5'}", out var answer, false) && !answer.Contains("No such file or directory"))
				{
					string pattern = "(\\d*)";
					Match match = Regex.Match(answer, pattern);
					if (match.Success)
					{
						long.TryParse(match.Groups[1].Value, out result);
					}
				}
				return result;
			}
		}

		public Actions Actions => actions;

		public FileInfoExA(string fileName, Actions actions)
		{
			this.actions = actions;
			this.fileName = fileName;
		}

		public void Open()
		{
			FileExA.Open(fileName, actions);
		}

		public void Create()
		{
			FileExA.Create(fileName, actions);
		}

		public void Delete()
		{
			FileExA.Delete(fileName, actions);
		}

		public void DeleteToRecycle()
		{
			FileExA.Delete(fileName, actions);
		}

		public void MoveTo(string destFileName)
		{
			FileExA.Move(fileName, destFileName, actions);
		}

		public void CopyTo(string destFileName)
		{
			FileExA.Copy(fileName, destFileName, actions);
		}

		public void CopyTo(string destFileName, CancellationToken token)
		{
			token.Register(() =>
			{
				actions.RunAsRoot("kill -KILL $(pgrep '^dd$')", out var _);
			});
			FileExA.Copy(fileName, destFileName, actions, out var _);
		}

		public bool CreateHardLink(string destFileName)
		{
			return FileExA.CreateHardLink(fileName, destFileName, actions);
		}

		public bool CreateSymbolicLink(string destFileName)
		{
			return FileExA.CreateSymbolicLink(fileName, destFileName, actions);
		}

		public void Chmod(string mode)
		{
			FileExA.Chmod(fileName, mode, actions);
		}

		public void Chown(string owner, string group)
		{
			FileExA.Chown(fileName, owner, group, actions);
		}

		public void Chown(int uid, int guid)
		{
			FileExA.Chown(fileName, uid, guid, actions);
		}

		public void Chcon(string context)
		{
			FileExA.Chcon(fileName, context, actions);
		}
	}
}
