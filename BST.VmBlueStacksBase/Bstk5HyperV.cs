using System;
using System.IO;
using Newtonsoft.Json;
using NLog;
using VirtualMachines;

namespace VmBlueStacksBase
{
	public class Bstk5HyperV : IBstkHyperV
	{
		private string fileName;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		private static readonly object _sLock = new object();

		public HcsSystem HcsSystem { get; set; }

		public HcnNetwork HcnNetwork { get; set; }

		public HcnEndpoint HcnEndpoint { get; set; }

		public Bstk5HyperV()
		{
		}

		public Bstk5HyperV(string name)
		{
			fileName = Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, name, "HypervVm.json");
			if (!File.Exists(fileName))
			{
				return;
			}
			lock (_sLock)
			{
				Bstk5HyperV json = JsonConvert.DeserializeObject<Bstk5HyperV>(File.ReadAllText(fileName));
				Deserialize(json);
			}
		}

		private void Deserialize(Bstk5HyperV json)
		{
			if (json == null)
			{
				return;
			}
			try
			{
				HcsSystem = json.HcsSystem;
				HcnNetwork = json.HcnNetwork;
				HcnEndpoint = json.HcnEndpoint;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public void Save(string fileNameManual = null)
		{
			lock (_sLock)
			{
				if (HcsSystem.Owner == null)
				{
					return;
				}
				try
				{
					using (StreamWriter textWriter = new StreamWriter(new FileStream(fileNameManual ?? fileName, FileMode.Create, FileAccess.Write)))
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
