using System;
using System.Data;
using System.IO;

namespace bs
{
	public class Profile
	{
		public class GM
		{
			public string InstallDir { get; set; }

			public string AvatarUrl { get; set; }

			public string Nickname { get; set; }

			public string RegisteredEmail { get; set; }

			public string Token { get; set; }

			public int OneTimeSetupDone { get; set; }

			public int IsUserSignedIn { get; set; }

			public int IsFirstTimeLaunch { get; set; }

			public int IsPremium { get; set; }

			public int IsUpgraded { get; set; }
		}

		public enum HeaderEnums
		{
			CurrentProfile,
			Active,
			Name,
			FullPathToProfile,
			DataDir
		}

		public GM Gm = new GM();

		public bool Active { get; set; }

		public string Name { get; set; }

		public string UUID { get; set; }

		public string UserGUID { get; set; }

		public string UserDefinedDir { get; set; }

		public string DataDir { get; set; }

		public string LogDir
		{
			get
			{
				return Path.Combine(DataDir, "Logs");
			}
		}

		public string Initrd
		{
			get
			{
				return Path.Combine(DataDir, BSTweakerReg.BlueStacksAndroid, "initrd.img");
			}
		}

		public string Kernel
		{
			get
			{
				return Path.Combine(DataDir, BSTweakerReg.BlueStacksAndroid, "kernel.elf");
			}
		}

		public string RootVdi
		{
			get
			{
				return Path.Combine(DataDir, BSTweakerReg.BlueStacksAndroid, "Root.vdi");
			}
		}

		public string DataVdi
		{
			get
			{
				return Path.Combine(DataDir, BSTweakerReg.BlueStacksAndroid, "Data.vdi");
			}
		}

		public string SDCardVdi
		{
			get
			{
				return Path.Combine(DataDir, BSTweakerReg.BlueStacksAndroid, "SDCard.vdi");
			}
		}

		public string PrebundledVdi
		{
			get
			{
				return Path.Combine(DataDir, BSTweakerReg.BlueStacksAndroid, "Prebundled.vdi");
			}
		}

		public string SharedFolder0
		{
			get
			{
				return Path.Combine(DataDir, "Userdata", "SharedFolder");
			}
		}

		public string SharedFolder1 { get; set; }

		public string SharedFolder3 { get; set; }

		public string SharedFolder5
		{
			get
			{
				return Path.Combine(DataDir, "Userdata", "InputMapper");
			}
		}

		public string Phone { get; set; }

		public void GetFromRegistry()
		{
			UUID = Info.Guid;
			UserGUID = Info.UserGUID;
			UserDefinedDir = Info.UserDefinedDir;
			DataDir = RegistryManager.Instance.DataDir;
			SharedFolder1 = Info.SharedFolder1;
			SharedFolder3 = Info.SharedFolder3;
			string text = BSTweakerReg.ReadPhone();
			if (!string.IsNullOrEmpty(text))
			{
				Phone = text;
			}
			Gm = new GM
			{
				InstallDir = Info.GM.InstallDir,
				AvatarUrl = Info.GM.AvatarUrl,
				Nickname = Info.GM.Nickname,
				RegisteredEmail = Info.GM.RegisteredEmail,
				Token = Info.GM.Token,
				OneTimeSetupDone = Info.GM.OneTimeSetupDone,
				IsFirstTimeLaunch = Info.GM.IsFirstTimeLaunch,
				IsPremium = Info.GM.IsPremium,
				IsUpgraded = Info.GM.IsUpgraded,
				IsUserSignedIn = Info.GM.IsUserSignedIn
			};
		}

		public bool SetToRegistry()
		{
			try
			{
				Info.Guid = UUID;
				Info.UserGUID = UserGUID;
				Info.UserDefinedDir = UserDefinedDir;
				RegistryManager.Instance.DataDir = DataDir;
				Info.LogDir = LogDir;
				Info.Initrd = Initrd;
				Info.Kernel = Kernel;
				Info.RootVdi = RootVdi;
				Info.DataVdi = DataVdi;
				if (!Global.Instance.BlueStacks3N)
				{
					Info.SDCardVdi = SDCardVdi;
				}
				Info.PrebundledVdi = PrebundledVdi;
				Info.SharedFolder0 = SharedFolder0;
				Info.SharedFolder1 = SharedFolder1;
				Info.SharedFolder3 = SharedFolder3;
				Info.SharedFolder5 = SharedFolder5;
				if (Phone == null)
				{
					Phone = string.Empty;
				}
				BSTweakerReg.WritePhone(Phone);
				Info.GM.InstallDir = Gm.InstallDir;
				Info.GM.AvatarUrl = Gm.AvatarUrl;
				Info.GM.Nickname = Gm.Nickname;
				Info.GM.RegisteredEmail = Gm.RegisteredEmail;
				Info.GM.Token = Gm.Token;
				Info.GM.OneTimeSetupDone = Gm.OneTimeSetupDone;
				Info.GM.IsFirstTimeLaunch = Gm.IsFirstTimeLaunch;
				Info.GM.IsPremium = Gm.IsPremium;
				Info.GM.IsUpgraded = Gm.IsUpgraded;
				Info.GM.IsUserSignedIn = Gm.IsUserSignedIn;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.WRITE_TO_REG, e);
				return false;
			}
			return true;
		}

		public static DataTable GetDataTableProfiles(string Folder)
		{
			new DataTable();
			return Utils.ConvertToDataTable(Utils.GetProfilesInfoList(Folder));
		}
	}
}
