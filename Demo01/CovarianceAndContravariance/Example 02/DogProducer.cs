using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance.Example_02
{
	internal class DogProducer : IProducer<Dog>
	{
		public Dog Produce() => new("D01");
	}
}
