using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericClass
{
	internal class Box<T>
	{
		public Box(T value)
		{
			Value = value;
		}

		public T Value { get; set; }
	}

}
