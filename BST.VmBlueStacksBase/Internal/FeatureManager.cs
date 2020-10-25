using System;
using System.IO;
using System.Xml.Linq;
using NLog;

namespace VmBlueStacksBase.Internal
{
	internal class FeatureManager
	{
		private XDocument xDocument;

		private XElement rootXElement;

		private string fileName;

		private Logger log = LogManager.GetCurrentClassLogger();

		private readonly object _syncObject = new object();

		private static Lazy<FeatureManager> _lazy = new Lazy<FeatureManager>(() => new FeatureManager());

		public static FeatureManager Instance = _lazy.Value;

		private XElement RootXElement
		{
			get
			{
				lock (_syncObject)
				{
					if (rootXElement == null)
					{
						try
						{
							if (File.Exists(fileName))
							{
								xDocument = XDocument.Load(fileName);
							}
							else
							{
								xDocument = new XDocument();
								xDocument.Add(new XElement("FeatureManager"));
							}
							rootXElement = xDocument.Root;
						}
						catch (Exception value)
						{
							log.Error(value);
						}
					}
				}
				return rootXElement;
			}
		}

		private FeatureManager()
		{
			fileName = Path.Combine(RegistryManager.Instance.ClientInstallDir, "bst_config");
		}

		public string GetElementValue(string name)
		{
			string result = "";
			try
			{
				XElement xElement = RootXElement.Element(name);
				if (xElement != null)
				{
					result = xElement.Value;
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}

		public bool SetElementValue(string name, string value)
		{
			bool result = false;
			try
			{
				XElement xElement = RootXElement.Element(name);
				if (xElement == null)
				{
					RootXElement.Add(new XElement(name, value));
				}
				else
				{
					xElement.Value = value;
				}
				xDocument.Save(fileName);
				result = true;
			}
			catch (Exception value2)
			{
				log.Error(value2);
			}
			return result;
		}
	}
}
