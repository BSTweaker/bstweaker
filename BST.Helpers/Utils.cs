using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NLog;

namespace Helpers
{
	public static class Utils
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		public static Random Rnd = new Random();

		public static string GetGuidMask
		{
			get
			{
				string text = "a-zA-Z0-9";
				return "[" + text + "]{8}-[" + text + "]{4}-[" + text + "]{4}-[" + text + "]{4}-[" + text + "]{12}";
			}
		}

		public static string RandomHEX(int size)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < size; i++)
			{
				char value = ((Rnd.Next(0, 3) != 0) ? Convert.ToChar(Rnd.Next(0, 10) + 48) : Convert.ToChar(Rnd.Next(0, 6) + 65));
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		public static string RandomLetter(int size)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < size; i++)
			{
				char value = Convert.ToChar(Rnd.Next(0, 26) + 97);
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		public static string Random09(int size)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < size; i++)
			{
				char value = Convert.ToChar(Rnd.Next(0, 10) + 48);
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		public static string ConvertByteToStringByte(ref byte[] input)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < input.Length; i++)
			{
				stringBuilder.Append(input[i].ToString("X2"));
			}
			return stringBuilder.ToString();
		}

		public static byte[] StringToByteArray(string hex)
		{
			return Enumerable.Range(0, hex.Length).Where((int x) => x % 2 == 0).Select((int x) => Convert.ToByte(hex.Substring(x, 2), 16))
				.ToArray();
		}

		public static bool IsMatchGuidMask(string input)
		{
			return Regex.IsMatch(input, GetGuidMask);
		}

		public static string RandomImei()
		{
			List<string> list = new List<string>
			{
				"35", "01", "33", "44", "45", "49", "50", "51", "52", "53",
				"54", "86", "91", "98", "99"
			};
			string text = Random09(15);
			for (int i = 0; i < 1000; i++)
			{
				text = list[new Random().Next(list.Count)] + Random09(13);
				if (checkIMEI(text))
				{
					break;
				}
			}
			return text;
		}

		private static bool checkIMEI(string sourceIMEI)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < sourceIMEI.Length - 1; i++)
			{
				if (i % 2 == 0)
				{
					num += Convert.ToInt32(sourceIMEI.Substring(i, 1));
					continue;
				}
				num2 = Convert.ToInt32(sourceIMEI.Substring(i, 1)) * 2;
				num += ((num2 < 10) ? num2 : (num2 / 10 + num2 % 10));
			}
			return ((num % 10 != 0) ? (10 - num % 10) : 0).ToString() == sourceIMEI.Substring(sourceIMEI.Length - 1, 1);
		}

		public static void Shuffle<T>(this IList<T> list)
		{
			int num = list.Count;
			while (num > 1)
			{
				num--;
				int index = Rnd.Next(num + 1);
				T value = list[index];
				list[index] = list[num];
				list[num] = value;
			}
		}

		public static string CleanFileName(string fileName)
		{
			return Path.GetInvalidFileNameChars().Aggregate(fileName, (string current, char c) => current.Replace(c.ToString(), "_"));
		}
	}
}
