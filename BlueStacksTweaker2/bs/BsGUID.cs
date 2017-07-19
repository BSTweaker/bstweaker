using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace bs
{
	public class BsGUID
	{
		public enum HdUUIDState
		{
			Error,
			PatternNotFound,
			Patched,
			NotPatched
		}

		private string parameter;

		private string calculatedValue;

		public string Parameter
		{
			get
			{
				return parameter;
			}
			set
			{
				parameter = value;
			}
		}

		public string CalculatedValue
		{
			get
			{
				return calculatedValue;
			}
			set
			{
				calculatedValue = value;
			}
		}

		public static HdUUIDState HdPlusDevicesStateChecker
		{
			get
			{
				new Stopwatch().Start();
				HdUUIDState hdUUIDState = HdUUIDState.Error;
				if (File.Exists(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES)))
				{
					try
					{
						byte[] array;
						using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES), FileMode.Open, FileAccess.Read))
						{
							array = new byte[fileStream.Length];
							fileStream.Read(array, 0, (int)fileStream.Length);
						}
						string input = BitConverter.ToString(array).Replace("-", "");
						hdUUIDState = (new Regex("776D6963.{6,14}20637370.{6,14}726F6475.{6,14}63742067.{6,14}65742055.{6,14}554944").Match(input).Success ? HdUUIDState.NotPatched : ((!new Regex("74797065.{6,14}20637370.{6,14}726F6475.{6,14}63745F67.{6,14}65745F55.{6,14}554944").Match(input).Success) ? HdUUIDState.PatternNotFound : HdUUIDState.Patched));
					}
					catch (Exception e)
					{
						new LogCatch(S.ACTION.FIND_PATTERN, e).Write();
					}
				}
				new Log(S.ACTION.FIND_PATTERN, hdUUIDState, hdUUIDState == HdUUIDState.Patched || hdUUIDState == HdUUIDState.NotPatched, LogLevel.L_00).Write();
				return hdUUIDState;
			}
		}

		public static HdUUIDState HdCommonStateChecker
		{
			get
			{
				new Stopwatch().Start();
				HdUUIDState hdUUIDState = HdUUIDState.Error;
				if (File.Exists(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_COMMON)))
				{
					try
					{
						byte[] array;
						using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_COMMON), FileMode.Open, FileAccess.Read))
						{
							array = new byte[fileStream.Length];
							fileStream.Read(array, 0, (int)fileStream.Length);
						}
						string input = BitConverter.ToString(array).Replace("-", "");
						hdUUIDState = (new Regex("530059005300540045004D005F0047005500490044").Match(input).Success ? HdUUIDState.NotPatched : ((!new Regex("530059005300540045004D005F0055005500490044").Match(input).Success) ? HdUUIDState.PatternNotFound : HdUUIDState.Patched));
					}
					catch (Exception e)
					{
						new LogCatch(S.ACTION.FIND_PATTERN, e).Write();
					}
				}
				new Log(S.ACTION.FIND_PATTERN, hdUUIDState, hdUUIDState == HdUUIDState.Patched || hdUUIDState == HdUUIDState.NotPatched, LogLevel.L_00).Write();
				return hdUUIDState;
			}
		}

		public BsGUID(string Parameter, string CalculatedValue)
		{
			parameter = Parameter;
			calculatedValue = CalculatedValue;
		}

		public static bool HdPlusDevicesPatch()
		{
			bool flag = false;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES), FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("776D6963(.{6,14})20637370(.{6,14})726F6475(.{6,14})63742067(.{6,14})65742055(.{6,14})554944");
				Match match = regex.Match(input);
				if (match.Success)
				{
					string replacement = "74797065" + match.Groups[1].Value + "20637370" + match.Groups[2].Value + "726F6475" + match.Groups[3].Value + "63745F67" + match.Groups[4].Value + "65745F55" + match.Groups[5].Value + "554944";
					byte[] array2 = Utils.StringToByteArray(regex.Replace(input, replacement));
					using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.REPLACE_PATTERN, e).Write();
			}
			new Log(S.ACTION.REPLACE_PATTERN, flag, LogLevel.L_4).Write();
			return flag;
		}

		public static bool HdCommonPatch()
		{
			bool flag = false;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_COMMON), FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("530059005300540045004D005F0047005500490044");
				if (regex.Match(input).Success)
				{
					string replacement = "530059005300540045004D005F0055005500490044";
					byte[] array2 = Utils.StringToByteArray(regex.Replace(input, replacement));
					using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_COMMON), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.REPLACE_PATTERN, e).Write();
			}
			new Log(S.ACTION.REPLACE_PATTERN, flag, LogLevel.L_4).Write();
			return flag;
		}

		public static bool HdCommonUnPatch()
		{
			bool flag = false;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_COMMON), FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("530059005300540045004D005F0055005500490044");
				if (regex.Match(input).Success)
				{
					string replacement = "530059005300540045004D005F0047005500490044";
					byte[] array2 = Utils.StringToByteArray(regex.Replace(input, replacement));
					using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_COMMON), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.REPLACE_PATTERN, e).Write();
			}
			new Log(S.ACTION.REPLACE_PATTERN, flag, LogLevel.L_4).Write();
			return flag;
		}

		public static bool HdPlusDevicesUnPatch()
		{
			bool flag = false;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES), FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("74797065(.{6,14})20637370(.{6,14})726F6475(.{6,14})63745F67(.{6,14})65745F55(.{6,14})554944");
				Match match = regex.Match(input);
				if (match.Success)
				{
					string replacement = "776D6963" + match.Groups[1].Value + "20637370" + match.Groups[2].Value + "726F6475" + match.Groups[3].Value + "63742067" + match.Groups[4].Value + "65742055" + match.Groups[5].Value + "554944";
					byte[] array2 = Utils.StringToByteArray(regex.Replace(input, replacement));
					using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_PLUS_DEVICES), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.REPLACE_PATTERN, e).Write();
			}
			new Log(S.ACTION.REPLACE_PATTERN, flag, LogLevel.L_4).Write();
			return flag;
		}

		public static bool HdFrontendUserControlPatch()
		{
			bool flag = false;
			try
			{
				byte[] array;
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_FRONTEND_USER_CONTROL), FileMode.Open, FileAccess.Read))
				{
					array = new byte[fileStream.Length];
					fileStream.Read(array, 0, (int)fileStream.Length);
				}
				string input = BitConverter.ToString(array).Replace("-", "");
				Regex regex = new Regex("77284704000A9C110A(.{2,30})6D284704000A9C110A(.{2,30})69284704000A9C110A(.{2,30})63284704000A9C110A(.{2,500})20284704000A9C110A(.{2,500})20284704000A9C110A");
				Match match = regex.Match(input);
				if (match.Success)
				{
					string replacement = "74284704000A9C110A" + match.Groups[1].Value + "79284704000A9C110A" + match.Groups[2].Value + "70284704000A9C110A" + match.Groups[3].Value + "65284704000A9C110A" + match.Groups[4].Value + "5F284704000A9C110A" + match.Groups[5].Value + "5F284704000A9C110A";
					byte[] array2 = Utils.StringToByteArray(regex.Replace(input, replacement, 1));
					using (FileStream fileStream2 = new FileStream(Path.Combine(P.DIR.INSTALL_DIR, P.FILE.DLL.HD_FRONTEND_USER_CONTROL), FileMode.Create, FileAccess.ReadWrite))
					{
						fileStream2.Write(array2, 0, array2.Length);
					}
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.REPLACE_PATTERN, e).Write();
			}
			new Log(S.ACTION.REPLACE_PATTERN, flag, LogLevel.L_4).Write();
			return flag;
		}

		public static bool DataVdiPatchBuildProp(string FullPathToNewBuildProp, long Offset, int Buffer = 100000)
		{
			if (!File.Exists(Path.Combine(P.DIR.CURRENT, P.FILE.BSPROP)))
			{
				new Log(S.ACTION.READ, "File not found " + Path.Combine(P.DIR.CURRENT, P.FILE.BSPROP), LogLevel.L_5).Write();
				return false;
			}
			string text = "235354415254424C5545535441434B5350524F500A";
			string text2 = "0A23454E44424C5545535441434B5350524F50";
			new Stopwatch().Start();
			bool flag = false;
			try
			{
				using (FileStream fileStream = new FileStream(Path.Combine(P.DIR.ANDROID, P.FILE.DATA_VDI), FileMode.Open, FileAccess.ReadWrite))
				{
					fileStream.Position = Offset;
					byte[] array = new byte[Buffer];
					fileStream.Read(array, 0, Buffer);
					string input = BitConverter.ToString(array).Replace("-", "");
					Regex regex = new Regex(text + "(.*)" + text2);
					Match match = regex.Match(input);
					if (match.Success)
					{
						FileStream fileStream2 = new FileStream(FullPathToNewBuildProp, FileMode.Open, FileAccess.Read);
						byte[] array2 = new byte[fileStream2.Length];
						fileStream2.Read(array2, 0, (int)fileStream2.Length);
						string text3 = BitConverter.ToString(array2).Replace("-", "");
						int num = (match.Groups[1].Length - text3.Length) / 2;
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(text);
						stringBuilder.Append(text3);
						if (num >= 1)
						{
							stringBuilder.Append("0A");
						}
						if (num > 1)
						{
							stringBuilder.Append(BitConverter.ToString(Encoding.ASCII.GetBytes(new string('#', num - 1))).Replace("-", ""));
						}
						stringBuilder.Append(text2);
						array = Utils.StringToByteArray(regex.Replace(input, stringBuilder.ToString(), 1));
						fileStream.Position -= Buffer;
						fileStream.Write(array, 0, array.Length);
						flag = true;
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.REPLACE_PATTERN, e).Write();
			}
			new Log(S.ACTION.REPLACE_PATTERN, flag, LogLevel.L_4).Write();
			return flag;
		}

		public static string RandomGUID()
		{
			return string.Format("{0}-{1}-{2}-{3}-{4}", Utils.RandomHEX(8), Utils.RandomHEX(4), Utils.RandomHEX(4), Utils.RandomHEX(4), Utils.RandomHEX(12));
		}
	}
}
