using System.Text.RegularExpressions;

namespace FileEx
{
	public static class PathExA
	{
		public static string GetDirectoryName(string fileName)
		{
			Match match = Regex.Match(fileName, "(.+)/.+");
			if (!match.Success)
			{
				return "/";
			}
			return match.Groups[1].Value.Trim();
		}

		public static string GetFileName(string fileName)
		{
			Match match = Regex.Match(fileName, "(.*/|)(?'filename'[^/\r\n]+)");
			if (!match.Success)
			{
				return "";
			}
			return match.Groups["filename"].Value.Trim();
		}

		public static string Combine(params string[] paths)
		{
			return Regex.Replace("/" + string.Join("/", paths), "//", "/").Replace("//", "/");
		}
	}
}
