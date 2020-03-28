using System.Text.RegularExpressions;
using VirtualMachines;

namespace FileEx
{
	public class DriveInfoExA : IDriveInfoEx
	{
		private readonly Actions actions;

		private readonly string path;

		public string Name => path;

		public long AvailableFreeSpace
		{
			get
			{
				string cmd = "df \"" + path + "\" | tail -1 | busybox awk {'print $4'}";
				return GetSize(cmd);
			}
		}

		public long UsedSpace
		{
			get
			{
				string cmd = "df \"" + path + "\" | tail -1 | busybox awk {'print $3'}";
				return GetSize(cmd);
			}
		}

		public long TotalSize
		{
			get
			{
				string cmd = "df \"" + path + "\" | tail -1 | busybox awk {'print $2'}";
				return GetSize(cmd);
			}
		}

		public DriveInfoExA(string path, Actions actions)
		{
			this.actions = actions;
			this.path = path;
		}

		private long GetSize(string cmd)
		{
			long result = 0L;
			if (actions.RunAsRoot(cmd, out var answer, false) && !answer.Contains("No such file or directory"))
			{
				string pattern = "(\\d*)";
				Match match = Regex.Match(answer, pattern);
				if (match.Success)
				{
					long.TryParse(match.Groups[1].Value, out result);
					result *= 1024;
				}
			}
			return result;
		}

		public static DriveInfoExA[] GetDrives(Actions actions)
		{
			return new DriveInfoExA[4]
			{
				new DriveInfoExA("/", actions),
				new DriveInfoExA("/system", actions),
				new DriveInfoExA("/data", actions),
				new DriveInfoExA("/sdcard", actions)
			};
		}
	}
}
