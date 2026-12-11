using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericConstrains.BaseClass
{
	internal class Dog : Animal
	{
		public Dog(string name)
		{
			Name = name;
		}
		public override string Speak() => "Bark";
	}
}
