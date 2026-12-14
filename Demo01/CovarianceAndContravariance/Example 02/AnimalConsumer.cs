using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance.Example_02
{
	internal class AnimalConsumer : IConsumer<Animal>
	{
		public void Consume(Animal item) => Console.WriteLine($"Comsuming{item.Name}");
	}
}
