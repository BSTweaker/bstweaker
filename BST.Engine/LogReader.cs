using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Helpers;

namespace Engine
{
	public class LogReader
	{
		private ObservableCollectionEx<string> listMessages;

		private string filter;

		private int maxMessages;

		public IList<string> FilteredMessages
		{
			get
			{
				if (string.IsNullOrEmpty(filter))
				{
					return listMessages;
				}
				return listMessages.Where((string c) => Regex.IsMatch(c, Regex.Escape(filter))).ToList();
			}
		}

		public LogReader(int maxMessages)
		{
			listMessages = new ObservableCollectionEx<string>();
			this.maxMessages = maxMessages;
		}

		public void InsertMessage(string message)
		{
			if (listMessages.Count >= maxMessages)
			{
				listMessages.DisableNotification();
				listMessages.RemoveAt(maxMessages - 1);
				listMessages.EnableNotification();
			}
			listMessages.Insert(0, message);
		}

		public void SetFilter(string filter)
		{
			this.filter = filter;
		}
	}
}
