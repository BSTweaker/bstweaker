using System;
using System.IO;
using System.Xml;

namespace bs
{
	public class BsXml
	{
		public static bool ReadOem(string Name)
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				if (File.Exists(Oem.PathToOemCfg))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(Oem.PathToOemCfg);
					XmlElement xmlElement = (XmlElement)xmlDocument.GetElementsByTagName(Name.ToString())[0];
					if (xmlElement != null)
					{
						flag = Convert.ToBoolean(xmlElement.InnerText);
						flag2 = true;
					}
					else if (Name == OemEnum.IsShowSigninScreen.ToString())
					{
						flag = true;
						flag2 = true;
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.READ, Name.ToString(), e).Write();
			}
			new Log(S.ACTION.READ, Name.ToString(), flag, flag2, LogLevel.L_1).Write();
			return flag;
		}

		public static bool ReadBstConfig(string Name)
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				if (File.Exists(BstConfig.PathToBstConfigCfg))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(BstConfig.PathToBstConfigCfg);
					XmlElement xmlElement = (XmlElement)xmlDocument.GetElementsByTagName(Name.ToString())[0];
					if (xmlElement != null)
					{
						flag = Convert.ToBoolean(xmlElement.InnerText);
						flag2 = true;
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.READ, Name.ToString(), e).Write();
			}
			new Log(S.ACTION.READ, Name.ToString(), flag, flag2, LogLevel.L_1).Write();
			return flag;
		}

		public static bool CheckOem(string Name)
		{
			bool flag = false;
			try
			{
				if (File.Exists(Oem.PathToOemCfg))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(Oem.PathToOemCfg);
					XmlElement obj = (XmlElement)xmlDocument.GetElementsByTagName(Name.ToString())[0];
					flag = obj != null;
					if (obj == null && Name == OemEnum.IsShowSigninScreen.ToString())
					{
						flag = true;
					}
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.READ, Name.ToString(), e).Write();
			}
			new Log(S.ACTION.CHECK, Name.ToString(), flag, LogLevel.L_1).Write();
			return flag;
		}

		public static bool CheckBstConfig(string Name)
		{
			bool flag = false;
			try
			{
				if (File.Exists(BstConfig.PathToBstConfigCfg))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(BstConfig.PathToBstConfigCfg);
					flag = (XmlElement)xmlDocument.GetElementsByTagName(Name.ToString())[0] != null;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.READ, Name.ToString(), e).Write();
			}
			new Log(S.ACTION.CHECK, Name.ToString(), flag, LogLevel.L_1).Write();
			return flag;
		}

		public static void WriteOem(string name, bool value)
		{
			bool flag = false;
			try
			{
				if (File.Exists(Oem.PathToOemCfg))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(Oem.PathToOemCfg);
					XmlElement xmlElement = (XmlElement)xmlDocument.GetElementsByTagName(name.ToString())[0];
					if (xmlElement != null)
					{
						xmlElement.InnerText = value.ToString().ToLower();
					}
					else
					{
						XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, name, null);
						xmlNode.InnerText = value.ToString().ToLower();
						xmlDocument.DocumentElement.AppendChild(xmlNode);
					}
					xmlDocument.Save(Oem.PathToOemCfg);
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.WRITE, name.ToString(), e).Write();
			}
			new Log(S.ACTION.WRITE, name.ToString(), value, flag, LogLevel.L_1).Write();
		}

		public static void WriteBstConfig(string name, bool value)
		{
			bool flag = false;
			try
			{
				if (File.Exists(BstConfig.PathToBstConfigCfg))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(BstConfig.PathToBstConfigCfg);
					XmlElement xmlElement = (XmlElement)xmlDocument.GetElementsByTagName(name.ToString())[0];
					if (xmlElement != null)
					{
						xmlElement.InnerText = value.ToString().ToLower();
					}
					else
					{
						XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, name, null);
						xmlNode.InnerText = value.ToString().ToLower();
						xmlDocument.DocumentElement.AppendChild(xmlNode);
					}
					xmlDocument.Save(BstConfig.PathToBstConfigCfg);
					flag = true;
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.WRITE, name.ToString(), e).Write();
			}
			new Log(S.ACTION.WRITE, name.ToString(), value, flag, LogLevel.L_1).Write();
		}
	}
}
