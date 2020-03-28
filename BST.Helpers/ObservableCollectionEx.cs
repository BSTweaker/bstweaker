using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace Helpers
{
	public class ObservableCollectionEx<T> : ObservableCollection<T>
	{
		private bool _suppressNotification;

		private bool _externalSuppressNotification;

		public void EnableNotification()
		{
			_externalSuppressNotification = false;
		}

		public void DisableNotification()
		{
			_externalSuppressNotification = true;
		}

		protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			if (!_suppressNotification && !_externalSuppressNotification)
			{
				base.OnCollectionChanged(e);
			}
		}

		public void AddRange(IEnumerable<T> list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			_suppressNotification = true;
			foreach (T item in list)
			{
				Add(item);
			}
			_suppressNotification = false;
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}

		public void Reload(IEnumerable<T> list)
		{
			Clear();
			AddRange(list);
		}

		public T GetItemAfterDeleteItem(int oldIndex)
		{
			if (oldIndex == -1)
			{
				oldIndex = 0;
			}
			if (base.Count > 0)
			{
				if (base.Count <= oldIndex)
				{
					return base.Items[base.Count - 1];
				}
				return base.Items[oldIndex];
			}
			return default(T);
		}
	}
}
