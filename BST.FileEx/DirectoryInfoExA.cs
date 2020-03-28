using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using VirtualMachines;

namespace FileEx
{
	public class DirectoryInfoExA : IFileDirInfoExA, IFileDirInfoEx, IDirectoryInfoEx
	{
		private string path;

		private readonly Actions actions;

		public string Name => PathExA.GetFileName(path);

		public string FullName => path;

		public bool Exists => DirectoryExA.Exists(path, actions);

		public Actions Actions => actions;

		public int Owner
		{
			get
			{
				int result = 0;
				if (actions.RunAsRoot("busybox ls -ldn \"" + path + "\" | busybox awk {'print $3'}", out var answer, false) && !answer.Contains("No such file or directory"))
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
				if (actions.RunAsRoot("busybox ls -ldn \"" + path + "\" | busybox awk {'print $4'}", out var answer, false) && !answer.Contains("No such file or directory"))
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

		public long Length => -1L;

		public DirectoryInfoExA(string path, Actions actions)
		{
			this.path = path;
			this.actions = actions;
		}

		public int GetFilesCount(SearchOption searchOption)
		{
			string text = ((searchOption == SearchOption.TopDirectoryOnly) ? " -maxdepth 1" : "");
			int result = 0;
			if (actions.RunAsRoot("find \"" + path + "\"" + text + " -type f | busybox wc -l", out var answer, false) && !answer.Contains("No such file or directory"))
			{
				string pattern = "(\\d*)";
				Match match = Regex.Match(answer, pattern);
				if (match.Success)
				{
					int.TryParse(match.Groups[1].Value, out result);
				}
			}
			return result;
		}

		public void Delete()
		{
			DirectoryExA.Delete(path, actions);
		}

		public void DeleteToRecycle()
		{
			DirectoryExA.Delete(path, actions);
		}

		public void MoveTo(string destDirName)
		{
			DirectoryExA.Move(path, destDirName, actions);
		}

		public void Create()
		{
			DirectoryExA.CreateDirectory(path, actions);
		}

		public IDirectoryInfoEx[] GetDirectories()
		{
			throw new NotImplementedException();
		}

		public IFileInfoEx[] GetFiles()
		{
			throw new NotImplementedException();
		}

		public IListInfo GetHomeDir()
		{
			return new ListInfoA(PathExA.GetDirectoryName(path), "..", -1L, null, null, null);
		}

		public IListInfo[] GetListInfos()
		{
			List<IListInfo> list = new List<IListInfo>();
			string text = ((path == "/sdcard") ? "L" : "");
			actions.RunAsRoot("busybox ls -lAn" + text + " \"" + path + "\" | busybox awk '{OFS=\"\\|\"; $1=$1}{print}'", out var answer, false);
			string[] array = answer.Split('\r', '\n').ToArray();
			int num = (actions.IsSpecificBusybox ? 7 : 8);
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3 == null || array3.Length < num + 1)
				{
					continue;
				}
				char c = array3[0][0];
				if (c != 'c' && c != 'l')
				{
					string text2 = string.Join(" ", array3, num, array3.Length - num);
					string attribute = array3[0];
					string owner = array3[2];
					string text3 = array3[3];
					long.TryParse(array3[4], out var result);
					switch (c)
					{
					case 'd':
						list.Add(new ListInfoA(PathExA.Combine(path, text2), text2, -1L, owner, text3, attribute));
						break;
					case '-':
						list.Add(new ListInfoA(PathExA.Combine(path, text2), text2, result, owner, text3, attribute));
						break;
					}
				}
			}
			return list.ToArray();
		}

		public void Chmod(string mode)
		{
			Chmod(mode, false);
		}

		public void Chmod(string mode, bool recursively)
		{
			DirectoryExA.Chmod(path, mode, recursively, actions);
		}

		public void Chmod(string modeDir, string modeFile)
		{
			DirectoryExA.Chmod(path, modeDir, modeFile, actions);
		}

		public void Chown(string owner, string group)
		{
			Chown(owner, group, false);
		}

		public void Chown(int uid, int guid)
		{
			Chown(uid.ToString(), guid.ToString(), false);
		}

		public void Chown(int uid, int guid, bool recursively)
		{
			Chown(uid.ToString(), guid.ToString(), recursively);
		}

		public void Chown(string owner, string group, bool recursively)
		{
			DirectoryExA.Chown(path, owner, group, recursively, actions);
		}
	}
}
