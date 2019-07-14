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
				Logs.E(S.Action.READ, Name.ToString(), e);
			}
			Logs.L_3(S.Action.READ, Name.ToString(), flag, flag2);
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
					else if (Name == BstConfigEnum.AreWebTabsVisible.ToString())
					{
						flag = true;
						flag2 = true;
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.READ, Name.ToString(), e);
			}
			Logs.L_3(S.Action.READ, Name.ToString(), flag, flag2);
			return flag;
		}

		public static bool CheckOem(string Name)
		{
			bool flag = false;
			try
			{
				if (File.Exists(Oem.PathToOemCfg))
				{
					string text = "";
					using (StreamReader streamReader = new StreamReader(new FileStream(Oem.PathToOemCfg, FileMode.Open, FileAccess.Read)))
					{
						text = streamReader.ReadLine();
					}
					XmlElement xmlElement = null;
					if (text.Contains("xml"))
					{
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.Load(Oem.PathToOemCfg);
						xmlElement = (XmlElement)xmlDocument.GetElementsByTagName(Name.ToString())[0];
						flag = xmlElement != null;
					}
					if (xmlElement == null && Name == OemEnum.IsShowSigninScreen.ToString())
					{
						flag = true;
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.READ, Name.ToString(), e);
			}
			Logs.L_3(S.Action.CHECK, Name.ToString(), flag);
			return flag;
		}

		public static bool CheckBstConfig(string Name)
		{
			bool flag = false;
			try
			{
				if (!File.Exists(BstConfig.PathToBstConfigCfg))
				{
					CreateBstConfig();
				}
				if (File.Exists(BstConfig.PathToBstConfigCfg))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(BstConfig.PathToBstConfigCfg);
					XmlElement xmlElement = (XmlElement)xmlDocument.GetElementsByTagName(Name.ToString())[0];
					flag = xmlElement != null;
					if (Global.Instance.BlueStacks35 && xmlElement == null && Name == BstConfigEnum.AreWebTabsVisible.ToString())
					{
						flag = true;
					}
				}
			}
			catch (Exception e)
			{
				Logs.E(S.Action.READ, Name.ToString(), e);
			}
			Logs.L_3(S.Action.CHECK, Name.ToString(), flag);
			return flag;
		}

		public static bool CreateBstConfig()
		{
			bool flag = false;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlNode newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
				xmlDocument.AppendChild(newChild);
				newChild = xmlDocument.CreateComment("Anatoly Jacobs");
				xmlDocument.AppendChild(newChild);
				XmlNode newChild2 = xmlDocument.CreateElement("FeatureManager");
				xmlDocument.AppendChild(newChild2);
				XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, BstConfigEnum.AreWebTabsVisible.ToString(), null);
				xmlNode.InnerText = true.ToString().ToLower();
				xmlDocument.DocumentElement.AppendChild(xmlNode);
				xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, BstConfigEnum.IsWallpaperChangeAllowed.ToString(), null);
				xmlNode.InnerText = false.ToString().ToLower();
				xmlDocument.DocumentElement.AppendChild(xmlNode);
				xmlDocument.Save(BstConfig.PathToBstConfigCfg);
				flag = true;
			}
			catch (Exception e)
			{
				Logs.E(S.Action.CreateBstConfig, e);
			}
			Logs.L_3(S.Action.CreateBstConfig, flag);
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
				Logs.E(S.Action.WRITE, name.ToString(), e);
			}
			Logs.L_3(S.Action.WRITE, name.ToString(), value, flag);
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
				Logs.E(S.Action.WRITE, name.ToString(), e);
			}
			Logs.L_3(S.Action.WRITE, name.ToString(), value, flag);
		}
	}
}
