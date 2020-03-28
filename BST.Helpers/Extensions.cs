using System.Diagnostics;

namespace Helpers
{
	public static class Extensions
	{
		public static void SetDefault(this ProcessStartInfo psi)
		{
			psi.UseShellExecute = false;
			psi.RedirectStandardOutput = true;
			psi.RedirectStandardError = true;
			psi.CreateNoWindow = true;
			psi.RedirectStandardInput = false;
			psi.WindowStyle = ProcessWindowStyle.Hidden;
		}
	}
}
