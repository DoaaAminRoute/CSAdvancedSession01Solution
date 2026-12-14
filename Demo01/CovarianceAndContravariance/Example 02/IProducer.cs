using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance.Example_02
{
	internal interface IProducer<out T> where T : Animal
	{
		T Produce();
	}
}
