using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericConstrains.BaseClass
{
	internal abstract class Animal
	{
		public string Name { get; set; } = default!;

		public abstract string Speak();
	}
}
