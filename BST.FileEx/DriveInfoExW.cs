using System.IO;
using System.Linq;

namespace FileEx
{
	public class DriveInfoExW : IDriveInfoEx
	{
		private string path;

		public string Name => new DriveInfo(path).Name;

		public long AvailableFreeSpace => new DriveInfo(path).AvailableFreeSpace;

		public long TotalSize => new DriveInfo(path).TotalSize;

		public long UsedSpace => TotalSize - AvailableFreeSpace;

		public bool IsReady => new DriveInfo(path).IsReady;

		public DriveInfoExW(string path)
		{
			this.path = path;
		}

		public static DriveInfoExW[] GetDrives()
		{
			return DriveInfo.GetDrives().Select((DriveInfo d) => new DriveInfoExW(d.Name)).ToArray();
		}
	}
}
