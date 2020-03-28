using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Helpers.HttpEx;
using NLog;

namespace Engine
{
	public class CheckUpdate
	{
		public const string BSTWEAKER = "https://bstweaker.tk";

		private const string URL = "http://ca82986.tmweb.ru/chkupd.php";

		private const string ARG = "version=bst6";

		private readonly HttpExPost httpPost;

		private bool _syncCheck;

		private Logger log = LogManager.GetCurrentClassLogger();

		public CheckUpdate()
		{
			httpPost = new HttpExPost("http://ca82986.tmweb.ru/chkupd.php", "version=bst6");
		}

		public bool GetVersion(out string version)
		{
			version = "";
			if (_syncCheck)
			{
				return false;
			}
			_syncCheck = true;
			Match match = Regex.Match(httpPost.Send(), "Latest version:(\\d+\\.\\d+\\.\\d+\\.\\d+)");
			if (match.Success)
			{
				version = match.Groups[1].Value;
			}
			_syncCheck = false;
			return match.Success;
		}

		public void OpenSite()
		{
			Task.Factory.StartNew(() => Process.Start("https://bstweaker.tk"));
		}
	}
}
