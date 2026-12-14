using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.DefaultKeyword
{
	internal class SafeList<T>
	{
		private List<T> items = new();

		public void Add(T item) => items.Add(item);

		public T? GetAt(int index)
		{
			if (index >= 0 && index < items.Count)
				return items[index];

			return default(T);
		}

	}
}
