using System.IO;
using System.Security.AccessControl;

namespace Helpers
{
	public class Acl
	{
		public static void AddDirectorySecurity(string FileName, string Account, FileSystemRights Rights, AccessControlType ControlType)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(FileName);
			DirectorySecurity accessControl = directoryInfo.GetAccessControl();
			accessControl.AddAccessRule(new FileSystemAccessRule(Account, Rights, ControlType));
			directoryInfo.SetAccessControl(accessControl);
		}

		public static void RemoveDirectorySecurity(string FileName, string Account, FileSystemRights Rights, AccessControlType ControlType)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(FileName);
			DirectorySecurity accessControl = directoryInfo.GetAccessControl();
			accessControl.RemoveAccessRule(new FileSystemAccessRule(Account, Rights, ControlType));
			directoryInfo.SetAccessControl(accessControl);
		}
	}
}
