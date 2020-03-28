using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using NLog;
using VirtualMachines;

namespace Engine
{
	[Serializable]
	public class Settings
	{
		private string fileName;

		private int apiPort = 8888;

		private string apiAddress = "127.0.0.1";

		private string apiKey = "key";

		private string theme;

		private string language = "English";

		private int startPosX = 10;

		private int startPosY = 10;

		private string fmLastPathLeft;

		private string fmLastPathRight;

		private int checkUpdateIndex = 1;

		private DateTime lastCheckUpdate;

		private List<string> favouritesFolders;

		private Emulator emulator = Emulator.BlueStacks4;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		private static readonly Logger slog = LogManager.GetCurrentClassLogger();

		private static readonly object _sLock = new object();

		private static Settings _instance;

		private bool adbAutoRestart = true;

		public static Settings Instance
		{
			get
			{
				lock (_sLock)
				{
					if (_instance == null)
					{
						_ = DateTime.UtcNow;
						_instance = new Settings();
						_instance.fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BSTweaker", "settings.json");
						if (File.Exists(_instance.fileName))
						{
							try
							{
								Settings set = JsonConvert.DeserializeObject<Settings>(File.ReadAllText(_instance.fileName));
								_instance.Deserialize(set);
							}
							catch (Exception value)
							{
								slog.Error(value);
							}
						}
					}
				}
				return _instance;
			}
		}

		public Emulator Emulator
		{
			get
			{
				return emulator;
			}
			set
			{
				emulator = value;
			}
		}

		[JsonIgnore]
		public int ApiPort
		{
			get
			{
				return apiPort;
			}
			set
			{
				apiPort = value;
			}
		}

		public string ApiKey
		{
			get
			{
				return apiKey;
			}
			set
			{
				apiKey = value;
			}
		}

		public string ApiAddress
		{
			get
			{
				return apiAddress;
			}
			set
			{
				apiAddress = value;
			}
		}

		public string Theme
		{
			get
			{
				return theme;
			}
			set
			{
				theme = value;
			}
		}

		public string Language
		{
			get
			{
				return language;
			}
			set
			{
				language = value;
			}
		}

		public int StartPosX
		{
			get
			{
				return startPosX;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				startPosX = value;
			}
		}

		public int StartPosY
		{
			get
			{
				return startPosY;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				startPosY = value;
			}
		}

		public string FmLastPathLeft
		{
			get
			{
				return fmLastPathLeft;
			}
			set
			{
				fmLastPathLeft = value;
			}
		}

		public string FmLastPathRight
		{
			get
			{
				return fmLastPathRight;
			}
			set
			{
				fmLastPathRight = value;
			}
		}

		public List<string> FavouritesFolders
		{
			get
			{
				return favouritesFolders ?? (favouritesFolders = new List<string>());
			}
			set
			{
				favouritesFolders = value;
			}
		}

		public bool AdbAutoRestart
		{
			get
			{
				return adbAutoRestart;
			}
			set
			{
				adbAutoRestart = value;
			}
		}

		public DateTime LastCheckUpdate
		{
			get
			{
				return lastCheckUpdate;
			}
			set
			{
				lastCheckUpdate = value;
			}
		}

		public int CheckUpdateIndex
		{
			get
			{
				return checkUpdateIndex;
			}
			set
			{
				checkUpdateIndex = value;
			}
		}

		private Settings()
		{
		}

		private void Deserialize(Settings set)
		{
			if (set == null)
			{
				return;
			}
			try
			{
				Emulator = set.Emulator;
				ApiAddress = set.ApiAddress;
				ApiPort = set.ApiPort;
				ApiKey = set.ApiKey;
				Language = set.Language;
				Theme = set.Theme;
				StartPosX = set.StartPosX;
				StartPosY = set.StartPosY;
				FmLastPathLeft = set.FmLastPathLeft;
				FmLastPathRight = set.FmLastPathRight;
				FavouritesFolders = set.FavouritesFolders;
				AdbAutoRestart = set.AdbAutoRestart;
				CheckUpdateIndex = set.CheckUpdateIndex;
				LastCheckUpdate = set.LastCheckUpdate;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public void Save()
		{
			lock (_sLock)
			{
				try
				{
					using (StreamWriter textWriter = new StreamWriter(new FileStream(fileName, FileMode.Create, FileAccess.Write)))
					{
						JsonSerializer jsonSerializer = new JsonSerializer();
						jsonSerializer.NullValueHandling = NullValueHandling.Ignore;
						jsonSerializer.Formatting = Formatting.Indented;
						jsonSerializer.Serialize(textWriter, this);
					}
				}
				catch (Exception value)
				{
					log.Error(value);
				}
			}
		}
	}
}
