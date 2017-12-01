using System.Collections.Generic;

namespace bs
{
	public class Sql
	{
		public static class Scripts
		{
			public static string GetInfo = "get_info.php";

			public static string InsertInfo = "insert_info.php";

			public static string SyncInfo = "sync_info.php";

			public static string DeleteInfo = "delete_info.php";

			public static string CheckGuid = "check_guid.php";
		}

		public enum Functions
		{
			InsertBlackIp,
			DeleteBlackIp,
			CheckIpIsNotInBlacklist,
			InsertUsedIp,
			DeleteUsedIp,
			CheckIpIsNotInUsedlist
		}

		public enum ParName
		{
			login,
			password,
			Guid,
			SiteAddress,
			LinkToBlacklist,
			IpAddress,
			CheckByOctet
		}

		private class Parameters
		{
			public string Name { get; set; }

			public string Value { get; set; }
		}

		public class Proxy
		{
			public bool AddToBlacklist(string linkToBlacklist, string ipAddress)
			{
				string text = new Sql(Scripts.InsertInfo, Functions.InsertBlackIp, new List<Parameters>
				{
					new Parameters
					{
						Name = ParName.LinkToBlacklist.ToString(),
						Value = linkToBlacklist
					},
					new Parameters
					{
						Name = ParName.IpAddress.ToString(),
						Value = ipAddress
					}
				}).GetString();
				Logs.L_3(S.ActionEnum.AddToBlackList, text, text == CORRECT_ANSWER);
				return text == CORRECT_ANSWER;
			}

			public bool AddToUsedlist(string linkToBlacklist, string ipAddress)
			{
				string text = new Sql(Scripts.InsertInfo, Functions.InsertUsedIp, new List<Parameters>
				{
					new Parameters
					{
						Name = ParName.LinkToBlacklist.ToString(),
						Value = linkToBlacklist
					},
					new Parameters
					{
						Name = ParName.IpAddress.ToString(),
						Value = ipAddress
					}
				}).GetString();
				Logs.L_3(S.ActionEnum.AddToUsedList, text, text == CORRECT_ANSWER);
				return text == CORRECT_ANSWER;
			}

			public bool DeleteFromBlacklist(string linkToBlacklist, string ipAddress)
			{
				string text = new Sql(Scripts.SyncInfo, Functions.DeleteBlackIp, new List<Parameters>
				{
					new Parameters
					{
						Name = ParName.LinkToBlacklist.ToString(),
						Value = linkToBlacklist
					},
					new Parameters
					{
						Name = ParName.IpAddress.ToString(),
						Value = ipAddress
					}
				}).GetString();
				Logs.L_3(S.ActionEnum.DeleteBlackIp, text, text == CORRECT_ANSWER);
				return text == CORRECT_ANSWER;
			}

			public bool DeleteFromUsedlist(string linkToBlacklist, string ipAddress)
			{
				string text = new Sql(Scripts.SyncInfo, Functions.DeleteUsedIp, new List<Parameters>
				{
					new Parameters
					{
						Name = ParName.LinkToBlacklist.ToString(),
						Value = linkToBlacklist
					},
					new Parameters
					{
						Name = ParName.IpAddress.ToString(),
						Value = ipAddress
					}
				}).GetString();
				Logs.L_3(S.ActionEnum.DeleteUsedIp, text, text == CORRECT_ANSWER);
				return text == CORRECT_ANSWER;
			}

			public bool CheckIpIsNotInBlacklist(string linkToBlacklist, string ipAddress)
			{
				string text = new Sql(Scripts.GetInfo, Functions.CheckIpIsNotInBlacklist, new List<Parameters>
				{
					new Parameters
					{
						Name = ParName.LinkToBlacklist.ToString(),
						Value = linkToBlacklist
					},
					new Parameters
					{
						Name = ParName.IpAddress.ToString(),
						Value = ipAddress
					}
				}).GetString();
				Logs.L_3(S.ActionEnum.CheckIpIsNotInBlacklist, text, text == "0");
				return text == "0";
			}

			public bool CheckIpIsNotInUsedlist(string linkToBlacklist, string ipAddress, bool CheckByOctet = false)
			{
				string text = new Sql(Scripts.GetInfo, Functions.CheckIpIsNotInUsedlist, new List<Parameters>
				{
					new Parameters
					{
						Name = ParName.LinkToBlacklist.ToString(),
						Value = linkToBlacklist
					},
					new Parameters
					{
						Name = ParName.IpAddress.ToString(),
						Value = ipAddress
					},
					new Parameters
					{
						Name = ParName.CheckByOctet.ToString(),
						Value = CheckByOctet.ToString()
					}
				}).GetString();
				Logs.L_3(S.ActionEnum.CheckIpIsNotInUsedlist, text, text == "0");
				return text == "0";
			}
		}

		private string arguments;

		private static string CORRECT_ANSWER = "1";

		public string Url { get; set; }

		public string Arguments
		{
			get
			{
				return arguments;
			}
			set
			{
				arguments = value;
			}
		}

		private Sql(string Script, object Function, List<Parameters> Parameters)
		{
			Url = Global.SiteAddress + Script + "?";
			Arguments = string.Format("func={1}", Script, Function);
			foreach (Parameters Parameter in Parameters)
			{
				Arguments += string.Format("&{0}={1}", Parameter.Name, Parameter.Value);
			}
		}

		private Sql(string Script, object Function, Parameters Parameter)
		{
			Url = Global.SiteAddress + Script + "?";
			Arguments = string.Format("func={1}", Script, Function);
			Arguments += string.Format("&{0}={1}", Parameter.Name, Parameter.Value);
		}

		private Sql(string Script, object Function)
		{
			Url = Global.SiteAddress + Script + "?";
			Arguments = string.Format("func={1}", Script, Function);
		}

		private Sql(string Script)
		{
			Url = Global.SiteAddress;
			Arguments = string.Format("{0}", Script);
		}

		public static string GetMd5Hash()
		{
			return new Sql(Scripts.CheckGuid, null, new Parameters()).GetString();
		}

		private string GetString()
		{
			return new Http(Url, Arguments).Get(true);
		}
	}
}
