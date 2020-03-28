using System.Diagnostics;
using System.Linq;
using VirtualMachines;

namespace VmNox6
{
	internal class Nox6VMMainInfo : IAnyVMMainInfo
	{
		protected string pathToExe;

		protected string[] support;

		public string Version => FileVersionInfo.GetVersionInfo(pathToExe).ProductVersion.Replace("V.", "");

		public bool IsVersionSupport
		{
			get
			{
				string ver = Version;
				return support.Any((string v) => ver.StartsWith(v));
			}
		}

		public Nox6VMMainInfo()
		{
			pathToExe = ((Nox6VMMainInfoPath)AnyVMMain.Instance.InfoPath).NoxExe;
			support = new string[1] { "6." };
		}
	}
}
