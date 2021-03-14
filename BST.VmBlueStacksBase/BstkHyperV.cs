using System;
using System.IO;
using Newtonsoft.Json;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase
{
	public class BstkHyperV
	{
		private string fileName;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		private static readonly object _sLock = new object();

		public string Owner { get; set; }

		public SchemaVersion SchemaVersion { get; set; }

		public VirtualMachine VirtualMachine { get; set; }

		public bool ShouldTerminateOnLastHandleClosed { get; set; }

		public BstkHyperV()
		{
		}

		public BstkHyperV(string name)
		{
			fileName = Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, name, BlueStacksVMBaseMain.DefaultName + ".json");
			if (!File.Exists(fileName))
			{
				return;
			}
			lock (_sLock)
			{
				BstkHyperV json = JsonConvert.DeserializeObject<BstkHyperV>(File.ReadAllText(fileName));
				Deserialize(json);
			}
		}

		private void Deserialize(BstkHyperV json)
		{
			if (json == null)
			{
				return;
			}
			try
			{
				Owner = json.Owner;
				SchemaVersion = json.SchemaVersion;
				VirtualMachine = json.VirtualMachine;
				ShouldTerminateOnLastHandleClosed = json.ShouldTerminateOnLastHandleClosed;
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
				if (Owner == null)
				{
					return;
				}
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
