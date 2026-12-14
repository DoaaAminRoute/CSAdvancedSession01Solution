using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance
{
	internal class Animal
	{
		public string Name { get; set; } = default!;

		public Animal(string name)
		{
			Name = name;
		}
	}
}
