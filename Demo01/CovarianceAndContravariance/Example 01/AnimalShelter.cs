using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance
{
	internal class AnimalShelter : IShelter<Animal>
	{
		public Animal GetAnimal() => new ("Animal01");

		public void Treat(Animal animal) => Console.WriteLine($"Treating Animal {animal.Name}....");
	}
}
