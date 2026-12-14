using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance
{
	internal interface IShelter<in T> where T: Animal
	{
		// GetAnimal
		// T GetAnimal();

		// Treat Animal
		void Treat(T animal);
	}
}
