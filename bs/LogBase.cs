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

		protected string action;

		protected string comment;

		protected string value;

		protected string result;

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
					Global.QueueMessage.Enqueue(result);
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
			if (!string.IsNullOrEmpty(action))
			{
				stringBuilder.Append(action).Append(":");
			}
			if (!string.IsNullOrEmpty(comment))
			{
				stringBuilder.Append(comment).Append(":");
			}
			if (!string.IsNullOrEmpty(value))
			{
				stringBuilder.Append(value).Append(":");
			}
			stringBuilder.Append(result);
			return stringBuilder.ToString();
		}
	}
}
