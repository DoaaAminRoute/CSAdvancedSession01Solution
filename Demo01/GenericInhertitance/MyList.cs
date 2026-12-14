using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInhertitance
{
	internal class MyList<T>
	{
		protected List<T> items = new();
		public void Add(T item) => items.Add(item);
		public int Count => items.Count;
	}
}
