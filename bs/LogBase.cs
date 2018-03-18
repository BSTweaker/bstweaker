using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace bs
{
	public class LogBase
	{
		public static bool WRITE_LOGGING = false;

		public static bool QUEUE_LOGGING = true;

		protected object action;

		protected object comment;

		protected object value;

		protected object result;

		protected LogLevel logLevel;

		private static object thisLockQueue = new object();

		private static object thisLockQueueMessage = new object();

		private static object thisLockFile = new object();

		protected LogBase()
		{
		}

		protected void Write()
		{
		}

		protected void WriteStat()
		{
		}

		protected void WriteRet()
		{
		}

		protected void WriteToQueue()
		{
			if (QUEUE_LOGGING)
			{
				lock (thisLockQueue)
				{
					Global.QueueLog.Enqueue(ToString());
				}
			}
		}

		protected void WriteToQueueMessage()
		{
			if (QUEUE_LOGGING)
			{
				lock (thisLockQueueMessage)
				{
					Global.QueueMessage.Enqueue((result != null) ? result.ToString() : "");
				}
			}
		}

		protected void WriteToFile(string outputFile)
		{
			if (!WRITE_LOGGING)
			{
				return;
			}
			lock (thisLockFile)
			{
				try
				{
					Directory.CreateDirectory(P.DIR.Log);
					using (StreamWriter streamWriter = new StreamWriter(new FileStream(outputFile, FileMode.Append, FileAccess.Write)))
					{
						if (this != null)
						{
							streamWriter.WriteLine(ToString());
						}
					}
				}
				catch
				{
				}
			}
		}

		protected new string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.UtcNow).Append(":");
			if (Task.CurrentId.HasValue)
			{
				stringBuilder.Append(Task.CurrentId).Append(":");
			}
			if (action != null)
			{
				stringBuilder.Append(action).Append(":");
			}
			if (comment != null)
			{
				stringBuilder.Append(comment).Append(":");
			}
			if (value != null)
			{
				stringBuilder.Append(value).Append(":");
			}
			stringBuilder.Append(result);
			return stringBuilder.ToString();
		}
	}
}
