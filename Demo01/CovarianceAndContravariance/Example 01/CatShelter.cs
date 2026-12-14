using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance
{
	internal class CatShelter : IShelter<Cat>
	{
		public Cat GetAnimal() => new Cat("Cat01");


		public void Treat(Cat animal) =>
			Console.WriteLine($"Treating Animal {animal.Name}...");
	}
}
