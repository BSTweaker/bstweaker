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
				Logs.L_00(S.ACTION.SAVE_CLASS, typeof(T), fileName, true);
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.WRITE, typeof(T), e);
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
					Logs.L_00(S.ACTION.LOAD_CLASS, typeof(T), fileName, true);
				}
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.READ, typeof(T), e);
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
				Logs.L_1(S.ActionEnum.SaveSerializeClass, typeof(T), true);
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.WRITE, typeof(T), e);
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
				Logs.L_1(S.ActionEnum.LoadSerializeClass, typeof(T), true);
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.READ, typeof(T), e);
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
				Logs.L_1(S.ActionEnum.SaveSerializeClass, typeof(T), true);
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.WRITE, typeof(T), e);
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
					Logs.L_1(S.ActionEnum.LoadSerializeClass, typeof(T), true);
				}
			}
			catch (Exception e)
			{
				Logs.E(S.ACTION.READ, typeof(T), e);
			}
			return result;
		}

		public static void SaveListBackups(BindingSource listBackup)
		{
			SaveUniversal<BackupInfo>(listBackup, Path.Combine(P.DIR.Orders, P.FILE.XML.BackupList));
		}

		public static List<BackupInfo> LoadListBackups()
		{
			return LoadUniversal<BackupInfo>(Path.Combine(P.DIR.Orders, P.FILE.XML.BackupList));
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
			SaveUniversal<Order>(listOrder, Path.Combine(P.DIR.Orders, P.FILE.XML.OrderList));
		}

		public static List<Order> LoadListOrders()
		{
			return LoadUniversal<Order>(Path.Combine(P.DIR.Orders, P.FILE.XML.OrderList));
		}
	}
}
