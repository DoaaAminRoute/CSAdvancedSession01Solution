using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericConstrains.GeneralConstraint
{
	internal class Container<T> where T : struct
	{
		public T Value { get; set; }
		public Container(T value)
		{
			Value = value;
		}

	}
}
