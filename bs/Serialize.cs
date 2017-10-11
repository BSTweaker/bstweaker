using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace bs
{
	public static class Serialize
	{
		public static void SaveClass<T>(object obj, string fileName)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			try
			{
				using (FileStream stream = new FileStream(fileName, FileMode.Create))
				{
					xmlSerializer.Serialize(stream, (T)obj);
				}
				new Log(S.ACTION.SAVE_CLASS, typeof(T), fileName, true, LogLevel.L_0).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.WRITE, e).Write();
			}
		}

		public static T LoadClass<T>(string fileName)
		{
			T result = default(T);
			try
			{
				if (File.Exists(fileName))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
					using (FileStream stream = new FileStream(fileName, FileMode.Open))
					{
						result = (T)xmlSerializer.Deserialize(stream);
					}
					new Log(S.ACTION.LOAD_CLASS, typeof(T), fileName, true, LogLevel.L_00).Write();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.READ, e).Write();
			}
			return result;
		}

		public static void SaveUniversal<T>(BindingSource bindingSource, string fileName)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<T>));
			try
			{
				List<T> list = new List<T>();
				foreach (T item in bindingSource)
				{
					list.Add(item);
				}
				using (FileStream stream = new FileStream(fileName, FileMode.Create))
				{
					xmlSerializer.Serialize(stream, list);
				}
				new Log(S.ACTION.SAVE_SERIALIZE_CLASS, typeof(T), true, LogLevel.L_0).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.WRITE, e).Write();
			}
		}

		public static void LoadUniversal<T>(BindingSource bindingSource, string fileName)
		{
			try
			{
				if (!File.Exists(fileName))
				{
					return;
				}
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<T>));
				using (FileStream stream = new FileStream(fileName, FileMode.Open))
				{
					List<T> obj = (List<T>)xmlSerializer.Deserialize(stream);
					bindingSource.Clear();
					foreach (T item in obj)
					{
						bindingSource.Add(item);
					}
				}
				new Log(S.ACTION.LOAD_SERIALIZE_CLASS, typeof(T), true, LogLevel.L_0).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.READ, e).Write();
			}
		}

		public static void SaveUniversal<T>(List<T> listSource, string fileName)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<T>));
			try
			{
				using (FileStream stream = new FileStream(fileName, FileMode.Create))
				{
					xmlSerializer.Serialize(stream, listSource);
				}
				new Log(S.ACTION.SAVE_SERIALIZE_CLASS, typeof(T), true, LogLevel.L_0).Write();
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.WRITE, e).Write();
			}
		}

		public static List<T> LoadUniversal<T>(string fileName)
		{
			List<T> result = new List<T>();
			try
			{
				if (File.Exists(fileName))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<T>));
					using (FileStream stream = new FileStream(fileName, FileMode.Open))
					{
						result = (List<T>)xmlSerializer.Deserialize(stream);
					}
					new Log(S.ACTION.LOAD_SERIALIZE_CLASS, typeof(T), true, LogLevel.L_0).Write();
				}
			}
			catch (Exception e)
			{
				new LogCatch(S.ACTION.READ, e).Write();
			}
			return result;
		}

		public static void SaveListBackups(BindingSource listBackup)
		{
			SaveUniversal<BackupInfo>(listBackup, Path.Combine(P.DIR.ACCHANGER.Orders, P.FILE.XML.BackupList));
		}

		public static List<BackupInfo> LoadListBackups()
		{
			return LoadUniversal<BackupInfo>(Path.Combine(P.DIR.ACCHANGER.Orders, P.FILE.XML.BackupList));
		}

		public static void SaveListDevices(BindingSource listDevice, Order order)
		{
			SaveUniversal<DeviceInfo>(listDevice, Path.Combine(order.FolderDevice, P.FILE.XML.DeviceList));
		}

		public static List<DeviceInfo> LoadListDevices(Order order)
		{
			return LoadUniversal<DeviceInfo>(Path.Combine(order.FolderDevice, P.FILE.XML.DeviceList));
		}

		public static void SaveListOrders(BindingSource listOrder)
		{
			SaveUniversal<Order>(listOrder, Path.Combine(P.DIR.ACCHANGER.Utils, P.FILE.XML.OrderList));
		}

		public static List<Order> LoadListOrders()
		{
			return LoadUniversal<Order>(Path.Combine(P.DIR.ACCHANGER.Utils, P.FILE.XML.OrderList));
		}
	}
}
