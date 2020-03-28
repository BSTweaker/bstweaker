using System.Diagnostics;
using System.Linq;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseMainInfo : IAnyVMMainInfo
	{
		protected abstract string PathToDnPlayerExe { get; }

		protected abstract string[] SupportedVersion { get; }

		public string Version
		{
			get
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(PathToDnPlayerExe);
				string text = versionInfo.ProductVersion;
				if (string.IsNullOrEmpty(text))
				{
					text = string.Format("{0}.{1}.{2}", versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart);
				}
				return text;
			}
		}

		public bool IsVersionSupport
		{
			get
			{
				string ver = Version;
				return SupportedVersion.Any((string v) => ver.StartsWith(v));
			}
		}

		public LDPlayerVMBaseMainInfo()
		{
		}
	}
}
