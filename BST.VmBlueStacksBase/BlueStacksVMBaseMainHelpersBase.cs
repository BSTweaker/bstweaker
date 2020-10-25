using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Helpers;
using NLog;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public abstract class BlueStacksVMBaseMainHelpersBase
	{
		public enum PatternStateEnum
		{
			Error,
			PatternNotFound,
			Patched,
			NotPatched
		}

		protected readonly Logger log = LogManager.GetCurrentClassLogger();

		protected string fileName;

		protected BlueStacksVMBaseMainHelpersBase(string fileName)
		{
			this.fileName = fileName;
		}

		public abstract bool Patch();

		public abstract bool UnPatch();

		public abstract PatternStateEnum GetState();

		protected PatternStateEnum GetPatternState(string fileName, string patternPatched, string patternNotPatched, int startPos = 0)
		{
			PatternStateEnum patternStateEnum = PatternStateEnum.Error;
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				patternStateEnum = (new Regex(patternPatched).Match(input2, startPos).Success ? PatternStateEnum.Patched : ((!new Regex(patternNotPatched).Match(input2).Success) ? PatternStateEnum.PatternNotFound : PatternStateEnum.NotPatched));
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Debug("Find pattern:{0}", patternStateEnum);
			return patternStateEnum;
		}

		protected void ApplyPattern(string fileName, string pattern, string replacement)
		{
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex(pattern);
				Match match = regex.Match(input2);
				if (match.Success)
				{
					input2 = regex.Replace(input2, replacement, 1, match.Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(RegistryManager.Instance.PartnerExePath, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
						return;
					}
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		protected void ApplyGetSetPattern(string fileName, string pattern, string boolILCode, int startPos = 0)
		{
			try
			{
				byte[] input;
				using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
				{
					input = new byte[fileStream.Length];
					fileStream.Read(input, 0, (int)fileStream.Length);
				}
				string input2 = Utils.ConvertByteToStringByte(ref input);
				Regex regex = new Regex(pattern);
				Match match = regex.Match(input2, startPos);
				List<Match> list = new List<Match>();
				while (match.Success)
				{
					list.Add(match);
					match = match.NextMatch();
				}
				if (list.Count > 0)
				{
					int index = list.Count - 1;
					string replacement = list[index].Groups[1].Value + boolILCode + list[index].Groups[3].Value + boolILCode + list[index].Groups[5].Value;
					input2 = regex.Replace(input2, replacement, 1, list[index].Index);
					byte[] array = Utils.StringToByteArray(input2);
					using (FileStream fileStream2 = new FileStream(fileName, FileMode.Create, FileAccess.Write))
					{
						fileStream2.Write(array, 0, array.Length);
						return;
					}
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
