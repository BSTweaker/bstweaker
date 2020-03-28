using System;
using System.IO;
using System.Xml.Serialization;
using NLog;

namespace Helpers
{
	public static class Serialize
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		public static void SaveClass<T>(object obj, string fileName)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(fileName));
				using (FileStream stream = new FileStream(fileName, FileMode.Create))
				{
					xmlSerializer.Serialize(stream, (T)obj);
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public static T LoadClass<T>(string fileName)
		{
			_ = DateTime.UtcNow;
			T result = default(T);
			try
			{
				if (File.Exists(fileName))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
					using (FileStream stream = new FileStream(fileName, FileMode.Open))
					{
						result = (T)xmlSerializer.Deserialize(stream);
						return result;
					}
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}
	}
}
