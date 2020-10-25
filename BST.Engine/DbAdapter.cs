using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using NLog;

namespace Engine
{
	internal class DbAdapter
	{
		private readonly string path;

		public DbAdapter()
		{
			path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "phones.sqlite");
		}

		public DataTable GetObjectList(string query)
		{
			DataSet dataSet = new DataSet();
			try
			{
				using (SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + path + ";Version=3;"))
				{
					sQLiteConnection.Open();
					new SQLiteDataAdapter(query, sQLiteConnection).Fill(dataSet);
					sQLiteConnection.Close();
				}
			}
			catch (Exception value)
			{
				LogManager.GetCurrentClassLogger().Error(value);
			}
			if (dataSet.Tables.Count <= 0)
			{
				return new DataTable();
			}
			return dataSet.Tables[0];
		}
	}
}
