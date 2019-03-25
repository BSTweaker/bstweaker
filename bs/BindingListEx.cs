using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace bs
{
	public class BindingListEx<T> : BindingList<T>
	{
		private bool _isSorted;

		private ListSortDirection _sortDirection;

		private PropertyDescriptor _sortProperty;

		protected override bool SupportsSortingCore
		{
			get
			{
				return true;
			}
		}

		protected override bool IsSortedCore
		{
			get
			{
				return _isSorted;
			}
		}

		protected override ListSortDirection SortDirectionCore
		{
			get
			{
				return _sortDirection;
			}
		}

		protected override PropertyDescriptor SortPropertyCore
		{
			get
			{
				return _sortProperty;
			}
		}

		public BindingListEx(List<T> elements)
			: base((IList<T>)elements)
		{
		}

		public void AddRange(IEnumerable<T> list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			foreach (T item in list)
			{
				Add(item);
			}
		}

		public void Reload(IEnumerable<T> list)
		{
			Clear();
			AddRange(list);
		}

		protected override void RemoveSortCore()
		{
			_sortDirection = ListSortDirection.Ascending;
			_sortProperty = null;
		}

		protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
		{
			_sortProperty = prop;
			_sortDirection = direction;
			if (_sortProperty != null)
			{
				List<T> list = base.Items as List<T>;
				if (list != null)
				{
					list.Sort(Compare);
					_isSorted = true;
					OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
				}
			}
		}

		private int Compare(T lhs, T rhs)
		{
			object obj = ((lhs == null) ? null : _sortProperty.GetValue(lhs));
			object obj2 = ((rhs == null) ? null : _sortProperty.GetValue(rhs));
			int num = 0;
			if (obj2 == null && obj == null)
			{
				num = 0;
			}
			else if (obj == null)
			{
				num = -1;
			}
			else if (obj2 == null)
			{
				num = 1;
			}
			else if (obj is IComparable)
			{
				num = ((IComparable)obj).CompareTo(obj2);
			}
			else if (!obj.Equals(obj2))
			{
				num = obj.ToString().CompareTo(obj2.ToString());
			}
			if (_sortDirection == ListSortDirection.Descending)
			{
				num = -num;
			}
			return num;
		}
	}
}
