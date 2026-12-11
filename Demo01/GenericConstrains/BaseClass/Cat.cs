using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericConstrains.BaseClass
{
	internal class Cat : Animal
	{
		public Cat(string name)
		{
			Name = name;
		}
		public override string Speak() => "Meow";
	}
}
