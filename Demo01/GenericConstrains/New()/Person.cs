using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericConstrains.New__
{
	internal class Person : IComparable<Person>
	{
		public string Name { get; set; }
		public int Age { get; set; }

		public int CompareTo(Person? other)
		{
			throw new NotImplementedException();
		}

		public override string ToString() => $"{Name} - {Age}";

	}
}
