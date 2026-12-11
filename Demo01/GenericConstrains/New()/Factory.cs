using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericConstrains.New__
{
	internal class Factory<T>where T: class, IComparable<T>, new()
	{
		public T Create()
		{
			return new T();
		}
	}
}
